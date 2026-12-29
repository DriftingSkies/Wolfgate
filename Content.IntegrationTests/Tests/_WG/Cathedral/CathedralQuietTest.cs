#nullable enable
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Tests._WG.Planets;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.Sight;
using Content.Server._WG.Cathedral.World;
using Content.Server.Power.Components;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Sight;
using Content.Shared._WG.Lattice;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>The places on the Shard where the song doesn't carry, and what is different there.</summary>
[TestFixture]
[TestOf(typeof(WGCathedralQuietSystem))]
public sealed class CathedralQuietTest
{
    /// <summary>Round a relay that works, in the marsh, in a hiding place under the ground and aboard a steadied hull it is only a place.</summary>
    [Test]
    public async Task WhereItDoesntCarry()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var ent = server.EntMan;
        var quiet = ent.System<WGCathedralQuietSystem>();
        var sight = ent.System<WGCathedralSightSystem>();
        var worlds = ent.System<WGCathedralWorldSystem>();
        var transform = ent.System<SharedTransformSystem>();
        var (_, ground) = await CathedralWorldTest.Build(pair, 3);
        var land = ent.GetComponent<WGCathedralLandComponent>(ground);
        var plan = land.Plan!;
        var viewer = await PlanetFixture.AttachViewer(pair, ground, ent.GetComponent<WGCathedralLayerComponent>(ground).Centre + new Vector2(0.5f, -66f));
        await PlanetFixture.RunWorldSeconds(pair, 2f);

        EntityUid relay = default;
        await server.WaitAssertion(() =>
        {
            ent.EventBus.RaiseLocalEvent(viewer, new WGCathedralShutEyesActionEvent { Performer = viewer });
            Assert.That(quiet.IsQuiet(viewer), Is.False);
            Assert.That(sight.Of(viewer), Is.EqualTo(1f));
            Assert.That(worlds.Agrees(viewer), Is.True);
            Assert.That(Free(viewer), Is.False);

            // One that needs no wire and settles at once.
            relay = ent.SpawnAttachedTo("WGLatticeRelayAnchor", new EntityCoordinates(ground, transform.GetWorldPosition(viewer) + new Vector2(3f, 0f)));
            ent.RemoveComponent<ApcPowerReceiverComponent>(relay);
            var works = ent.GetComponent<WGLatticeRelayComponent>(relay);
            (works.Fuel, works.SettleSeconds) = (600f, 1f);
        });
        await PlanetFixture.RunWorldSeconds(pair, 5f);
        await server.WaitAssertion(() =>
        {
            var at = transform.GetWorldPosition(relay);
            Assert.That(ent.GetComponent<WGLatticeAnchorComponent>(relay).Active, Is.True, "The relay doesn't work here.");
            Assert.That(quiet.IsQuiet(viewer), Is.True);
            Assert.That(quiet.IsPlain(viewer), Is.True);
            Assert.That(sight.Of(viewer), Is.Zero, "They see it as it is sung, and it isn't.");
            Assert.That(worlds.Agrees(viewer), Is.False, "The Coda is no other here than anywhere.");
            Assert.That(Free(viewer), Is.True, "A die counts.");
            Assert.That(ent.GetComponent<WGShutEyesComponent>(viewer).Quiet, Is.True);
            Assert.That(ent.GetComponent<WGCathedralVisitorComponent>(viewer).Quiet, Is.True);
            Assert.That(ent.System<WGCathedralHintSystem>().Knows(viewer, WGCathedralHint.Quiet), Is.True, "They hear nothing and think nothing of it.");
            Assert.That(quiet.IsQuiet(ground, at + new Vector2(0f, -WGCathedralQuietSystem.Relay + 0.5f)), Is.True);
            Assert.That(quiet.IsQuiet(ground, at + new Vector2(0f, -WGCathedralQuietSystem.Relay - 0.5f)), Is.False);
            Assert.That(quiet.IsQuiet(land.Below!.Value, at), Is.False, "It is heard through the ground.");
            ent.DeleteEntity(relay);
        });
        await PlanetFixture.RunWorldSeconds(pair, 2.5f);
        await server.WaitAssertion(() =>
        {
            Assert.That(quiet.IsQuiet(viewer), Is.False, "The relay is gone and it is quiet still.");
            Assert.That(ent.GetComponent<WGShutEyesComponent>(viewer).Quiet, Is.False);
            Assert.That(sight.Of(viewer), Is.EqualTo(1f));

            // The marsh is wherever its water is.
            var tile = transform.GetWorldPosition(viewer).Floored() - land.Origin;
            var was = plan.Cells.TryGetValue(tile, out var cell) ? cell : (WGCathedralCell?) null;
            foreach (var (kind, is_) in new[] { (WGCathedralCell.Marsh, true), (WGCathedralCell.Reeds, true), (WGCathedralCell.Bridge, true), (WGCathedralCell.OpenGrave, false) })
            {
                plan.Cells[tile] = kind;
                Assert.That(quiet.IsQuiet(viewer), Is.EqualTo(is_), kind.ToString());
            }

            if (was is { } old)
                plan.Cells[tile] = old;
            else
                plan.Cells.Remove(tile);

            // Somebody hides from it under the ground.
            var hides = plan.CryptSites.Where(site => site.Kind == WGCathedralSiteKind.Hide).ToList();
            Assert.That(hides, Is.Not.Empty, "Nobody hides in the crypts.");
            Assert.That(quiet.IsQuiet(land.Below!.Value, land.Origin + hides[0].Bounds.Center), Is.True);
            Assert.That(quiet.IsQuiet(ground, land.Origin + hides[0].Bounds.Center), Is.False);

            // A crew's own ship is its own ground while it is steadied.
            var hull = ent.System<SharedMapSystem>().CreateGridEntity(ent.GetComponent<MapComponent>(ground).MapId);
            transform.SetWorldPosition(hull, transform.GetWorldPosition(viewer) + new Vector2(0f, -8f));
            ent.System<SharedMapSystem>().SetTile(hull, Vector2i.Zero, new Tile(server.ResolveDependency<ITileDefinitionManager>()["Plating"].TileId));
            transform.SetCoordinates(viewer, new EntityCoordinates(hull, new Vector2(0.5f, 0.5f)));
            Assert.That(quiet.IsQuiet(viewer), Is.False);
            var shelter = ent.EnsureComponent<WGLatticeShelterComponent>(hull);
            Assert.That(quiet.IsPlain(viewer), Is.True);
            shelter.StopsTaking = false;
            Assert.That(quiet.IsPlain(viewer), Is.False);
            transform.SetCoordinates(viewer, new EntityCoordinates(ground, transform.GetWorldPosition(viewer)));
            ent.DeleteEntity(hull);

            // With all six chapels gone nobody sings.
            ent.GetComponent<WGCathedralLayerComponent>(ground).Lapsed = 0b111111;
            Assert.That(quiet.IsQuiet(viewer), Is.True);
        });
        await pair.CleanReturnAsync();
        return;

        bool Free(EntityUid thing)
        {
            var ev = new WGLeftToChanceEvent(thing);
            ent.EventBus.RaiseEvent(EventSource.Local, ref ev);
            return ev.Free;
        }
    }
}
