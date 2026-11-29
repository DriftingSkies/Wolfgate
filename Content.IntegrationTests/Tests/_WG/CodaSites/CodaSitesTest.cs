#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.Server._WG.CodaSites;
using Content.Server.Power.Components;
using Content.Shared.Buckle;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Mind;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._WG.CodaSites;

/// <summary>
/// The Coda's sites load, and their mechanics run: the keeper keeps the sheltered Lighthouse, the Last Anchor holds and
/// fails, a Hospice cot heals, the Orchard's vines creep, the Waiting Room calls a number,
/// the Graveyard's rocks are numbered and the Broadcast Tower's mast stands.
/// </summary>
[TestFixture]
[TestOf(typeof(WGCodaSiteSystem))]
public sealed class CodaSitesTest
{
    private static readonly string[] Sites =
        { "lighthouse", "last_anchor", "hospice", "orchard", "graveyard", "waiting_room", "broadcast_tower" };

    /// <summary>A placed site, a single grid or a whole map of them, is never taken by grid cleanup while nobody is near.</summary>
    [Test]
    public async Task PlacedSitesAreSpared()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.EntMan;
        var map = await pair.CreateTestMap();

        await server.WaitAssertion(() =>
        {
            entMan.System<Content.Server._WG.Lattice.WGLatticeSystem>().Setup(map.MapUid);
            var sites = entMan.System<WGCodaSiteSystem>();
            var protos = server.ResolveDependency<IPrototypeManager>();
            foreach (var id in new[] { "WGCodaSiteLighthouse", "WGCodaSiteEcho" })
            {
                var before = Grids(entMan, map.MapUid);
                Assert.That(sites.TryPlace(map.MapUid, protos.Index<Content.Shared._WG.CodaSites.WGCodaSitePrototype>(id), out _), Is.True, $"{id} wasn't placed.");
                var added = Grids(entMan, map.MapUid).Except(before).ToList();
                Assert.That(added, Is.Not.Empty, $"{id} added no grid.");
                Assert.That(added.All(entMan.HasComponent<Content.Server._Mono.Cleanup.CleanupImmuneComponent>), Is.True,
                    $"a grid of {id} can be taken by grid cleanup.");
            }
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>The Echo's figures are of many trades, and every one is stood on clear floor aboard, never in a wall.</summary>
    [Test]
    public async Task EchoFiguresStandOnClearFloor()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.EntMan;
        var map = await pair.CreateTestMap();
        var sites = entMan.System<WGCodaSiteSystem>();
        EntityUid echo = default;

        await server.WaitAssertion(() =>
        {
            entMan.System<Content.Server._WG.Lattice.WGLatticeSystem>().Setup(map.MapUid);
            var protos = server.ResolveDependency<IPrototypeManager>();
            Assert.That(sites.TryPlace(map.MapUid, protos.Index<Content.Shared._WG.CodaSites.WGCodaSitePrototype>("WGCodaSiteEcho"), out echo),
                Is.True, "The Echo wasn't placed.");
        });
        // It decays on the next site tick, and its figures settle on the one after.
        await pair.RunSeconds(4f);

        await server.WaitAssertion(() =>
        {
            var maps = entMan.System<SharedMapSystem>();
            var trades = new HashSet<string>();
            var figures = 0;
            var query = entMan.EntityQueryEnumerator<WGEchoFigureComponent, WGCodaRoutineComponent, TransformComponent>();
            while (query.MoveNext(out var uid, out _, out var routine, out var xform))
            {
                if (xform.MapUid != map.MapUid)
                    continue;

                figures++;
                trades.Add(entMan.GetComponent<MetaDataComponent>(uid).EntityPrototype!.ID);
                Assert.That(routine.Settled, Is.True, $"{entMan.ToPrettyString(uid)} never settled.");
                Assert.That(xform.GridUid, Is.Not.Null, $"{entMan.ToPrettyString(uid)} is in space.");
                var gridComp = entMan.GetComponent<Robust.Shared.Map.Components.MapGridComponent>(xform.GridUid!.Value);
                var tile = maps.TileIndicesFor(xform.GridUid.Value, gridComp, xform.Coordinates);
                Assert.That(sites.TryFindStand(xform.GridUid.Value, gridComp, tile, 0, out _), Is.True,
                    $"{entMan.ToPrettyString(uid)} isn't on clear floor at {tile}.");
            }

            // Central can't be damaged; its Echo is cracked as it decays.
            Assert.That(entMan.HasComponent<Content.Shared._Mono.GridGodModeComponent>(echo), Is.False, "The Echo can't be damaged.");
            var cracked = entMan.EntityQuery<DamageableComponent, TransformComponent>()
                .Count(e => e.Item2.GridUid == echo && e.Item1.TotalDamage > 0);
            Assert.That(cracked, Is.GreaterThan(0), "None of the Echo's windows cracked.");

            Assert.That(figures, Is.GreaterThanOrEqualTo(8), "The Echo has too few figures.");
            Assert.That(trades, Has.Count.GreaterThanOrEqualTo(6), "The Echo's figures are all of a kind.");
        });

        await pair.CleanReturnAsync();
    }

    private static HashSet<EntityUid> Grids(IEntityManager entMan, EntityUid map)
    {
        var grids = new HashSet<EntityUid>();
        var query = entMan.EntityQueryEnumerator<Robust.Shared.Map.Components.MapGridComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.MapUid == map)
                grids.Add(uid);
        }

