#nullable enable
using System.Linq;
using System.Numerics;
using Content.Server._NF.CryoSleep;
using Content.Server._WG.Cathedral;
using Content.Server._WG.Remade.Betrayal;
using Content.Shared._WG.Cathedral;
using Content.Shared._WG.Cathedral.Nave;
using Content.Shared._WG.Lattice;
using Content.Server.Database;
using Content.Shared.Doors.Systems;
using Content.Shared.Mind;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>
/// What happens on the Cathedral's ground: the Keystone on the altar, Great Doors that open only from inside, the congregation standing when the hymn stops, the Toll taking a body, and a player's
/// death reaching the Wall of Names.
/// </summary>
[TestFixture]
[TestOf(typeof(WGCathedralSystem))]
public sealed class CathedralSystemsTest
{
    private const int Congregants = 6;

    [Test]
    public async Task CathedralRitesWork()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        await CathedralTestGround.NewRound(pair);
        var server = pair.Server;
        var em = server.EntMan;
        var ticks = (int) server.ResolveDependency<IGameTiming>().TickRate;
        var map = await pair.CreateTestMap();
        EntityUid grid = default;

        await server.WaitPost(() =>
        {
            grid = CathedralTestGround.Create(em, server.ResolveDependency<ITileDefinitionManager>(), map.MapId);
            CathedralTestGround.Put(em, grid, "WGCathedralAltar", 2, 0);
            var leaf = CathedralTestGround.Put(em, grid, "WGCathedralGreatDoorNorth", 10, 0);
            em.GetComponent<WGOneWayDoorComponent>(leaf).Inside = new Vector2i(1, 0);
            CathedralTestGround.Put(em, grid, "WGCathedralTollBier", 20, 0);
            CathedralTestGround.Put(em, grid, "WGCathedralBier", 30, 0);
            CathedralTestGround.Put(em, grid, "WGCathedralThroat", 40, 3);
            CathedralTestGround.Put(em, grid, "WGCathedralSingingPipe", 42, 3);
            for (var i = 0; i < Congregants; i++)
                CathedralTestGround.Put(em, grid, "WGCathedralCongregant", 40 + i, -3);
        });
        await pair.RunTicksSync(ticks * 3);

        // The Keystone waits on the altar.
        await server.WaitAssertion(() =>
        {
            var stones = em.EntityQuery<WGKeystoneComponent, TransformComponent>().Count(e => e.Item2.GridUid == grid);
            Assert.That(stones, Is.EqualTo(1), "The altar should hold the Keystone.");
        });

        // The Great Doors open only from the nave.
        await server.WaitAssertion(() =>
        {
            var doors = server.System<SharedDoorSystem>();
            var (door, oneWay) = em.AllEntities<WGOneWayDoorComponent>()
                .First(d => !d.Comp.Toll && em.GetComponent<TransformComponent>(d.Owner).GridUid == grid);
            var coords = em.GetComponent<TransformComponent>(door).Coordinates;
            var inside = new Vector2(oneWay.Inside.X, oneWay.Inside.Y);
            var outsider = em.SpawnAttachedTo("MobHuman", coords.Offset(-inside));
            Assert.That(doors.TryOpen(door, user: outsider), Is.False, "The Great Doors opened from the narthex.");
            var insider = em.SpawnAttachedTo("MobHuman", coords.Offset(inside));
            Assert.That(doors.TryOpen(door, user: insider), Is.True, "The Great Doors didn't open from the nave.");
            em.DeleteEntity(outsider);
            em.DeleteEntity(insider);
        });

        // A body on the toll bier pays the toll and is carried in.
        EntityUid body = default;
        await server.WaitPost(() =>
        {
            var bier = em.EntityQuery<WGCathedralTollBierComponent, TransformComponent>().First(e => e.Item2.GridUid == grid);
            body = em.SpawnAttachedTo("MobHuman", bier.Item2.Coordinates);
            server.System<MobStateSystem>().ChangeMobState(body, MobState.Dead);
        });
        await pair.RunTicksSync(ticks * 2);
        await server.WaitAssertion(() =>
        {
            var cathedral = em.GetComponent<WGCathedralGridComponent>(grid);
            Assert.That(cathedral.TollPaidUntil, Is.GreaterThan(server.ResolveDependency<IGameTiming>().CurTime), "The toll wasn't paid.");
            var bier = em.EntityQuery<WGCathedralTollBierComponent, TransformComponent>().First(e => e.Item2.GridUid == grid);
            var distance = (em.GetComponent<TransformComponent>(body).LocalPosition - bier.Item2.LocalPosition).Length();
            Assert.That(distance, Is.GreaterThan(2f), "The toll body was left on the bier.");
        });

