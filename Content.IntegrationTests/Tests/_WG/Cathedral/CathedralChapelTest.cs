#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Pair;
using Content.IntegrationTests.Tests._WG.Planets;
using Content.Server._WG.Cathedral.Chapels;
using Content.Server._WG.Cathedral.Feasts;
using Content.Server._WG.Cathedral.Procession;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.People;
using Content.Server._WG.Numob;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.People;
using Content.Shared._WG.Cathedral.World;
using Content.Shared._WG.Lattice;
using Content.Shared._WG.Planets;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Interaction;
using Content.Shared.Movement.Pulling.Components;
using Content.Shared.Movement.Pulling.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>The chapels: what they hang on gives on the stroke and only before somebody's eyes, and their keepers and altars.</summary>
[TestFixture]
[TestOf(typeof(WGCathedralChapelSystem))]
public sealed class CathedralChapelTest
{
    private const WGCathedralChapelKind Belfry = WGCathedralChapelKind.Belfry, Cells = WGCathedralChapelKind.Cells;

    /// <summary>A small world with two chapels, its timetable drawn.</summary>
    private sealed record Place(TestPair Pair, Entity<WGCathedralLandComponent> Ground, WGCathedralChapelsComponent Chapels, WGTimetableComponent Table)
    {
        public IEntityManager Ent => Pair.Server.EntMan;
        public TimeSpan Now => Pair.Server.ResolveDependency<IGameTiming>().CurTime;
        public WGCathedralChapelSystem System => Ent.System<WGCathedralChapelSystem>();
        public SharedTransformSystem Transform => Ent.System<SharedTransformSystem>();

        public WGCathedralChapel Of(WGCathedralChapelKind kind) => Chapels.Chapels.First(chapel => chapel.Kind == kind);

        /// <summary>Runs until so many seconds into the breath.</summary>
        public async Task Until(double into)
        {
            var wait = 0.0;
            await Pair.Server.WaitPost(() => wait = (into - WGCathedralBreath.At(Now) + WGCathedralBreath.Length) % WGCathedralBreath.Length);
            // It is that time already: the next breath's.
            if (wait < 2)
                wait += WGCathedralBreath.Length;

            await PlanetFixture.RunWorldSeconds(Pair, (float) wait);
        }

        public void Hit(EntityUid uid, float amount)
        {
            var blunt = Pair.Server.ResolveDependency<IPrototypeManager>().Index<DamageTypePrototype>("Blunt");
            Ent.System<DamageableSystem>().TryChangeDamage(uid, new DamageSpecifier(blunt, amount), ignoreResistances: true);
        }

        public WGPartState[] States(WGCathedralChapelKind kind) => Of(kind).Parts.Select(part => part.State).ToArray();
    }

    private static async Task<Place> Build(TestPair pair, int seed)
    {
        var (_, ground) = await CathedralWorldTest.Build(pair, seed);
        var entMan = pair.Server.EntMan;
        var table = entMan.GetComponent<WGTimetableComponent>(ground);
        await CathedralTestGround.Done(pair, () => table.Table != null);
        Assert.That(table.Table, Is.Not.Null, "The timetable was never drawn.");
        return new Place(pair, (ground, entMan.GetComponent<WGCathedralLandComponent>(ground)), entMan.GetComponent<WGCathedralChapelsComponent>(ground), table);
    }

