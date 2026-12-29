#nullable enable
using System.Numerics;
using System.Threading.Tasks;
using Content.Server._CE.ZLevels.Core;
using Content.Server.Shuttles.Systems;
using Content.Shared._CE.ZLevels.Core.Components;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.Planets;

/// <summary>A ship is held up by her lift, wherever on her map the origin is.</summary>
[TestFixture]
[TestOf(typeof(CEZLevelsSystem))]
public sealed class HullOriginTest
{
    /// <summary>One with no floor at her origin settles on an air layer and stays there.</summary>
    [Test]
    public async Task AShipWithNoFloorAtHerOriginStaysUp()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var em = server.EntMan;
        await PlanetFixture.EnableFeature(pair);
        var layers = await PlanetFixture.BuildStandalone(pair);
        MapId air = default;
        await server.WaitPost(() => air = em.GetComponent<MapComponent>(layers[2]).MapId);
        var hull = await PlanetFixture.BuildHull(pair, air, firstTile: new Vector2i(3, 3));
        await server.WaitAssertion(() =>
        {
            for (var i = 0; i < 6; i++)
            {
                var lifter = em.SpawnAttachedTo("WGThrusterLanding", new EntityCoordinates(hull, new Vector2(6.5f + i, 7.5f)));
                server.System<SharedPowerReceiverSystem>().SetNeedsPower(lifter, false);
                server.System<ThrusterSystem>().WgSetRatedThrust(lifter, 200f * 9.81f);
            }

            // Just over the lower of the two air layers.
            Assert.That(server.System<CEZLevelsSystem>().TryEnterTransit((hull, em.GetComponent<MapGridComponent>(hull)), 0.03f), Is.True);
        });

        var settled = false;
        for (var second = 0; second < 15 && !settled; second++)
        {
            await PlanetFixture.RunWorldSeconds(pair, 1f);
            await server.WaitPost(() => settled = !em.HasComponent<CEZTransitMapComponent>(em.GetComponent<TransformComponent>(hull).MapUid));
        }

        await PlanetFixture.RunWorldSeconds(pair, 2f);
        await server.WaitAssertion(() => Assert.That(em.GetComponent<TransformComponent>(hull).MapUid, Is.EqualTo(layers[1]), "She fell out of the air."));
        await PlanetFixture.Teardown(pair, layers);
        await pair.CleanReturnAsync();
    }
}
