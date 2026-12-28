using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Chapels;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.People;
using Content.Server._WG.Cathedral.Rooms;
using Content.Server._WG.Cathedral.World;
using Content.Server._WG.Lattice;
using Content.Server.Carrying;
using Content.Server.Nutrition.EntitySystems;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Lattice;
using Content.Shared.Doors.Components;
using Content.Shared.Doors.Systems;
using Content.Shared.Ghost;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Movement.Components;
using Content.Shared.Movement.Pulling.Components;
using Content.Shared.Movement.Pulling.Systems;
using Content.Shared.Nutrition;
using Content.Shared.Popups;
using Robust.Shared.Containers;
using Robust.Shared.Map;
using Robust.Shared.Physics.Components;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Strange;

/// <summary>The one room behind the village doors. Walking out leads to that door's village, running to the one you came from. The Cells keep it.</summary>
public sealed partial class WGOneRoomSystem : EntitySystem
{
    /// <summary>Doors to it in each village.</summary>
    public const int Each = 5;

    /// <summary>Tiles from the middle of a doorway to where it takes hold, where it lets go again, and to either side.</summary>
    private const float From = 0.15f, To = 1.1f, Aside = 0.6f;

    /// <summary>Half the room, inside its walls and with its doorways.</summary>
    private static readonly Vector2 Half = new(10.5f, 4.5f);

    private static readonly TimeSpan Every = TimeSpan.FromSeconds(0.1), Swings = TimeSpan.FromSeconds(3);

    private const string Door = "WGCathedralHullDoor", Village = "WGCathedralVillage";

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private MobStateSystem _mobs = default!;
    [Dependency] private PullingSystem _pulling = default!;
    [Dependency] private SharedContainerSystem _containers = default!;
    [Dependency] private SharedDoorSystem _doors = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private WGCathedralChapelSystem _chapels = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;
    [Dependency] private WGDriftMindSystem _drift = default!;
    [Dependency] private WGNoEdgeSystem _edge = default!;

    private readonly List<(EntityUid Mob, WGInOneRoomComponent In)> _inside = new();