    /// <summary>The six hang on 25 things between them, one for each breath of a rising, and each kind has its keepers and an altar.</summary>
    [Test]
    public async Task ThereAreTwentyFive()
    {
        await using var pair = await PoolManager.GetServerClient();
        await CathedralTestGround.NewRound(pair);
        var server = pair.Server;
        var proto = server.ResolveDependency<IPrototypeManager>();
        Dictionary<WGCathedralChapelKind, WGCathedralBuildingPrototype> chapels = new();
        await server.WaitPost(() => chapels = CathedralMapTest.Land(proto).Chapels.ToDictionary(pair => pair.Key, pair => proto.Index(pair.Value)));
        Assert.That(chapels.Keys, Is.EquivalentTo(Enum.GetValues<WGCathedralChapelKind>()));
        var parts = 0;
        foreach (var (kind, building) in chapels)
        {
            var marks = await CathedralMapTest.Marks(pair, building);
            int Count(WGCathedralPostKind what) => marks.Count(mark => mark.Kind == what);
            var numbers = marks.Where(mark => mark.Kind == WGCathedralPostKind.Part).Select(mark => mark.Number).ToHashSet();
            Assert.Multiple(() =>
            {
                Assert.That(numbers, Is.EquivalentTo(Enumerable.Range(1, numbers.Count)), $"The parts of the {kind} aren't numbered from one.");
                Assert.That(Count(WGCathedralPostKind.Keeper), Is.EqualTo(kind == WGCathedralChapelKind.OrganLoft ? 2 : 1), $"Keepers of the {kind}.");
                Assert.That(Count(WGCathedralPostKind.Altar), Is.GreaterThan(0), $"The {kind} has no altar.");
                Assert.That(Count(WGCathedralPostKind.Portrait), Is.EqualTo(2), $"Portraits at the door of the {kind}.");
                Assert.That(Count(WGCathedralPostKind.Station), Is.EqualTo(kind switch
                {
                    WGCathedralChapelKind.Kennel => 4,
                    WGCathedralChapelKind.CharnelHouse => 6,
                    WGCathedralChapelKind.Cells => 12,
                    _ => 0,
                }), $"Where the keeper of the {kind} goes.");
            });
            parts += numbers.Count;
        }

        Assert.That(parts, Is.EqualTo(25));
        await pair.CleanReturnAsync();
    }

    /// <summary>Cut chains go one a stroke while a visitor looks, from close by if every lamp is out. With the last the bell falls, and the alarm and stroke stop until it is mended.</summary>
    [Test]
    public async Task OneToAStroke()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var place = await Build(pair, 3);
        var belfry = place.Of(Belfry);
        var feasts = place.Ent.System<WGCathedralFeastSystem>();
        WGChapelLight Altar() => place.Ent.GetComponent<WGChapelLightComponent>(WGCathedralChapelSystem.Places(place.Ground.Comp, Belfry, WGCathedralPostKind.Altar).First().Entity!.Value).Says;
        EntityUid deck = default;
        var spot = Vector2.Zero;
        await server.WaitAssertion(() =>
        {
            Assert.That(belfry.Parts, Has.Count.EqualTo(3));
            Assert.That(place.System.Has(Belfry), Is.True, "Nobody is at the rope.");
            Assert.That(place.System.Kept(Belfry), Is.True);
            Assert.That(belfry.Hung?.Uid, Is.Not.Null, "There is no bell.");
            deck = belfry.Parts[0].Pieces[0].At.EntityId;
            // In the corner that has all three in front of it and none of them near.
            var (left, right, front) = (belfry.Parts[0].Pieces[0].At.Position, belfry.Parts[1].Pieces[0].At.Position, belfry.Parts[2].Pieces[0].At.Position);
            spot = front - Vector2.Normalize(right - left) * 4f - Vector2.Normalize((left + right) / 2f - front) * 2f;
        });
        var viewer = await PlanetFixture.AttachViewer(pair, deck, spot);
        await place.Until(60);
        await server.WaitAssertion(() =>
        {
            foreach (var part in belfry.Parts)
            {
                place.Hit(part.Pieces[0].Uid!.Value, 59);
                Assert.That(part.State, Is.EqualTo(WGPartState.Whole));
                place.Hit(part.Pieces[0].Uid!.Value, 2);
                Assert.That(part.State, Is.EqualTo(WGPartState.Through));
            }

            Look(place, viewer, belfry.Hung!.At.Position);
            feasts.Keep("WGFeastLampsOut");
        });