        return grids;
    }

    /// <summary>
    /// The sites' people are dressed, keep a round, are never left standing in a wall and are put back aboard if they
    /// end up in space.
    /// </summary>
    [Test]
    public async Task PeopleKeepTheirRoundsAndTheirGrids()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var em = server.EntMan;
        var map = await pair.CreateTestMap();
        var sites = server.System<WGCodaSiteSystem>();
        var xforms = server.System<SharedTransformSystem>();
        var maps = server.System<SharedMapSystem>();
        var inventory = server.System<Content.Shared.Inventory.InventorySystem>();
        EntityUid lighthouse = default, hospice = default, keeper = default, walled = default;
        Vector2 started = default;

        await server.WaitPost(() =>
        {
            var loader = server.System<MapLoaderSystem>();
            Assert.That(loader.TryLoadGrid(map.MapId, new ResPath("/Maps/_WG/CodaSites/lighthouse.yml"), out var grid), Is.True);
            lighthouse = grid!.Value.Owner;
            Assert.That(loader.TryLoadGrid(map.MapId, new ResPath("/Maps/_WG/PlanetPois/planetary_hospital.yml"), out var second,
                offset: new Vector2(300f, 0f)), Is.True);
            hospice = second!.Value.Owner;
            sites.PrepareHospice(hospice);

            keeper = Find<WGLighthouseKeeperComponent>(em, lighthouse);
            started = em.GetComponent<TransformComponent>(keeper).LocalPosition;
            // Spawned inside the tower's wall: it has to be moved out.
            walled = em.SpawnEntity("WGEchoFigureJanitor", new EntityCoordinates(lighthouse, new Vector2(-5.5f, -2.5f)));

            // A visitor in the keeper's room, so he goes about his round.
            var player = em.SpawnEntity("MobHuman", new EntityCoordinates(lighthouse, new Vector2(12.5f, 0.5f)));
            var minds = server.System<SharedMindSystem>();
            minds.TransferTo(minds.CreateMind(pair.Player!.UserId, "Test Visitor").Owner, player);
        });
        await pair.RunSeconds(3f);

        await server.WaitAssertion(() =>
        {
            var worn = new Dictionary<string, string>
            {
                ["jumpsuit"] = "WGMeridianClothingUnderRankCivilianChaplainDivineArcher",
                ["outerClothing"] = "WGMeridianClothingSuitHoodedChaplainHoodieDivineArcher",
                ["head"] = "WGMeridianClothingHeadHoodedChaplainHoodDivineArcher",
                ["gloves"] = "WGMeridianClothingGlovesDivineArcher",
                ["shoes"] = "WGMeridianClothingShoesDivineArcher",
                ["neck"] = "WGMeridianClothingNeckGreyscaled",
            };
            foreach (var (slot, proto) in worn)
            {
                Assert.That(inventory.TryGetSlotEntity(keeper, slot, out var item), Is.True, $"The keeper has nothing in {slot}.");
                Assert.That(em.GetComponent<MetaDataComponent>(item!.Value).EntityPrototype?.ID, Is.EqualTo(proto));
                Assert.That(em.HasComponent<Content.Shared.Interaction.Components.UnremoveableComponent>(item.Value), Is.True,
                    $"The keeper's {slot} can be taken off him.");
            }

            Assert.That(Stands(walled), Is.True, "A figure spawned in a wall was left there.");

            var attendants = em.EntityQuery<WGHospiceAttendantComponent, TransformComponent>()
                .Where(a => a.Item2.GridUid == hospice).Select(a => a.Item2.Owner).ToList();
            Assert.That(attendants, Has.Count.EqualTo(2), "The Hospice needs its two attendants.");
            foreach (var attendant in attendants)
            {
                Assert.That(Stands(attendant), Is.True, "An attendant isn't on clear floor.");
                Assert.That(inventory.TryGetSlotEntity(attendant, "outerClothing", out _), Is.True, "An attendant should be dressed.");
            }

            // Every kind of Echo figure is dressed for its trade.
            var protos = server.ResolveDependency<IPrototypeManager>();
            var kinds = 0;
            foreach (var proto in protos.EnumeratePrototypes<EntityPrototype>())
            {
                if (proto.Abstract || !proto.TryGetComponent<WGEchoFigureComponent>(out var figure, em.ComponentFactory) || !figure.Persona)
                    continue;

                kinds++;
                var spawned = em.SpawnEntity(proto.ID, new EntityCoordinates(lighthouse, new Vector2(2.5f, 2.5f)));
                Assert.That(inventory.TryGetSlotEntity(spawned, "jumpsuit", out _), Is.True, $"{proto.ID} isn't dressed.");
                em.DeleteEntity(spawned);
            }

            Assert.That(kinds, Is.GreaterThanOrEqualTo(10), "The Echo needs its kinds of figure.");
        });

        // He leaves where he was mapped and stays aboard, on floor, all the while.
        var moved = 0f;
        for (var i = 0; i < 30; i++)
        {
            await pair.RunSeconds(2f);
            await server.WaitAssertion(() =>
            {
                var xform = em.GetComponent<TransformComponent>(keeper);
                Assert.That(xform.GridUid, Is.EqualTo(lighthouse), "The keeper left the Lighthouse.");
                var gridComp = em.GetComponent<Robust.Shared.Map.Components.MapGridComponent>(lighthouse);
                Assert.That(maps.GetTileRef(lighthouse, gridComp, maps.TileIndicesFor(lighthouse, gridComp, xform.Coordinates)).Tile.IsEmpty,
                    Is.False, "The keeper walked off the floor.");
                moved = Math.Max(moved, (xform.LocalPosition - started).Length());
            });
        }

        Assert.That(moved, Is.GreaterThan(2f), "The keeper never left his post.");

        // Thrown into space, he is back aboard at once.
        await server.WaitPost(() => xforms.SetCoordinates(keeper, new EntityCoordinates(map.MapUid, new Vector2(-200f, -200f))));
        await pair.RunSeconds(2.5f);
        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<TransformComponent>(keeper).GridUid, Is.EqualTo(lighthouse), "The keeper was left in space.");
        });

        await pair.CleanReturnAsync();

        bool Stands(EntityUid uid)
        {
            var xform = em.GetComponent<TransformComponent>(uid);
            if (xform.GridUid is not { } grid)
                return false;

            var gridComp = em.GetComponent<Robust.Shared.Map.Components.MapGridComponent>(grid);
            return sites.TryFindStand(grid, gridComp, maps.TileIndicesFor(grid, gridComp, xform.Coordinates), 0, out _);
        }
    }

    /// <summary>
    /// The keeper takes no notice of a ghost, greets the living, answers by the topic that fits best, goes further when
    /// asked why, and has no sleeper's mark over his head.
    /// </summary>
    [Test]
    public async Task KeeperTalksToTheLivingOnly()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var em = server.EntMan;
        var map = await pair.CreateTestMap();
        var chat = server.System<Content.Server.Chat.Systems.ChatSystem>();
        var user = pair.Player!.UserId;
        EntityUid keeper = default, player = default;
        Vector2 started = default;

        await server.WaitPost(() =>
        {
            Assert.That(server.System<MapLoaderSystem>().TryLoadGrid(map.MapId, new ResPath("/Maps/_WG/CodaSites/lighthouse.yml"),
                out var grid), Is.True);
            keeper = Find<WGLighthouseKeeperComponent>(em, grid!.Value.Owner);
            started = em.GetComponent<TransformComponent>(keeper).LocalPosition;
            // A ghost at his elbow.
            var ghost = em.SpawnEntity("MobObserver", new EntityCoordinates(grid.Value.Owner, new Vector2(12.5f, 0.5f)));
            server.PlayerMan.SetAttachedEntity(pair.Player, ghost);
        });
        await pair.RunSeconds(25f);

        await server.WaitAssertion(() =>
        {
            var routine = em.GetComponent<WGCodaRoutineComponent>(keeper);
            Assert.That(routine.Met, Is.Empty, "The keeper greeted a ghost.");
            Assert.That((em.GetComponent<TransformComponent>(keeper).LocalPosition - started).Length(), Is.LessThan(0.1f),
                "The keeper went about his round for a ghost.");
            Assert.That(em.HasComponent<Content.Shared.SSDIndicator.SSDIndicatorComponent>(keeper), Is.False,
                "The keeper has a sleeper's mark over his head.");

            // The same player, alive and beside him.
            player = em.SpawnEntity("MobHuman", em.GetComponent<TransformComponent>(keeper).Coordinates.Offset(new Vector2(1f, -1f)));
            var minds = server.System<SharedMindSystem>();
            minds.TransferTo(minds.CreateMind(user, "Test Visitor").Owner, player);
        });
        await pair.RunSeconds(2f);

        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<WGCodaRoutineComponent>(keeper).Met, Does.Contain(user), "The keeper didn't greet a visitor.");
            // "who" alone would be his name; "who built" and "pillars" make it the builders.
            chat.TrySendInGameICMessage(player, "Who built the pillars?", Content.Shared.Chat.InGameICChatType.Speak, false);
        });
        await pair.RunSeconds(4f);

        await server.WaitAssertion(() =>
        {
            var routine = em.GetComponent<WGCodaRoutineComponent>(keeper);
            Assert.That(routine.Thread.TryGetValue(user, out var thread) ? thread.Topic : null, Is.EqualTo("builders"),
                "The keeper took the wrong topic.");
            Assert.That(routine.Told[(user, "builders")], Is.EqualTo(1));
            chat.TrySendInGameICMessage(player, "Why?", Content.Shared.Chat.InGameICChatType.Speak, false);
        });
        await pair.RunSeconds(4f);

        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<WGCodaRoutineComponent>(keeper).Told[(user, "builders")], Is.EqualTo(2),
                "Asked why, the keeper didn't go on with what he was saying.");
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// The Last Anchor is powered from the moment it first holds, and its failing puts out the site's own lights without
    /// touching one a visitor set down.
    /// </summary>
    [Test]
    public async Task LastAnchorHoldsFromTheStartAndLeavesCarriedLights()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var em = server.EntMan;
        var map = await pair.CreateTestMap();
        EntityUid core = default, lantern = default;

        await server.WaitPost(() =>
        {
            Assert.That(server.System<MapLoaderSystem>().TryLoadGrid(map.MapId, new ResPath("/Maps/_WG/CodaSites/last_anchor.yml"),
                out var grid), Is.True);
            core = Find<WGLastAnchorComponent>(em, grid!.Value.Owner);
            // A visitor's lantern, switched off, on the deck beside the core.
            lantern = em.SpawnEntity("FlashlightLantern", em.GetComponent<TransformComponent>(core).Coordinates.Offset(new Vector2(1f, 0f)));
        });
        await pair.RunSeconds(2.5f);

        await server.WaitAssertion(() =>
        {
            var anchor = em.GetComponent<WGLastAnchorComponent>(core);
            Assert.That(anchor.Holding, Is.True);
            Assert.That(em.GetComponent<ApcPowerReceiverComponent>(core).NeedsPower, Is.False,
                "The anchor says it holds, but has no power to hold with.");
            Assert.That(em.GetComponent<Robust.Server.GameObjects.PointLightComponent>(lantern).Enabled, Is.False,
                "The test's lantern should start switched off.");
            // Fail now, and hold again a second later.
            anchor.FailTime = TimeSpan.FromSeconds(1);
            anchor.NextSwitch = server.ResolveDependency<IGameTiming>().CurTime;
        });
        await pair.RunSeconds(4f);

        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<WGLastAnchorComponent>(core).Holding, Is.True, "The anchor should hold again.");
            Assert.That(em.GetComponent<Robust.Server.GameObjects.PointLightComponent>(lantern).Enabled, Is.False,
                "The anchor switched on a lantern that isn't its own.");
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>A ghost is nobody to the sites: the Orchard's vines don't creep for one and the Waiting Room gives it no ticket.</summary>
    [Test]
    public async Task SitesTakeNoNoticeOfGhosts()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var em = server.EntMan;
        var map = await pair.CreateTestMap();
        var xforms = server.System<SharedTransformSystem>();
        EntityUid orchard = default, waiting = default, ghost = default;
        var vinesBefore = 0;

        await server.WaitPost(() =>
        {
            var loader = server.System<MapLoaderSystem>();
            Assert.That(loader.TryLoadGrid(map.MapId, new ResPath("/Maps/_WG/CodaSites/orchard.yml"), out var first), Is.True);
            orchard = first!.Value.Owner;
            Assert.That(loader.TryLoadGrid(map.MapId, new ResPath("/Maps/_WG/CodaSites/waiting_room.yml"), out var second,
                offset: new Vector2(300f, 0f)), Is.True);
            waiting = second!.Value.Owner;

            var root = Find<WGOrchardRootComponent>(em, orchard);
            em.GetComponent<WGOrchardRootComponent>(root).GrowEvery = TimeSpan.FromSeconds(1);
            vinesBefore = em.EntityQuery<WGOrchardVineComponent, TransformComponent>().Count(e => e.Item2.GridUid == orchard);
            // Where a living player draws the vines in SitesLoadAndRun.
            ghost = em.SpawnEntity("MobObserver", em.GetComponent<TransformComponent>(root).Coordinates.Offset(new Vector2(6f, 0f)));
            server.PlayerMan.SetAttachedEntity(pair.Player, ghost);
        });
        await pair.RunSeconds(5f);

        await server.WaitAssertion(() =>
        {
            var vines = em.EntityQuery<WGOrchardVineComponent, TransformComponent>().Count(e => e.Item2.GridUid == orchard);
            Assert.That(vines, Is.EqualTo(vinesBefore), "The vines crept towards a ghost.");
            var board = Find<WGWaitingBoardComponent>(em, waiting);
            xforms.SetCoordinates(ghost, em.GetComponent<TransformComponent>(board).Coordinates);
        });
        await pair.RunSeconds(3f);

        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<TransformComponent>(ghost).GridUid, Is.EqualTo(waiting), "The ghost isn't aboard the Waiting Room.");
            Assert.That(em.GetComponent<WGWaitingBoardComponent>(Find<WGWaitingBoardComponent>(em, waiting)).Ticketed, Is.Empty,
                "The Waiting Room gave a ghost a ticket.");
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task SitesLoadAndRun()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var em = server.EntMan;
        var ticks = (int) server.ResolveDependency<IGameTiming>().TickRate;
        var map = await pair.CreateTestMap();
        var grids = new Dictionary<string, EntityUid>();
        EntityUid player = default;

        await server.WaitPost(() =>
        {
            var loader = server.System<MapLoaderSystem>();
            for (var i = 0; i < Sites.Length; i++)
            {
                var path = Sites[i] == "hospice" ? "/Maps/_WG/PlanetPois/planetary_hospital.yml" : $"/Maps/_WG/CodaSites/{Sites[i]}.yml";
                Assert.That(loader.TryLoadGrid(map.MapId, new ResPath(path), out var grid,
                    offset: new Vector2(i * 300f, 0f)), Is.True, $"{Sites[i]} should load.");
                grids[Sites[i]] = grid!.Value.Owner;
                if (Sites[i] == "hospice")
                    server.System<WGCodaSiteSystem>().PrepareHospice(grid.Value.Owner);
            }

            em.GetComponent<WGLastAnchorComponent>(Find<WGLastAnchorComponent>(em, grids["last_anchor"])).HoldTime = TimeSpan.FromSeconds(1);
            em.GetComponent<WGLastAnchorComponent>(Find<WGLastAnchorComponent>(em, grids["last_anchor"])).FailTime = TimeSpan.FromSeconds(1);
            foreach (var cot in em.EntityQuery<WGHospiceCotComponent>())
                cot.HealTime = TimeSpan.FromSeconds(1);
            em.GetComponent<WGOrchardRootComponent>(Find<WGOrchardRootComponent>(em, grids["orchard"])).GrowEvery = TimeSpan.FromSeconds(1);
            var board = em.GetComponent<WGWaitingBoardComponent>(Find<WGWaitingBoardComponent>(em, grids["waiting_room"]));
            board.CallEvery = TimeSpan.FromSeconds(1);
            // Only those who have been aboard are called; the test's player has a ticket.
            board.Ticketed.Add(pair.Player!.UserId);

            // A player, later moved to the Orchard's clearing.
            player = em.SpawnEntity("MobHuman", new EntityCoordinates(grids["hospice"], new Vector2(10.5f, 5.5f)));
            var minds = server.System<SharedMindSystem>();
            var mind = minds.CreateMind(pair.Player!.UserId, "Test Visitor");
            minds.TransferTo(mind.Owner, player);
        });
        await pair.RunTicksSync(ticks * 6);

        await server.WaitAssertion(() =>
        {
            var keeper = Find<WGLighthouseKeeperComponent>(em, grids["lighthouse"]);
            Assert.That(keeper, Is.Not.EqualTo(EntityUid.Invalid), "The keeper is missing.");
            var inventory = server.System<Content.Shared.Inventory.InventorySystem>();
            Assert.That(inventory.TryGetSlotEntity(keeper, "jumpsuit", out _), Is.True, "The keeper should be dressed.");
            var figure = em.SpawnEntity("WGEchoFigure", new EntityCoordinates(grids["hospice"], new Vector2(4.5f, 4.5f)));
            Assert.That(inventory.TryGetSlotEntity(figure, "jumpsuit", out _), Is.True, "An Echo figure should be dressed.");
            Assert.That(em.HasComponent<Content.Shared._WG.Lattice.WGLatticeShelterComponent>(grids["lighthouse"]), Is.True,
                "The Lighthouse should shelter.");
            var docks = em.EntityQuery<Content.Server.Shuttles.Components.DockingComponent, TransformComponent>()
                .Count(d => d.Item2.GridUid == grids["hospice"]);
            Assert.That(docks, Is.GreaterThanOrEqualTo(2), "The Hospice's seal needs docking airlocks to get in by.");
            Assert.That(Find<WGBroadcastTowerComponent>(em, grids["broadcast_tower"]), Is.Not.EqualTo(EntityUid.Invalid));
            var rocks = em.EntityQuery<WGGraveRockComponent, TransformComponent>().Where(e => e.Item2.GridUid == grids["graveyard"]).ToList();
            Assert.That(rocks, Has.Count.GreaterThan(20), "The Graveyard needs its rocks.");
            Assert.That(rocks.Select(r => r.Item1.Index).Distinct().Count(), Is.EqualTo(rocks.Count), "Grave rocks need their own numbers.");

            Assert.That(em.GetComponent<WGWaitingBoardComponent>(Find<WGWaitingBoardComponent>(em, grids["waiting_room"])).Number,
                Is.GreaterThan(0), "The board never called a number.");
        });

        // The Last Anchor switches between holding and failing, its power going with it, and comes back to holding.
        EntityUid core = default;
        await server.WaitPost(() =>
        {
            core = Find<WGLastAnchorComponent>(em, grids["last_anchor"]);
            var anchor = em.GetComponent<WGLastAnchorComponent>(core);
            // It has already cycled above on a one-second hold; start it from holding, due to fail now.
            anchor.Holding = true;
            anchor.FailTime = TimeSpan.FromSeconds(3);
            anchor.HoldTime = TimeSpan.FromSeconds(30);
            anchor.NextSwitch = server.ResolveDependency<IGameTiming>().CurTime;
        });
        await pair.RunSeconds(1.5f);
        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<WGLastAnchorComponent>(core).Holding, Is.False, "The anchor should have failed.");
            Assert.That(em.GetComponent<ApcPowerReceiverComponent>(core).NeedsPower, Is.True, "A failing anchor loses its power.");
        });
        await pair.RunSeconds(4f);
        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<WGLastAnchorComponent>(core).Holding, Is.True, "The anchor should hold again.");
            Assert.That(em.GetComponent<ApcPowerReceiverComponent>(core).NeedsPower, Is.False, "Holding again, it needs no power.");
        });

        // A hurt visitor laid on a Hospice cot is healed; the player at the Orchard draws its vines.
        EntityUid patient = default;
        int vinesBefore = 0;
        await server.WaitPost(() =>
        {
            var cot = Find<WGHospiceCotComponent>(em, grids["hospice"]);
            patient = em.SpawnEntity("MobHuman", em.GetComponent<TransformComponent>(cot).Coordinates);
            var brute = server.ResolveDependency<IPrototypeManager>().Index<DamageTypePrototype>("Blunt");
            server.System<DamageableSystem>().TryChangeDamage(patient, new DamageSpecifier(brute, 30), true);
            Assert.That(server.System<SharedBuckleSystem>().TryBuckle(patient, null, cot), Is.True, "The patient couldn't lie down.");

            var root = Find<WGOrchardRootComponent>(em, grids["orchard"]);
            vinesBefore = em.EntityQuery<WGOrchardVineComponent, TransformComponent>().Count(e => e.Item2.GridUid == grids["orchard"]);
            server.System<SharedTransformSystem>().SetCoordinates(player,
                em.GetComponent<TransformComponent>(root).Coordinates.Offset(new Vector2(6f, 0f)));
        });
        await pair.RunTicksSync(ticks * 4);
        await server.WaitAssertion(() =>
        {
            Assert.That(em.GetComponent<DamageableComponent>(patient).TotalDamage.Float(), Is.Zero, "The cot didn't heal.");
            var vines = em.EntityQuery<WGOrchardVineComponent, TransformComponent>().Count(e => e.Item2.GridUid == grids["orchard"]);
            Assert.That(vines, Is.GreaterThan(vinesBefore), "The vines didn't creep towards the player.");
        });

        await pair.CleanReturnAsync();
    }

    private static EntityUid Find<T>(IEntityManager em, EntityUid grid) where T : IComponent
    {
        var query = em.EntityQueryEnumerator<T, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.GridUid == grid)
                return uid;
        }

        return EntityUid.Invalid;
    }
}
