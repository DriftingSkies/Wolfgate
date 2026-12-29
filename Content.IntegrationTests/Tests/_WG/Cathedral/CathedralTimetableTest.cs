#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Pair;
using Content.IntegrationTests.Tests._WG.Planets;
using Content.Server._Mono.Cleanup;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.People;
using Content.Server._WG.Cathedral.World;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.People;
using Content.Shared._WG.Cathedral.World;
using Content.Shared._WG.Cleanup;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Inventory;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Maths;
using Robust.Shared.Physics.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>Those who walk the Shard's roads: where the timetable has them, and only ever out of nobody's sight before that.</summary>
[TestFixture]
[TestOf(typeof(WGTimetableSystem))]
public sealed class CathedralTimetableTest
{
    /// <summary>Everything the test looks at, on a small world whose timetable has been drawn.</summary>
    private sealed record Road(TestPair Pair, EntityUid Ground, WGTimetableComponent Table, Vector2 Centre)
    {
        public IEntityManager Ent => Pair.Server.EntMan;
        public TimeSpan Now => Pair.Server.ResolveDependency<IGameTiming>().CurTime;
        public SharedTransformSystem Transform => Ent.System<SharedTransformSystem>();

        public Vector2 At(EntityUid uid) => Transform.GetWorldPosition(uid) - Centre;

        /// <summary>The walkers who are on the ground, by line.</summary>
        public Dictionary<int, EntityUid> Out()
        {
            var found = new Dictionary<int, EntityUid>();
            for (var i = 0; i < Table.Bodies.Length; i++)
            {
                if (Table.Bodies[i] is { } body && Ent.GetComponent<TransformComponent>(body).MapUid == Ground)
                    found.Add(i, body);
            }

            return found;
        }

        /// <summary>Waits until somebody is about to walk past a spot of open ground, and returns their line and the spot.</summary>
        public async Task<(int Line, Vector2 Spot)> Meeting(int stays = 0)
        {
            (int Wait, int Line, Vector2 Spot)? found = null;
            await Pair.Server.WaitPost(() =>
            {
                for (var wait = 1; wait < 40 && found == null; wait++)
                for (var line = 0; line < Table.Bodies.Length && found == null; line++)
                {
                    if (Table.Bodies[line] == null && Comes(Table.Table!.Lines[line], Now + TimeSpan.FromSeconds(wait), stays) is { } spot)
                        found = (wait, line, spot);
                }
            });

            Assert.That(found, Is.Not.Null, "Nobody walks toward anywhere.");
            var (seconds, who, at) = found!.Value;
            await PlanetFixture.RunWorldSeconds(Pair, seconds);
            return (who, at);
        }

        private static Vector2? Comes(WGTimetableLine line, TimeSpan from, int stays)
        {
            var here = line.Where(from).At;
            for (var s = 0; s < stays; s++)
            {
                if ((line.Where(from + TimeSpan.FromSeconds(s + 1)).At - line.Where(from + TimeSpan.FromSeconds(s)).At).Length() > 4f)
                    return null;
            }

            for (var s = 7; s < 14; s++)
            {
                var place = line.Where(from + TimeSpan.FromSeconds(s));
                var distance = (place.At - here).Length();
                if (place.Doing == WGDoing.Walk && distance is > WGTimetableSystem.Unseen + 3f and < WGTimetableSystem.Near - 2f
                    && place.At.Length() is > 58f and < CathedralWorldTest.Radius - 15f
                    && Enumerable.Range(0, s).All(i => line.Where(from + TimeSpan.FromSeconds(i)).Doing == WGDoing.Walk))
                    return place.At;
            }

            return null;
        }

        /// <summary>Waits for the breath to come to a second of it.</summary>
        public async Task Until(double second)
        {
            var wait = (second - WGCathedralBreath.At(Now) + WGCathedralBreath.Length) % WGCathedralBreath.Length;
            await PlanetFixture.RunWorldSeconds(Pair, (float) wait);
        }
    }

