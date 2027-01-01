#nullable enable
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Tests._WG.Planets;
using Content.Server._WG.Cathedral.People;
using Content.Server._WG.Cathedral.World;
using Content.Server._WG.Numob;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.World;
using Content.Shared._WG.Lattice;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Inventory;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Content.Shared.Wieldable.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>The garrison against a crowd: what it carries, when its dead are replaced, and who counts.</summary>
[TestFixture]
[TestOf(typeof(WGCathedralCrowd))]
public sealed class CathedralCrowdTest
{
    /// <summary>A squad that is dead to the last stays so with 30 people on the Shard and is back on the next stroke with 150. No more than so many dead lie about.</summary>
    [Test]
    public async Task SquadsComeBack()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var watch = await CathedralNewsTest.Build(pair, 3);
        var (viewer, men, squad) = await watch.MeetSquad();
        var ground = new Entity<WGTimetableComponent>(watch.Ground, watch.Table);
        var table = server.System<WGTimetableSystem>();
        var mobs = server.System<MobStateSystem>();
        var world = server.System<WGCathedralWorldSystem>();
        var lines = Enumerable.Range(watch.Table.Table!.LineOf(squad), men.Count).ToArray();
        EntityUid gate = default;
        long breath = 0;
        await server.WaitAssertion(() =>
        {
            gate = CathedralTestGround.Gate(watch.Ent, WGCathedralPhase.Up, null);
            Assert.That(world.Crowd(), Is.EqualTo(1), "The one visitor doesn't count.");
            // He stays one of them: a stranger beside five dead would be in a cell before the second stroke.
            watch.Ent.EnsureComponent<WGChoirMemberComponent>(viewer);
            Assert.That(world.Crowd(), Is.Zero, "One of the Choir counts.");

            CathedralTestGround.Crowd(watch.Ent, gate, 30);
            foreach (var man in men)
                mobs.ChangeMobState(man, MobState.Dead);
            Assert.That(lines.All(line => watch.Table.Gone[line]), Is.True);
            Assert.That(watch.Table.Lying, Is.EquivalentTo(men));
            breath = WGCathedralBreath.Count(watch.Now);
        });
        // Past the look that belongs to the stroke.
        Assert.That(await watch.Until(() => WGCathedralBreath.Count(watch.Now) >= breath + 2 && WGCathedralBreath.At(watch.Now) > 5, 160), Is.True);
        await server.WaitAssertion(() =>
        {
            Assert.That(lines.All(line => watch.Table.Gone[line]), Is.True, "They come back for a few.");
            CathedralTestGround.Crowd(watch.Ent, gate, 150);
            breath = WGCathedralBreath.Count(watch.Now);
        });
        Assert.That(await watch.Until(() => lines.All(line => table.IsAway(ground, line)), 80), Is.True, "They never come back.");
        await server.WaitAssertion(() =>
        {
            Assert.That(WGCathedralBreath.Count(watch.Now), Is.EqualTo(breath + 1));
            Assert.That(WGCathedralBreath.At(watch.Now), Is.LessThan(3), "They don't wait for the stroke.");
            Assert.That(men.All(man => watch.Ent.EntityExists(man)), Is.True, "Their bodies are gone.");

            // Far from the visitor, who can see the first five.
            for (var more = watch.Table.Lying.Count; more < WGTimetableSystem.MostLying + 1; more++)
            {
                var mouse = watch.Ent.SpawnAtPosition("MobMouse", new EntityCoordinates(watch.Ground, watch.Centre + watch.At(viewer) + new Vector2(60f, 0f)));
                mobs.ChangeMobState(mouse, MobState.Dead);
                watch.Table.Lying.Add(mouse);
            }
        });
        Assert.That(await watch.Until(() => watch.Table.Lying.Count <= WGTimetableSystem.MostLying, 10), Is.True, "They are left to lie.");
        await PlanetFixture.RunWorldSeconds(pair, 2f);
        await server.WaitAssertion(() =>
        {
            Assert.That(watch.Table.Lying, Has.Count.EqualTo(WGTimetableSystem.MostLying), "More are taken away than have to be.");
            Assert.That(men.All(man => watch.Ent.EntityExists(man)), Is.True, "One went before the visitor's eyes.");
            watch.Ent.DeleteEntity(gate);
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>Each of a squad carries and wears his own. Whoever takes up a gun puts his mace away and doesn't drop it.</summary>
    [Test]
    public async Task WhatTheyCarry()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var watch = await CathedralNewsTest.Build(pair, 3);
        var (_, men, _) = await watch.MeetSquad();
        var hands = server.System<SharedHandsSystem>();
        var inventory = server.System<InventorySystem>();
        var weapons = server.System<MobInventorySystem>();
        await server.WaitAssertion(() =>
        {
            Assert.Multiple(() =>
            {
                Assert.That(Has(men[0]), Is.SupersetOf(new[] { "WGBeadleLongsword", "WGBeadleLantern", "WGBeadlePlate", "WGBeadleHelm", "WGBeadleGauntlets", "WGBeadleSabatons" }));
                Assert.That(Has(men[1]), Is.SupersetOf(new[] { "WGBeadleHalberd", "WGBeadleCoat", "WGBeadleSabatons" }));
                Assert.That(Has(men[3]), Is.SupersetOf(new[] { "WGBeadleGreatsword", "WGBeadleCoat", "WGBeadleSabatons" }));
            });
            foreach (var man in new[] { men[2], men[4] })
            {
                Assert.That(Has(man), Is.SupersetOf(new[] { "WGCathedralLongGun", "WGBeadleMace", "WGBeadleCoat", "WGBeadleSabatons" }));
                weapons.TryHolster(man);
                Assert.That(weapons.TryDraw(man), Is.True);
                var gun = hands.GetActiveItem(man);
                Assert.That(Id(gun), Is.EqualTo("WGCathedralLongGun"));
                Assert.That(watch.Ent.GetComponent<WieldableComponent>(gun!.Value).Wielded, Is.True, "He has a hand full of something else.");
                Assert.That(Has(man), Does.Contain("WGBeadleMace"), "He dropped it.");
                weapons.TryHolster(man);
                Assert.That(hands.EnumerateHeld(man), Is.Empty);
                Assert.That(Has(man), Is.SupersetOf(new[] { "WGCathedralLongGun", "WGBeadleMace" }));
            }
        });
        await pair.CleanReturnAsync();
        return;

        string? Id(EntityUid? uid) => uid is { } item ? watch.Ent.GetComponent<MetaDataComponent>(item).EntityPrototype?.ID : null;

        // What somebody holds and has on.
        string?[] Has(EntityUid man)
        {
            return inventory.GetHandOrInventoryEntities(man).Select(item => Id(item)).ToArray();
        }
    }
}