        // Nobody can see that from the corner in the dark.
        await place.Until(1);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.States(Belfry), Has.All.EqualTo(WGPartState.Whole), "They are seen across the room with every lamp out.");
            feasts.Keep(null);
            foreach (var part in belfry.Parts)
                place.Hit(part.Pieces[0].Uid!.Value, 80);
        });

        // In front of open eyes one goes, and no more than one.
        await place.Until(67.5);
        await server.WaitAssertion(() => Assert.That(place.States(Belfry), Has.All.EqualTo(WGPartState.Through), "They don't hold until the stroke."));
        await place.Until(1);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.States(Belfry).Count(state => state == WGPartState.Gone), Is.EqualTo(1), $"They went as {string.Join(", ", place.States(Belfry))}.");
            Assert.That(place.States(Belfry).Count(state => state == WGPartState.Through), Is.GreaterThan(0), "What was looked at is whole again.");
            Assert.That(belfry.State, Is.EqualTo(WGChapelState.Stands));
            Assert.That(place.Ent.GetComponent<WGCathedralLayerComponent>(place.Ground).Left(Belfry), Is.EqualTo(2f / 3f).Within(0.01f));

            // One of the Choir sees it as it is sung.
            place.Ent.EnsureComponent<WGChoirMemberComponent>(viewer);
            Assert.That(belfry.Parts.Where(part => part.State == WGPartState.Through).Any(part => place.Ent.System<WGCathedralEyesSystem>().On(part.Pieces[0].Uid!.Value)), Is.False);
            place.Ent.RemoveComponent<WGChoirMemberComponent>(viewer);
            Look(place, viewer, spot + (spot - belfry.Hung!.At.Position));
        });

        // With everybody's back turned they are whole again, but for the one that went.
        await place.Until(1);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.States(Belfry).Count(state => state == WGPartState.Whole), Is.EqualTo(2), "What nobody saw has happened.");
            Assert.That(belfry.Parts.Where(part => part.State == WGPartState.Whole), Is.All.Matches<WGChapelPart>(part => part.Healed));
            Assert.That(place.States(Belfry).Count(state => state == WGPartState.Gone), Is.EqualTo(1));

            foreach (var part in belfry.Parts.Where(part => part.State == WGPartState.Whole))
                place.Hit(part.Pieces[0].Uid!.Value, 80);
            Look(place, viewer, belfry.Hung!.At.Position);
        });
        await place.Until(1);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.States(Belfry).Count(state => state == WGPartState.Gone), Is.EqualTo(2));
            Assert.That(Altar(), Is.EqualTo(WGChapelLight.Theirs));

            // In the dark it has to be somebody who stands by it.
            feasts.Keep("WGFeastLampsOut");
            var last = belfry.Parts.First(part => part.State == WGPartState.Through).Pieces[0].At.Position;
            place.Transform.SetLocalPosition(viewer, last - Vector2.Normalize(belfry.Hung!.At.Position - last));
            Look(place, viewer, last);
        });
        await place.Until(1);
        await server.WaitAssertion(() =>
        {
            feasts.Keep(null);
            Assert.That(belfry.State, Is.EqualTo(WGChapelState.Broken));
            Assert.That(Altar(), Is.EqualTo(WGChapelLight.Out), "There is a light on its altar.");
            Assert.That(belfry.Hung!.Uid, Is.Null, "The bell still hangs.");
            Assert.That(belfry.Fallen, Is.Not.Null);
            Assert.That(place.System.Has(Belfry), Is.False);
            Assert.That(place.Ent.System<WGCathedralAlarmSystem>().Door, Is.Null, "There is an alarm with no bell.");
        });

        // The next stroke isn't one, and people walk on through it.
        await place.Until(69);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.System.Kept(Belfry), Is.False);
            Assert.That(place.Ent.System<WGCathedralStrokeSystem>().Held, Is.False);
            Assert.That(place.Ent.GetComponent<WGCathedralLayerComponent>(place.Ground).Held(place.Now), Is.False);
            var walked = WGTimetableSystem.Walked(place.Table, place.Now);
            Assert.That(WGTimetableSystem.Walked(place.Table, place.Now + TimeSpan.FromSeconds(1)) - walked, Is.EqualTo(1).Within(0.01));

            place.System.Work(place.Ground, place.Chapels, WGCathedralChapelSystem.Mending - 1f);
            Assert.That(belfry.State, Is.EqualTo(WGChapelState.Broken));
            place.System.Work(place.Ground, place.Chapels, 2f);
            Assert.That(belfry.State, Is.EqualTo(WGChapelState.Stands));
            Assert.That(place.States(Belfry), Has.All.EqualTo(WGPartState.Whole));
            Assert.That(Altar(), Is.EqualTo(WGChapelLight.Theirs), "Its altar is still dark.");
            Assert.That(belfry.Hung!.Uid, Is.Not.Null);
            Assert.That(place.System.Has(Belfry), Is.False, "It works with nobody there.");
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>One who is held by the arm lets go. The law stops with the next stroke, and is back with the next to come.</summary>
    [Test]
    public async Task AKeeperStopped()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var place = await Build(pair, 5);
        var cells = place.Of(Cells);
        var ringer = place.Of(Belfry).Posts[0].Keeper!.Value;
        var viewer = await PlanetFixture.AttachViewer(pair, place.Ent.GetComponent<TransformComponent>(ringer).ParentUid,
            place.Ent.GetComponent<TransformComponent>(ringer).LocalPosition + new Vector2(0.8f, 0f));
        await place.Until(20);
        await server.WaitAssertion(() =>
        {
            Assert.That(cells.Posts[0].Round, Has.Count.EqualTo(13), "The turnkey doesn't try every door.");
            Assert.That(place.System.Has(Belfry), Is.True);
            Assert.That(place.Ent.System<PullingSystem>().TryStartPull(viewer, ringer), Is.True);
        });
        await PlanetFixture.RunWorldSeconds(pair, 6.5f);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.Ent.GetComponent<WGCathedralKeeperComponent>(ringer).State, Is.EqualTo(WGKeeping.Sits), "They don't let go.");
            Assert.That(place.Ent.GetComponent<WGPilgrimComponent>(ringer).Kneeling, Is.True);
            Assert.That(place.System.Has(Belfry), Is.False);
            Assert.That(place.System.Kept(Belfry), Is.True, "It stops before the stroke.");
            Assert.That(place.Of(Belfry).State, Is.EqualTo(WGChapelState.Stands));
            Assert.That(place.Ent.GetComponent<WGCathedralGarrisonComponent>(place.Ground).Noise, Is.Empty, "That was heard.");
            place.Ent.System<PullingSystem>().TryStopPull(ringer, place.Ent.GetComponent<PullableComponent>(ringer));
        });

        await place.Until(69);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.System.Kept(Belfry), Is.False);
            Assert.That(place.Ent.System<WGCathedralStrokeSystem>().Held, Is.False, "They stop for a bell nobody rings.");
            // As if it had been empty since the round began: the next one is due.
            place.Of(Belfry).Posts[0].Left = TimeSpan.Zero;
        });

        // The next one is there when the hand comes round, and goes on foot for as long as anybody could see.
        var back = false;
        for (var breath = 0; breath < 2 && !back; breath++)
        {
            await place.Until(67.8);
            await server.WaitPost(() => back = place.System.Kept(Belfry));
            await PlanetFixture.RunWorldSeconds(pair, 5f);
        }

        await server.WaitAssertion(() =>
        {
            Assert.That(back, Is.True, "Nobody comes to ring it.");
            Assert.That(place.Of(Belfry).Posts[0].Keeper, Is.Not.EqualTo(ringer));
            Assert.That(place.Chapels.Replacements, Is.EqualTo(WGCathedralKeeperSystem.MostCome - 1));
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>A hand on the altar does nothing without the Sultan's hymn. With it the chapel turns, and nobody has heard a thing.</summary>
    [Test]
    public async Task TurningIsQuiet()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var place = await Build(pair, 7);
        var belfry = place.Of(Belfry);
        EntityUid altar = default;
        await server.WaitAssertion(() =>
        {
            altar = WGCathedralChapelSystem.Places(place.Ground.Comp, Belfry, WGCathedralPostKind.Altar).First().Entity!.Value;
        });
        var at = place.Ent.GetComponent<TransformComponent>(altar).LocalPosition;
        var middle = belfry.Centre.Position;
        var inward = Vector2.Normalize(middle - at);
        inward = MathF.Abs(inward.X) > MathF.Abs(inward.Y) ? new Vector2(MathF.Sign(inward.X), 0f) : new Vector2(0f, MathF.Sign(inward.Y));
        var viewer = await PlanetFixture.AttachViewer(pair, place.Ground, at + inward);
        var turnkey = place.Of(Cells).Posts[0].Keeper!.Value;
        EntityUid gift = default;
        await server.WaitAssertion(() =>
        {
            place.Ent.System<SharedInteractionSystem>().InteractHand(viewer, altar);

            // What stops a keeper is given back once they get up.
            gift = place.Ent.SpawnAttachedTo("FoodBreadPlain", place.Ent.GetComponent<TransformComponent>(turnkey).Coordinates);
            var offer = new MobOfferEvent(turnkey, viewer, gift);
            place.Ent.EventBus.RaiseEvent(EventSource.Local, ref offer);
            Assert.That(offer.Handled, Is.True);
            Assert.That(place.Ent.GetComponent<TransformComponent>(gift).ParentUid, Is.EqualTo(turnkey));
        });
        await PlanetFixture.RunWorldSeconds(pair, 16f);
        await server.WaitAssertion(() =>
        {
            Assert.That(belfry.Hands, Is.Zero, "The stone answers to anybody.");
            place.Ent.SpawnAttachedTo("WGAltarSultan", new EntityCoordinates(place.Ground, middle));
        });
        await pair.RunTicksSync(2);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.Ent.System<WGCathedralProcessionSystem>().Covers(altar), Is.True);
            place.Ent.System<SharedInteractionSystem>().InteractHand(viewer, altar);
        });
        await PlanetFixture.RunWorldSeconds(pair, 32f);
        await server.WaitAssertion(() =>
        {
            Assert.That(belfry.Hands, Is.EqualTo(2));
            Assert.That(belfry.State, Is.EqualTo(WGChapelState.Stands));
        });
        await PlanetFixture.RunWorldSeconds(pair, 16f);
        await server.WaitAssertion(() =>
        {
            Assert.That(belfry.State, Is.EqualTo(WGChapelState.Turned));
            Assert.That(place.System.Turned(Belfry), Is.True);
            Assert.That(place.System.Has(Belfry), Is.False);
            Assert.That(place.Ent.GetComponent<WGCathedralGarrisonComponent>(place.Ground).Noise, Is.Empty);
            Assert.That(belfry.Lamps, Has.Count.EqualTo(2), "No lamp by the road says so.");
            Assert.That(place.Ent.EntityExists(gift) && place.Ent.GetComponent<TransformComponent>(gift).ParentUid != turnkey, Is.True, "They keep what they were given.");

            // Its bell has them all on their knees for a minute, and that much late for the rest of the round.
            var before = WGTimetableSystem.Walked(place.Table, place.Now);
            var rung = new WGBellRungEvent(belfry.Hung!.Uid!.Value, viewer);
            place.Ent.EventBus.RaiseEvent(EventSource.Local, ref rung);
            Assert.That(rung.Handled, Is.True);
            Assert.That(WGTimetableSystem.Walked(place.Table, place.Now + TimeSpan.FromSeconds(30)), Is.EqualTo(before).Within(0.01), "They walk on.");
            Assert.That(place.Ent.System<WGCathedralAlarmSystem>().Rung, Is.False);
        });
        await PlanetFixture.RunWorldSeconds(pair, 1f);
        await pair.Client.WaitAssertion(() => Assert.That(pair.Client.EntMan.GetComponent<WGChapelLightComponent>(pair.ToClientUid(altar)).Shown, Is.EqualTo(Color.FromHex("#ffd27a")),
            "Its altar burns as it did."));
        await PlanetFixture.RunWorldSeconds(pair, 61f);
        await server.WaitAssertion(() =>
        {
            Assert.That(place.Table.Stopped, Is.Null, "They never get up.");
            Assert.That(place.Table.Late, Is.GreaterThan(50).And.LessThan(65));
        });
        await pair.CleanReturnAsync();
    }

    private static void Look(Place place, EntityUid viewer, Vector2 at)
    {
        var way = at - place.Ent.GetComponent<TransformComponent>(viewer).LocalPosition;
        place.Transform.SetLocalRotation(viewer, way.ToWorldAngle());
    }
}