    /// <summary>Somebody who counts was in there the last time anyone looked.</summary>
    private bool _occupied;
    private TimeSpan _next;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGCathedralBuiltEvent>(OnBuilt, before: new[] { typeof(WGCathedralPageSystem) });
        // Whoever feeds it to somebody isn't who eats it.
        SubscribeLocalEvent<WGWarmBreadComponent, ConsumeDoAfterEvent>((Entity<WGWarmBreadComponent> bread, ref ConsumeDoAfterEvent args) => bread.Comp.Eats = args.Target,
            before: new[] { typeof(FoodSystem) });
        SubscribeLocalEvent<WGWarmBreadComponent, AfterFullyEatenEvent>(OnEaten);
    }

    /// <summary>Finds the doors on both sides and says which belong together: a village's in the order its map has them.</summary>
    private void OnBuilt(ref WGCathedralBuiltEvent args)
    {
        var land = args.Ground.Comp;
        if (land.Below is not { } level || land.Plan is not { } plan)
            return;

        var at = plan.CryptSites.FindIndex(site => site.Kind == WGCathedralSiteKind.OneRoom);
        if (at < 0)
            return;

        var room = EnsureComp<WGOneRoomComponent>(args.Ground);
        room.Level = level;
        room.Middle = land.Origin + plan.CryptSites[at].Heart + new Vector2(0.5f, 0.5f);
        var inside = new List<(EntityUid Uid, Vector2 At, int Village)>();
        var all = EntityQueryEnumerator<WGRoomDoorComponent, TransformComponent>();
        while (all.MoveNext(out var uid, out var door, out var xform))
        {
            if (xform.MapUid == level)
                inside.Add((uid, _transform.GetWorldPosition(xform), door.Village));
        }

        var outside = new List<(EntityUid Uid, Vector2 At)>();
        var houses = EntityQueryEnumerator<DoorComponent, TransformComponent, MetaDataComponent>();
        while (houses.MoveNext(out var uid, out _, out var xform, out var meta))
        {
            if (xform.MapUid == args.Ground && meta.EntityPrototype?.ID == Door)
                outside.Add((uid, _transform.GetWorldPosition(xform)));
        }

        foreach (var village in plan.Sites.Where(one => one.Kind == WGCathedralSiteKind.Village && one.Map != null))
        {
            var number = int.Parse(village.Map!.ID[Village.Length..]);
            var box = new Box2(village.Bounds.BottomLeft + land.Origin, village.Bounds.TopRight + land.Origin);
            var theirs = outside.Where(one => box.Contains(one.At)).OrderByDescending(one => one.At.Y).ThenBy(one => one.At.X).Take(Each);
            var ours = inside.Where(one => one.Village == number).OrderByDescending(one => one.At.Y).ThenBy(one => one.At.X);
            foreach (var (there, here) in theirs.Zip(ours))
            {
                room.Ways.Add(new WGRoomWay
                {
                    Outside = there.Uid,
                    Inside = here.Uid,
                    OutsideAt = there.At,
                    InsideAt = here.At,
                    HouseWard = Inward(there.Uid),
                    RoomWard = Inward(here.Uid),
                });
            }
        }

        Furnish((args.Ground, room));
        Log.Info($"The One Room is behind {room.Ways.Count} doors.");
    }

    /// <summary>The way from a door into what it is the door of. It is drawn for one that is in a wall to the south.</summary>
    private Vector2 Inward(EntityUid door) => Transform(door).LocalRotation.RotateVec(Vector2.UnitY);

    /// <summary>Whether a place on the ground is in a house that nobody gets into by its door while the Cells stand.</summary>
    public bool IsBehind(EntityUid ground, Vector2 at)
    {
        if (!TryComp<WGOneRoomComponent>(ground, out var room))
            return false;

        foreach (var way in room.Ways)
        {
            var off = at - way.OutsideAt;
            if (Vector2.Dot(off, way.HouseWard) > 0.4f && off.Length() < 6f)
                return true;
        }

        return false;
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;
        if (now < _next)
            return;

        _next = WGCathedralTurns.Next(now, Every);
        if (!_world.TryGetGround(out var ground) || !TryComp<WGOneRoomComponent>(ground, out var room) || room.Ways.Count == 0)
            return;

        var kept = _chapels.Kept(WGCathedralChapelKind.Cells);
        _occupied = _inside.Any(one => !TerminatingOrDeleted(one.Mob) && Counts(one.Mob));
        _inside.Clear();
        foreach (var (_, mob) in _world.Visitors().ToArray())
        {
            var xform = Transform(mob);
            // Whoever is carried goes where they are carried.
            if (HasComp<GhostComponent>(mob) || HasComp<BeingCarriedComponent>(mob) || _containers.IsEntityInContainer(mob))
                continue;

            var at = _transform.GetWorldPosition(xform);
            if (xform.MapUid == ground.Value.Owner)
            {
                RemComp<WGInOneRoomComponent>(mob);
                if (kept && Through(room, at, false) is { } way)
                    GoIn((ground.Value, room), mob, way, now);
                continue;
            }

            if (!IsIn(room, xform.MapUid, at))
            {
                RemComp<WGInOneRoomComponent>(mob);
                continue;
            }

            var inside = EnsureComp<WGInOneRoomComponent>(mob);
            if (Through(room, at, true) is { } leaves)
                GoOut(ground.Value, room, (mob, inside), leaves, kept);
            else
                _inside.Add((mob, inside));
        }

        foreach (var way in room.Ways)
        {
            if (way.Shuts is not { } shuts || now < shuts)
                continue;

            way.Shuts = null;
            if (TryComp<DoorComponent>(way.Inside, out var door) && door.State == DoorState.Open)
                _doors.TryClose(way.Inside, door);
        }

        Host((ground.Value, room), now);
    }

    /// <summary>Whether a place is in the room or one of its doorways.</summary>
    private bool IsIn(WGOneRoomComponent room, EntityUid? map, Vector2 at)
    {
        var off = Vector2.Abs(at - room.Middle);
        return map == room.Level && Math.Max(off.X, off.Y) <= Half.X && Math.Min(off.X, off.Y) <= Half.Y;
    }

    /// <summary>The way whose doorway somebody has gone through: a step into the house, or past the middle of the door in the room.</summary>
    private static int? Through(WGOneRoomComponent room, Vector2 at, bool inside)
    {
        for (var i = 0; i < room.Ways.Count; i++)
        {
            var way = room.Ways[i];
            var (off, ward) = inside ? (at - way.InsideAt, way.RoomWard) : (at - way.OutsideAt, way.HouseWard);
            var deep = Vector2.Dot(off, ward);
            if (MathF.Abs(off.X * ward.Y - off.Y * ward.X) <= Aside && (inside ? deep is < 0f and > -To : deep is > From and < To))
                return i;
        }

        return null;
    }

    private void GoIn(Entity<WGOneRoomComponent> room, EntityUid mob, int index, TimeSpan now)
    {
        var way = room.Comp.Ways[index];
        Welcome(room, mob, now);
        // All of them came by this door, whoever was on their feet.
        foreach (var one in Take(mob, new EntityCoordinates(room.Comp.Level, way.InsideAt + way.RoomWard)))
        {
            EnsureComp<WGInOneRoomComponent>(one).Way = index;
        }

        // It is still swinging.
        Open(way.Inside);
        way.Shuts = now + Swings;
        _popup.PopupEntity(Loc.GetString(room.Comp.Broken == null ? "wg-cathedral-room-in" : "wg-cathedral-room-in-broken"), mob, mob);
    }

    private void GoOut(EntityUid ground, WGOneRoomComponent room, Entity<WGInOneRoomComponent> ent, int index, bool kept)
    {
        // Whoever runs begins again, and with the Cells broken every door is only the one they came by.
        var again = !kept || Runs(ent);
        var way = room.Ways[again ? Math.Min(ent.Comp.Way, room.Ways.Count - 1) : index];
        if (again && kept && index != ent.Comp.Way)
            _popup.PopupEntity(Loc.GetString("wg-cathedral-room-again"), ent, ent);

        RemComp<WGInOneRoomComponent>(ent);
        Open(way.Outside);
        Take(ent, new EntityCoordinates(ground, way.OutsideAt - way.HouseWard));
    }

    private bool Runs(EntityUid mob)
    {
        return TryComp<InputMoverComponent>(mob, out var mover) && mover.Sprinting && TryComp<PhysicsComponent>(mob, out var physics)
               && physics.LinearVelocity.LengthSquared() > 0.25f;
    }

    /// <summary>Puts somebody down on the other side of a door, with what they ride, carry and pull. Returns everybody who went.</summary>
    private List<EntityUid> Take(EntityUid mob, EntityCoordinates to)
    {
        var went = new List<EntityUid>();
        var pulled = CompOrNull<PullerComponent>(mob)?.Pulling;
        if (pulled is { } led && TryComp<PullableComponent>(led, out var pullable))
            _pulling.TryStopPull(led, pullable);

        Put(mob);
        if (pulled is not { } other)
            return went;

        Put(other);
        _pulling.TryStartPull(mob, other);
        return went;

        void Put(EntityUid one)
        {
            var whole = Transform(one).MapUid is { } map && _edge.TryGetOutermost(one, map, out var outermost) ? outermost : one;
            _transform.SetCoordinates(whole, to);
            if (HasComp<MobStateComponent>(whole))
                went.Add(whole);

            var riders = Transform(whole).ChildEnumerator;
            while (riders.MoveNext(out var rider))
            {
                if (HasComp<MobStateComponent>(rider))
                    went.Add(rider);
            }
        }
    }

    private void Open(EntityUid door)
    {
        if (TryComp<DoorComponent>(door, out var comp) && comp.State is DoorState.Closed or DoorState.Closing)
            _doors.StartOpening(door, comp);
    }

    /// <summary>Whether somebody in there counts: on their feet, and not one of the Choir.</summary>
    private bool Counts(EntityUid mob) => _mobs.IsAlive(mob) && !_world.Belongs(mob);
}
