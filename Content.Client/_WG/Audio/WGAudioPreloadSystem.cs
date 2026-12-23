using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Robust.Client.Audio;
using Robust.Client.ResourceManagement;
using Robust.Shared.Utility;

namespace Content.Client._WG.Audio;

/// <summary>
/// Decodes long audio off the main thread before it plays. The engine decodes a file whole, on the main thread, the
/// first time it is played: a third of a second for a long track, a second or more for the ten stems of a choir piece.
/// </summary>
public sealed partial class WGAudioPreloadSystem : EntitySystem
{
    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private IResourceCache _cache = default!;

    private sealed record Job(ResPath Path, WGGatedAudioStream Stream, Task<(AudioStream? Audio, string? Error)> Task);

    private readonly HashSet<ResPath> _requested = new();
    private readonly HashSet<ResPath> _ready = new();
    private readonly Queue<ResPath> _queue = new();
    private Job? _job;

    public override void Shutdown()
    {
        base.Shutdown();
        _job?.Stream.Cancel();
        _job = null;
        _queue.Clear();
    }

    /// <summary>Queues an Ogg file to be decoded; does nothing if it has been asked for or played before.</summary>
    public void Request(ResPath path)
    {
        if (!_requested.Add(path))
            return;

        if (_cache.GetAllResources<AudioResource>().Any(r => r.Key == path))
            _ready.Add(path);
        else
            _queue.Enqueue(path);
    }

    /// <summary>Whether a requested file can be played without a wait. One that failed to load counts, so it can't hold anything up.</summary>
    public bool IsReady(ResPath path)
    {
        return _ready.Contains(path);
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        if (_job is { } job)
        {
            job.Stream.LetFinish();
            if (!job.Task.IsCompleted)
                return;

#pragma warning disable RA0004 // It has already finished, so this can't wait.
            var (loaded, error) = job.Task.Result;
#pragma warning restore RA0004
            if (loaded != null)
                _cache.CacheResource(job.Path, new AudioResource(loaded));
            else
                Log.Error($"Couldn't preload {job.Path}: {error}");

            _ready.Add(job.Path);
            _job = null;
            // The next one starts next frame, so no frame has two of them to finish.
            return;
        }

        if (_queue.TryDequeue(out var path))
            Start(path);
    }

    private void Start(ResPath path)
    {
        if (!_cache.TryContentFileRead(path, out var file))
        {
            Log.Error($"Couldn't preload {path}: no such file");
            _ready.Add(path);
            return;
        }

        byte[] data;
        using (file)
        {
            data = file.CopyToArray();
        }

        var stream = new WGGatedAudioStream(data);
        var audio = _audio;
        var task = Task.Run<(AudioStream?, string?)>(() =>
        {
            try
            {
                return (audio.LoadAudioOggVorbis(stream, path.ToString()), null);
            }
            catch (Exception e)
            {
                return (null, e.ToString());
            }
            finally
            {
                stream.Finished();
            }
        });
        _job = new Job(path, stream, task);
    }
}

/// <summary>
/// An audio file in memory that holds its reader at the last byte until the main thread is waiting for it. The engine
/// registers a decoded file in a table the main thread also uses, and a decoder can't get that far without reading the
/// end of the file. So the long decode runs alone and only the last few milliseconds happen while the main thread waits.
/// </summary>
public sealed class WGGatedAudioStream : Stream
{
    private readonly byte[] _data;
    private readonly object _lock = new();
    private int _position;
    private bool _parked;
    private bool _finishing;
    private bool _done;
    private bool _cancelled;

    public WGGatedAudioStream(byte[] data)
    {
        _data = data;
    }

    /// <summary>
    /// Main thread: if the reader is held at the end of the file, lets it go and waits until it is done, or has gone
    /// back to read more.
    /// </summary>
    public void LetFinish()
    {
        lock (_lock)
        {
            if (!_parked)
                return;

            _parked = false;
            _finishing = true;
            Monitor.PulseAll(_lock);
            while (_finishing && !_done)
            {
                Monitor.Wait(_lock);
            }
        }
    }

    /// <summary>Reader thread: the file has been decoded and registered, or has failed.</summary>
    public void Finished()
    {
        lock (_lock)
        {
            _done = true;
            Monitor.PulseAll(_lock);
        }
    }

    /// <summary>Main thread: gives up on the file, so the reader isn't held for ever.</summary>
    public void Cancel()
    {
        lock (_lock)
        {
            _cancelled = true;
            Monitor.PulseAll(_lock);
        }
    }

    /// <summary>The reader is back for more, so it wasn't finishing after all.</summary>
    private void Resume()
    {
        lock (_lock)
        {
            if (_cancelled)
                throw new IOException("Audio preload cancelled.");

            if (!_finishing)
                return;

            _finishing = false;
            Monitor.PulseAll(_lock);
        }
    }

    private void Hold()
    {
        lock (_lock)
        {
            _parked = true;
            while (_parked && !_cancelled)
            {
                Monitor.Wait(_lock);
            }

            if (_cancelled)
                throw new IOException("Audio preload cancelled.");
        }
    }

    public override int Read(Span<byte> buffer)
    {
        Resume();
        var count = Math.Min(buffer.Length, _data.Length - _position);
        if (count > 0)
            _data.AsSpan(_position, count).CopyTo(buffer);

        _position += count;
        if (_position >= _data.Length)
            Hold();

        return count;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return Read(buffer.AsSpan(offset, count));
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        var from = origin switch
        {
            SeekOrigin.Begin => 0,
            SeekOrigin.Current => _position,
            _ => _data.Length,
        };
        Position = from + offset;
        return _position;
    }

    public override long Position
    {
        get => _position;
        set => _position = (int) Math.Clamp(value, 0, _data.Length);
    }

    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length => _data.Length;

    public override void Flush()
    {
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException();
    }
}