        // Break every pipe and the Throat: the hymn stops and the congregation stands.
        await server.WaitPost(() =>
        {
            foreach (var pipe in em.AllEntities<WGCathedralPipeComponent>().Where(e => em.GetComponent<TransformComponent>(e).GridUid == grid))
                em.DeleteEntity(pipe);
        });
        await pair.RunTicksSync(ticks * 3);
        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<WGCathedralGridComponent>(grid).Silenced, Is.True);
            var left = em.EntityQuery<WGCathedralCongregantComponent, TransformComponent>().Count(e => e.Item2.GridUid == grid);
            Assert.That(left, Is.Zero, "Congregants were still seated after the hymn stopped.");
            var risen = em.EntityQuery<MetaDataComponent, TransformComponent>()
                .Count(e => e.Item1.EntityPrototype?.ID.StartsWith("WGRemade") == true && e.Item2.GridUid == grid);
            Assert.That(risen, Is.EqualTo(Congregants), "The congregation should stand as Remade.");
        });

        // A player's death goes on the Wall of Names, in the database.
        string name = default!;
        EntityUid fallen = default;
        await server.WaitPost(() =>
        {
            var mob = fallen = em.SpawnAttachedTo("MobHuman", new EntityCoordinates(grid, new Vector2(25.5f, 3.5f)));
            // Tests that share a server share its Wall.
            server.System<MetaDataSystem>().SetEntityName(mob, name = "Cathedral Test Fallen");
            var minds = server.System<SharedMindSystem>();
            var mind = minds.CreateMind(pair.Player!.UserId, name);
            minds.TransferTo(mind.Owner, mob);
            server.System<MobStateSystem>().ChangeMobState(mob, MobState.Dead);
        });
        // A death settles before it goes on the Wall.
        await pair.RunTicksSync(ticks * 32);
        var db = server.ResolveDependency<IServerDbManager>();
        var (names, total) = await db.GetCathedralNamesAsync(0, 40, name);
        Assert.That(total, Is.GreaterThan(0), "The death never reached the Wall of Names.");
        Assert.That(names.Any(n => n.Name == name && n.Deaths >= 1 && n.Fate == WGFate.Fell), Is.True);

        // Someone who dies and goes into cryo before it settles isn't counted.
        string sleeper = default!;
        await server.WaitPost(() =>
        {
            var mob = em.SpawnAttachedTo("MobHuman", new EntityCoordinates(grid, new Vector2(25.5f, 3.5f)));
            server.System<MetaDataSystem>().SetEntityName(mob, sleeper = "Cathedral Test Sleeper");
            var minds = server.System<SharedMindSystem>();
            var mind = minds.CreateMind(pair.Player!.UserId, sleeper);
            minds.TransferTo(mind.Owner, mob);
            server.System<MobStateSystem>().ChangeMobState(mob, MobState.Dead);
            em.EventBus.RaiseLocalEvent(mob, new CryosleepEnterEvent(mob, pair.Player!.UserId), true);
        });
        await pair.RunTicksSync(ticks * 32);
        (_, total) = await db.GetCathedralNamesAsync(0, 40, sleeper);
        Assert.That(total, Is.Zero, "A body that went into cryo was counted as a death.");

        // The dead who rise Remade, and the living who answer the Choir, are remembered as such.
        string convert = default!;
        EntityUid member = default;
        await server.WaitPost(() =>
        {
            var risen = new WGRemadeRisenEvent(fallen, fallen);
            em.EventBus.RaiseLocalEvent(fallen, ref risen, true);

            var mob = member = em.SpawnAttachedTo("MobHuman", new EntityCoordinates(grid, new Vector2(25.5f, 3.5f)));
            server.System<MetaDataSystem>().SetEntityName(mob, convert = "Cathedral Test Convert");
            var minds = server.System<SharedMindSystem>();
            var mind = minds.CreateMind(pair.Player!.UserId, convert);
            minds.TransferTo(mind.Owner, mob);
            em.EnsureComponent<WGChoirMemberComponent>(mob);
        });
        await pair.RunTicksSync(ticks);
        (names, _) = await db.GetCathedralNamesAsync(0, 40, name);
        Assert.That(names.Any(n => n.Name == name && n.Fate == WGFate.Remade), Is.True, "A Remade rising wasn't marked.");
        (names, _) = await db.GetCathedralNamesAsync(0, 40, convert);
        Assert.That(names.Any(n => n.Name == convert && n.Fate == WGFate.Choir && n.Deaths == 0), Is.True,
            "Joining the Choir wasn't remembered.");

        // A member who dies gets up again, so it is no death for the Wall.
        await server.WaitPost(() => server.System<MobStateSystem>().ChangeMobState(member, MobState.Dead));
        await pair.RunTicksSync(ticks * 32);
        (names, _) = await db.GetCathedralNamesAsync(0, 40, convert);
        Assert.That(names.Single(n => n.Name == convert).Deaths, Is.Zero, "A Choir member's fall was counted as a death.");

        await pair.CleanReturnAsync();
    }
}
