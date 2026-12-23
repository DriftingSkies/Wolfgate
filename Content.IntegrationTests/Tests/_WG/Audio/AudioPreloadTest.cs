#nullable enable
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Content.Client._WG.Audio;
using Robust.Client.Audio;
using Robust.Client.ResourceManagement;
using Robust.Shared.Log;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._WG.Audio;

/// <summary>Long audio is decoded in the background, and a file that can't be never holds its music up.</summary>
[TestFixture]
[TestOf(typeof(WGAudioPreloadSystem))]
public sealed class AudioPreloadTest
{
    private static readonly ResPath Track = new("/Audio/_WG/Ambience/familiar_light.ogg");
    private static readonly ResPath Missing = new("/Audio/_WG/Ambience/no_such_track.ogg");

    [Test]
    public async Task RequestedAudioBecomesReady()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        var client = pair.Client;
        var preload = client.System<WGAudioPreloadSystem>();
        var cache = client.ResolveDependency<IResourceCache>();

        async Task<bool> BecomesReady(ResPath path)
        {
            var ready = false;
            await client.WaitPost(() => preload.Request(path));
            for (var i = 0; i < 200 && !ready; i++)
            {
                await client.WaitPost(() =>
                {
                    preload.FrameUpdate(0.05f);
                    ready = preload.IsReady(path);
                });
                await Task.Delay(10);
            }

            return ready;
        }

        // The error it logs for the missing file is expected; one for the real track would still fail the test.
        var failureLevel = pair.ClientLogHandler.FailureLevel;
        pair.ClientLogHandler.FailureLevel = LogLevel.Fatal;
        var missingReady = await BecomesReady(Missing);
        pair.ClientLogHandler.FailureLevel = failureLevel;
        var trackReady = await BecomesReady(Track);

        await client.WaitAssertion(() =>
        {
            Assert.That(missingReady, Is.True, "A missing file held its music up.");
            Assert.That(trackReady, Is.True, "The requested track never became ready.");
            Assert.That(cache.GetAllResources<AudioResource>().Any(r => r.Key == Track), Is.True,
                "A decoded file should be in the cache, where playing it finds it.");
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>A reader at the end of the file is held until the main thread lets it finish, and is waited for.</summary>
    [Test]
    public async Task ReaderIsHeldAtTheEnd()
    {
        var stream = new WGGatedAudioStream(new byte[] { 1, 2, 3, 4 });
        var registered = false;
        var reader = Task.Run(() =>
        {
            var buffer = new byte[4];
            // Reads to the end, as a decoder does to learn a file's length, then goes back and reads it again.
            stream.ReadExactly(buffer);
            stream.Position = 0;
            stream.ReadExactly(buffer);
            registered = true;
            stream.Finished();
        });

        for (var i = 0; i < 500 && !reader.IsCompleted; i++)
        {
            Assert.That(registered, Is.False, "The reader finished while the main thread wasn't waiting for it.");
            stream.LetFinish();
            if (registered)
                break;
            await Task.Delay(1);
        }

        await reader.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.That(registered, Is.True);
    }

    /// <summary>Shutting down lets go of a reader that is being held.</summary>
    [Test]
    public async Task CancelReleasesTheReader()
    {
        var stream = new WGGatedAudioStream(new byte[] { 1, 2 });
        var reader = Task.Run(() => stream.ReadExactly(new byte[2]));
        await Task.Delay(20);
        stream.Cancel();
        try
        {
            await reader.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Fail("A cancelled read should throw.");
        }
        catch (IOException)
        {
        }
    }
}