    private static async Task<Road> Build(TestPair pair, int seed)
    {
        var (_, ground) = await CathedralWorldTest.Build(pair, seed);
        var entMan = pair.Server.EntMan;
        var table = entMan.GetComponent<WGTimetableComponent>(ground);
        await CathedralTestGround.Done(pair, () => table.Table != null);
        Assert.That(table.Table, Is.Not.Null, "The timetable was never drawn.");
        return new Road(pair, ground, table, entMan.GetComponent<WGCathedralLayerComponent>(ground).Centre);
    }

    /// <summary>The server's cleanup lists mobs and deletes them minutes later. Those who were put away by then aren't lost to it.</summary>
    [Test]
    public async Task CleanupLeavesThemBe()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var road = await Build(pair, 3);
        var (_, spot) = await road.Meeting();
        var viewer = await PlanetFixture.AttachViewer(pair, road.Ground, road.Centre + spot);
        await PlanetFixture.RunWorldSeconds(pair, 15f);
        var map = await pair.CreateTestMap();
        var interval = server.CfgMan.GetCVar(WGCleanupCVars.MobInterval);
        try
        {
            var walkers = new Dictionary<int, EntityUid>();
            await server.WaitPost(() =>
            {
                server.CfgMan.SetCVar(WGCleanupCVars.MobInterval, 10f);
                road.Ent.System<MobCleanupSystem>().WGRestartPass();
            });
            await pair.RunTicksSync(2);
            await server.WaitAssertion(() =>
            {
                walkers = road.Out();
                Assert.That(walkers, Is.Not.Empty, "Nobody is about.");
                road.Transform.SetCoordinates(viewer, map.GridCoords);
            });
            await PlanetFixture.RunWorldSeconds(pair, 12f);
            await server.WaitAssertion(() =>
            {
                Assert.That(walkers.Values.Where(body => !road.Ent.EntityExists(body)), Is.Empty, "They were cleaned up.");
                Assert.That(walkers.Keys.Where(line => road.Table.Gone[line]), Is.Empty, "They count as dead.");
                Assert.That(road.Out(), Is.Empty, "They walk with nobody near.");
            });
        }
        finally
        {
            await server.WaitPost(() => server.CfgMan.SetCVar(WGCleanupCVars.MobInterval, interval));
        }

