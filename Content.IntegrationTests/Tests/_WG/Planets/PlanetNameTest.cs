#nullable enable
using System.Numerics;
using System.Threading.Tasks;
using Content.Client._Crescent.SpaceBiomes;
using Content.Client._WG.Planets;
using Content.Shared._Crescent.SpaceBiomes;
using Robust.Client.Graphics;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using static Content.IntegrationTests.Tests._WG.Planets.PlanetFixture;

namespace Content.IntegrationTests.Tests._WG.Planets;

/// <summary>What is written across the screen on a planet: its own name as somebody comes to it, and nothing at its other layers.</summary>
[TestFixture]
[TestOf(typeof(WGPlanetNameSystem))]
public sealed class PlanetNameTest
{
    [Test]
    public async Task APlanetIsNamedOnce()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        await EnableFeature(pair);
        var layers = await BuildStandalone(pair);
        try
        {
            var outside = await pair.CreateTestMap();
            var user = await AttachViewer(pair, outside.MapUid, Vector2.Zero);
            var nowhere = pair.Client.ResolveDependency<IPrototypeManager>().Index<SpaceBiomePrototype>("BiomeDefault").Name;
            string? Written() => pair.Client.ResolveDependency<IOverlayManager>().TryGetOverlay<SpaceBiomeTextOverlay>(out var banner) ? banner.Text : "no banner";
            async Task<bool> Reads(string? text)
            {
                for (var half = 0; half < 20; half++)
                {
                    await pair.RunSeconds(0.5f);
                    if (Written() == text)
                        return true;
                }

                return false;
            }

            Task GoTo(EntityUid map) => pair.Server.WaitPost(() => pair.Server.System<SharedTransformSystem>().SetCoordinates(user, new EntityCoordinates(map, Vector2.Zero)));

            Assert.That(await Reads(nowhere), Is.True, $"Off a planet it says \"{Written()}\".");
            await GoTo(layers[0]);
            Assert.That(await Reads("Asclepiu"), Is.True, $"On the planet it says \"{Written()}\".");

            // Its name has been read by now, and stays off the screen however often somebody goes up and down.
            await pair.RunSeconds(5f);
            await GoTo(layers[1]);
            Assert.That(await Reads(null), Is.True, $"A layer up it says \"{Written()}\".");
            await GoTo(layers[0]);
            await pair.RunSeconds(2f);
            Assert.That(Written(), Is.Null);

            await GoTo(outside.MapUid);
            Assert.That(await Reads(nowhere), Is.True, $"Off it again it says \"{Written()}\".");
            await GoTo(layers[0]);
            Assert.That(await Reads("Asclepiu"), Is.True, "It isn't named for somebody who comes back.");
        }
        finally
        {
            await Teardown(pair, layers);
        }

        await pair.CleanReturnAsync();
    }
}
