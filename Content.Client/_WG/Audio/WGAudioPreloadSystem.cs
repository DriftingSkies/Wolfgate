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
/// Audio is either cached for good, as the engine does with all it plays (<see cref="Request"/>), or lent out and freed
/// once it is given back (<see cref="Load"/>).
/// </summary>
public sealed partial class WGAudioPreloadSystem : EntitySystem
{
    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private IResourceCache _cache = default!;

    private sealed record Job(WGAudioLoad Load, WGGatedAudioStream Stream, Task<(AudioStream? Audio, string? Error)> Task);

    private readonly Dictionary<ResPath, WGAudioLoad> _requested = new();
    private readonly Queue<WGAudioLoad> _queue = new();
    private readonly List<(AudioStream Audio, EntityUid? Player)> _leaving = new();
    private Job? _job;

    public override void Shutdown()
    {
        base.Shutdown();
        _job?.Stream.Cancel();
        _job = null;
        _queue.Clear();
        foreach (var (audio, _) in _leaving)
        {
            audio.Dispose();
        }

        _leaving.Clear();
    }

    /// <summary>
    /// Queues an Ogg file to be decoded and cached, where playing it by path finds it; does nothing if it has been asked
    /// for or played before. It stays in memory until the game closes.
    /// </summary>
    public void Request(ResPath path)
    {
        if (_requested.ContainsKey(path))
            return;

        var load = new WGAudioLoad(path) { Ready = IsCached(path) };
        _requested.Add(path, load);
        if (!load.Ready)
            _queue.Enqueue(load);
    }

    /// <summary>Whether a requested file can be played without a wait. One that failed to load counts, so it can't hold anything up.</summary>
    public bool IsReady(ResPath path)
    {
        return _requested.TryGetValue(path, out var load) && load.Ready;
    }

    /// <summary>Queues an Ogg file to be decoded for the caller alone, who must <see cref="Release"/> it.</summary>
    public WGAudioLoad Load(ResPath path)
    {
        var load = new WGAudioLoad(path) { Lent = true };
        _queue.Enqueue(load);
        return load;
    }

    /// <summary>Gives back a file from <see cref="Load"/>: its memory is freed once the audio entity playing it is gone.</summary>
    public void Release(WGAudioLoad load, EntityUid? player)
    {
        load.Released = true;
        if (load.Audio is not { } audio)
            return;

        load.Audio = null;
        _leaving.Add((audio, player));
    }

    private bool IsCached(ResPath path)
    {
        return _cache.GetAllResources<AudioResource>().Any(r => r.Key == path);
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        // OpenAL can't delete a buffer that a source still holds, so each waits for its entity to go.
        for (var i = _leaving.Count - 1; i >= 0; i--)
        {
            var (audio, player) = _leaving[i];
            if (player != null && !Deleted(player))
                continue;

            audio.Dispose();
            _leaving.RemoveAt(i);
        }

        if (_job is { } job)
        {
            job.Stream.LetFinish();
            if (!job.Task.IsCompleted)
                return;

#pragma warning disable RA0004 // It has already finished, so this can't wait.
            var (loaded, error) = job.Task.Result;
#pragma warning restore RA0004
            _job = null;
            if (loaded == null)
                Log.Error($"Couldn't preload {job.Load.Path}: {error}");
            else
                Finish(job.Load, loaded);

            job.Load.Ready = true;
            // The next one starts next frame, so no frame has two of them to finish.
            return;
        }

        while (_queue.TryDequeue(out var load))
        {
            // Given back, or played by something else, before its turn came.
            if (load.Released || !load.Lent && IsCached(load.Path))
            {
                load.Ready = true;
                continue;
            }

            Start(load);
            return;
        }
    }

    private void Finish(WGAudioLoad load, AudioStream audio)
    {
        if (load.Lent && !load.Released)
            load.Audio = audio;
        else if (load.Lent || IsCached(load.Path))
            // Nobody wants it now, or the engine decoded it meanwhile; replacing that one would leak it.
            audio.Dispose();
        else
            _cache.CacheResource(load.Path, new AudioResource(audio));
    }

    private void Start(WGAudioLoad load)
    {
        var path = load.Path;
        if (!_cache.TryContentFileRead(path, out var file))
        {
            Log.Error($"Couldn't preload {path}: no such file");
            load.Ready = true;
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
        _job = new Job(load, stream, task);
    }
}

/// <summary>An audio file being decoded by <see cref="WGAudioPreloadSystem"/>, or done.</summary>
public sealed class WGAudioLoad
{
    public readonly ResPath Path;

    /// <summary>Whether it is done with, failed or not.</summary>
    public bool Ready;

    /// <summary>The decoded audio of a lent file; null until it is ready, if it failed, and once it is given back.</summary>
    public AudioStream? Audio;

    /// <summary>Whether it is the caller's to give back, rather than cached for good.</summary>
    public bool Lent;

    public bool Released;

    public WGAudioLoad(ResPath path)
    {
        Path = path;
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