        await pair.CleanReturnAsync();
    }

    /// <summary>They come out of nobody's sight, keep to their lines, and stand still on the stroke.</summary>
    [Test]
    public async Task TheyKeepTheirTimes()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var road = await Build(pair, 3);
        await road.Until(3);
        Assert.That(road.Out(), Is.Empty, "Somebody walks with nobody near.");

        // Somebody stands by the road, a way ahead of one of them.
        var (line, spot) = await road.Meeting();
        var viewer = await PlanetFixture.AttachViewer(pair, road.Ground, road.Centre + spot);
        var seen = new HashSet<int>();
        var nearest = float.MaxValue;
        var worst = 0f;
        for (var step = 0; step < 220; step++)
        {
            await pair.RunTicksSync(6);
            await server.WaitPost(() =>
            {
                foreach (var (who, body) in road.Out())
                {
                    if (seen.Add(who))
                        nearest = Math.Min(nearest, (road.At(body) - road.At(viewer)).Length());

                    var walker = road.Ent.GetComponent<WGTimetableWalkerComponent>(body);
                    Assert.That(walker.Lost, Is.False, $"{road.Ent.ToPrettyString(body)} lost its place with nothing the matter.");
                    var off = (road.At(body) - road.Table.Table!.Lines[who].Where(road.Now).At).Length();
                    // Not in the very tick in which one of the two has gone over the edge of the world, nor while they make up for a call that nobody answers.
                    if (off < CathedralWorldTest.Radius && walker.Behind <= 0)
                        worst = Math.Max(worst, off);
                }
            });
        }

        await server.WaitAssertion(() =>
        {
            Assert.That(seen, Does.Contain(line), "The one who was coming never came.");
            Assert.That(nearest, Is.GreaterThan(WGTimetableSystem.Unseen - 1.5f), "Somebody came out of nothing, in sight.");
            Assert.That(worst, Is.LessThan(2.5f), "They stray from their lines.");
            Assert.That(road.Ent.GetComponent<DamageableComponent>(viewer).TotalDamage.Float(), Is.LessThan(5f), "The road is no place to stand.");
        });

        // On the stroke nobody moves.
        await road.Until(69.5);
        await server.WaitAssertion(() =>
        {
            var walkers = road.Out();
            Assert.That(walkers, Is.Not.Empty);
            foreach (var body in walkers.Values)
            {
                Assert.That(road.Ent.GetComponent<PhysicsComponent>(body).LinearVelocity.Length(), Is.LessThan(0.1f), $"{road.Ent.ToPrettyString(body)} walks through the stroke.");
                // A pack of hounds may be going by.
                if (WGCathedralTimetable.IsPack(road.Ent.GetComponent<WGTimetableWalkerComponent>(body).Squad))
                    continue;

                Assert.That(road.Ent.System<InventorySystem>().TryGetSlotEntity(body, "head", out _), Is.True, $"{road.Ent.ToPrettyString(body)} goes without a hood.");
                Assert.That(road.Ent.GetComponent<WGPilgrimComponent>(body).EyesOpen, Is.EqualTo(road.Ent.GetComponent<WGTimetableWalkerComponent>(body).Squad >= 0));
            }
        });

        // With nobody left to see them they are put away.
        await server.WaitPost(() =>
        {
            // They may have come right across the world by now.
            var place = road.Table.Table!.Lines[line].Where(road.Now).At;
            var far = Enumerable.Range(0, 8).Select(turn => Angle.FromDegrees(turn * 45).ToVec() * 90f).MaxBy(spot => (spot - place).Length());
            road.Transform.SetWorldPosition(viewer, road.Centre + far);
        });
        await PlanetFixture.RunWorldSeconds(pair, 2f);
        await server.WaitAssertion(() =>
        {
            Assert.That(road.Out().Keys, Does.Not.Contain(line));
            Assert.That(road.Table.Bodies[line], Is.Not.Null, "It is the same person who comes again.");
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>One who is taken from their place wakes, and goes back to it once they are left alone. One who is dead isn't replaced before the world is under.</summary>
    [Test]
    public async Task TheyFallBackIn()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var road = await Build(pair, 5);
        await road.Until(3);
        var (line, spot) = await road.Meeting(45);
        var place = road.Table.Table!.Lines[line];
        var viewer = await PlanetFixture.AttachViewer(pair, road.Ground, road.Centre + spot);
        await PlanetFixture.RunWorldSeconds(pair, 2f);

        // One who waits for an answer that doesn't come stands for as long as it would take, and is in their place again soon after.
        EntityUid body = default;
        await server.WaitAssertion(() =>
        {
            Assert.That(road.Out(), Does.ContainKey(line), "The one who was coming never came.");
            body = road.Out()[line];
            road.Ent.System<WGTimetableSystem>().Stand(body, road.Now);
            // Nobody wonders about a stranger who stands about meanwhile.
            road.Ent.System<WGCathedralNewsSystem>().Vouch(body, viewer, road.Now + TimeSpan.FromSeconds(30));
        });
        await PlanetFixture.RunWorldSeconds(pair, 1.5f);
        await server.WaitAssertion(() => Assert.That(road.Ent.GetComponent<PhysicsComponent>(body).LinearVelocity.Length(), Is.LessThan(0.1f), "They walk on without an answer."));
        for (var second = 0; second < 25 && road.Ent.GetComponent<WGTimetableWalkerComponent>(body) is { Lost: false, Behind: > 0 }; second++)
            await PlanetFixture.RunWorldSeconds(pair, 1f);
        await server.WaitAssertion(() =>
        {
            Assert.That(road.Ent.GetComponent<WGTimetableWalkerComponent>(body).Lost, Is.False, "They have lost their place over it.");
            Assert.That((road.At(body) - place.Where(road.Now).At).Length(), Is.LessThan(2.5f), "They never made up for it.");
            // As a hand on the shoulder would: a scratch wakes them where they stand.
            var blunt = server.ResolveDependency<IPrototypeManager>().Index<DamageTypePrototype>("Blunt");
            road.Ent.System<DamageableSystem>().TryChangeDamage(body, new DamageSpecifier(blunt, 1));
            Assert.That(road.Ent.GetComponent<WGTimetableWalkerComponent>(body).Lost, Is.True);
            Assert.That(road.Ent.GetComponent<WGPilgrimComponent>(body).EyesOpen, Is.True);
        });

        // They aim for a point their line has yet to pass, and try further on if they are late.
        var walker = road.Ent.GetComponent<WGTimetableWalkerComponent>(body);
        for (var second = 0; second < 600 && walker.Lost; second++)
            await PlanetFixture.RunWorldSeconds(pair, 1f);

        await server.WaitAssertion(() =>
        {
            Assert.That(walker.Lost, Is.False, $"They never went back; {(walker.FallIn is { } bound ? $"they were bound for {bound} at {walker.FallInAt}, and are at {road.At(body)} at {road.Now}, late {walker.Late} times" : "they chose no spot")}.");
            Assert.That((road.At(body) - place.Where(road.Now).At).Length(), Is.LessThan(4f), "They fell in at the wrong place.");
            Assert.That(road.Ent.GetComponent<WGPilgrimComponent>(body).EyesOpen, Is.False);

            road.Ent.System<MobStateSystem>().ChangeMobState(body, MobState.Dead);
            Assert.That(road.Table.Gone[line], Is.True, "The dead still walk.");
        });

        await PlanetFixture.RunWorldSeconds(pair, 3f);
        await server.WaitAssertion(() =>
        {
            Assert.That(road.Table.Bodies[line], Is.Null, "Somebody took the place of the dead.");
            Assert.That(road.Ent.EntityExists(body), Is.True, "The dead are taken away.");
            Assert.That(road.Ent.EntityExists(viewer), Is.True);
        });

        // Once it is, somebody else walks their lines, the beadles' first and one at a time.
        var world = EntityUid.Invalid;
        var gone = road.Table.Gone;
        int beadle = road.Table.Table!.Beadles, unmustered = 0;
        await server.WaitPost(() =>
        {
            world = road.Ent.Spawn();
            road.Ent.AddComponent<WGCathedralWorldComponent>(world);
            Set(nameof(WGCathedralWorldComponent.Next), road.Now + TimeSpan.FromHours(1));
            Set(nameof(WGCathedralWorldComponent.Phase), WGCathedralPhase.Tolling);
            road.Ent.System<WGTimetableSystem>().Muster((road.Ground, road.Table), 2);
            unmustered = road.Table.Table.LineOf(road.Table.Mustered);
            gone[beadle] = true;
        });
        await PlanetFixture.RunWorldSeconds(pair, 22f);
        Assert.That(gone[beadle] && gone[line], Is.True, "It isn't under yet.");
        await server.WaitPost(() => Set(nameof(WGCathedralWorldComponent.Phase), WGCathedralPhase.Under));
        await PlanetFixture.RunWorldSeconds(pair, 2f);
        Assert.That(gone[beadle], Is.False, "Nobody takes a beadle's place.");
        Assert.That(gone[line], Is.True, "They all come at once.");
        await PlanetFixture.RunWorldSeconds(pair, 22f);
        Assert.That(gone[line], Is.False, "Nobody walks a pilgrim's line again.");
        Assert.That(gone[unmustered], Is.True, "A squad walks that nobody mustered.");
        await server.WaitPost(() => road.Ent.DeleteEntity(world));
        await pair.CleanReturnAsync();
        return;

        void Set(string field, object value) => typeof(WGCathedralWorldComponent).GetField(field)!.SetValue(road.Ent.GetComponent<WGCathedralWorldComponent>(world), value);
    }
}
