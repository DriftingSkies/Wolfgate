using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.World;
using Content.Server.Popups;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared.GameTicking;
using Content.Shared.Ghost;
using Content.Shared.Paper;
using Content.Shared.Popups;
using Robust.Server.Audio;
using Robust.Server.GameObjects;
using Robust.Shared.Audio;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Strange;

/// <summary>On each hull of the Convoy.</summary>
[RegisterComponent, Access(typeof(WGConvoySystem), Other = AccessPermissions.ReadExecute)]
public sealed partial class WGConvoyShipComponent : Component
{
    /// <summary>Its place in the line, from 0 at the head.</summary>
    [ViewVariables]
    public int Number;

    /// <summary>Which way it faces as it was built, in quarter turns from the south.</summary>
    [ViewVariables]
    public int Faces;
}

/// <summary>
/// The Convoy: five dead hulls in a line, on their way round the world. They go on a little way together whenever nobody on
/// the ground is near enough to see it, and whoever is aboard goes with them.
/// </summary>
public sealed partial class WGConvoySystem : EntitySystem
{
    /// <summary>Tiles from a hull within which somebody on the ground would see it go.</summary>
    private const float Seen = 16f;

    /// <summary>How often they go on, and how long there is between the making of one and the next.</summary>
    private static readonly TimeSpan Every = TimeSpan.FromSeconds(20), MakesEvery = TimeSpan.FromSeconds(3);

    /// <summary>The hulls, from the head of the line. None is longer or wider than the ground that the plan has for it.</summary>
    public static readonly ProtoId<VesselPrototype>[] Hulls = { "Pebble", "Bucket", "Gadfly", "Hunter", "Bucket" };

    private static readonly EntProtoId Page = "Paper";
    private static readonly SoundSpecifier Goes = new SoundPathSpecifier("/Audio/_WG/Cathedral/Shard/creak_2.ogg", AudioParams.Default.WithVolume(-3f));

    [Dependency] private AudioSystem _audio = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private MapSystem _maps = default!;
    [Dependency] private MetaDataSystem _meta = default!;
    [Dependency] private PaperSystem _paper = default!;
    [Dependency] private PopupSystem _popup = default!;
    [Dependency] private TransformSystem _transform = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;
    [Dependency] private WGMirrorDockSystem _wrecks = default!;

    private readonly List<Entity<MapGridComponent>> _line = new();
    private List<Entity<MapGridComponent>> _met = new();

    /// <summary>The ground they are on, where they stop on it, and the stop that the head of the line is at.</summary>
    private EntityUid? _ground;
    private List<WGConvoyStop> _way = new();
    private Vector2 _origin;
    private int _at, _made;
    private TimeSpan _next;

    /// <summary>The hulls there are, from the head of the line.</summary>
    public IReadOnlyList<Entity<MapGridComponent>> Line => _line;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGCathedralBuiltEvent>(OnBuilt);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(_ => Forget());
    }

    private void Forget()
    {
        (_ground, _way, _at, _made) = (null, new List<WGConvoyStop>(), 0, 0);
        _line.Clear();
    }

    private void OnBuilt(ref WGCathedralBuiltEvent args)
    {
        if (args.Ground.Comp.Plan is { Convoy.Count: > 0 } plan)
            SetOut(args.Ground, args.Ground.Comp.Origin, plan.Convoy);
    }

    /// <summary>Has them go round and round by these stops, from a point of the ground.</summary>
    public void SetOut(EntityUid ground, Vector2 origin, List<WGConvoyStop> way)
    {
        Forget();
        (_ground, _origin, _way) = (ground, origin, way);
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;
        if (now < _next || _ground is not { } ground || _way.Count == 0)
            return;

        if (TerminatingOrDeleted(ground))
        {
            Forget();
            return;
        }

        if (_made < Hulls.Length)
        {
            _next = now + MakesEvery;
            Make(ground, _made++);
            return;
        }

        _next = now + Every;
        GoOn();
    }

    private void Make(EntityUid ground, int number)
    {
        var stop = WGCathedralPlanner.Line(_way, _at, Hulls.Length)[number];
        var faces = 0;
        if (_wrecks.Wreck(Hulls[number], At(ground, stop), (ship, helms) =>
            {
                faces = Faces(ship.Comp.LocalAABB, helms);
                return (Turn(faces, stop), null);
            }) is not { } wreck)
        {
            return;
        }

        var comp = EnsureComp<WGConvoyShipComponent>(wreck.Ship);
        (comp.Number, comp.Faces) = (number, faces);
        _meta.SetEntityName(wreck.Ship, Loc.GetString("wg-cathedral-convoy-name"));
        _line.Add(wreck.Ship);

        var page = SpawnAttachedTo(Page, wreck.Helms.Count > 0 ? wreck.Helms[0] : new EntityCoordinates(wreck.Ship, wreck.Ship.Comp.LocalAABB.Center));
        _meta.SetEntityName(page, Loc.GetString("wg-cathedral-mirror-log"));
        _paper.SetContent((page, Comp<PaperComponent>(page)), Loc.GetString($"wg-cathedral-convoy-page-{number + 1}"));
    }

    /// <summary>Which way a hull faces: along her length, toward whichever end her helm is at.</summary>
    private static int Faces(Box2 hull, List<EntityCoordinates> helms)
    {
        var helm = helms.Count > 0 ? helms[0].Position - hull.Center : Vector2.UnitY;
        return hull.Height >= hull.Width ? helm.Y >= 0f ? 2 : 0 : helm.X >= 0f ? 1 : 3;
    }

    private static Angle Turn(int faces, WGConvoyStop stop) => Angle.FromDegrees(90 * (stop.Quarter - faces));

    private EntityCoordinates At(EntityUid ground, WGConvoyStop stop) => new(ground, _origin + stop.At + new Vector2(0.5f, 0.5f));

    /// <summary>Takes them all one stop further, if nobody would see it and nothing is in the way. Whether it did.</summary>
    public bool GoOn()
    {
        _line.RemoveAll(ship => TerminatingOrDeleted(ship));
        if (_ground is not { } ground || _line.Count == 0)
            return false;

        var map = Transform(ground).MapID;
        var eyes = _world.Visitors().Where(visitor => !HasComp<GhostComponent>(visitor.Mob)).Select(visitor => Transform(visitor.Mob)).Where(xform => xform.MapID == map && !HasComp<WGConvoyShipComponent>(xform.GridUid))
            .Select(xform => _transform.GetWorldPosition(xform)).ToList();
        var line = WGCathedralPlanner.Line(_way, _at + 1, Hulls.Length);
        foreach (var ship in _line)
        {
            var next = line[Comp<WGConvoyShipComponent>(ship).Number];
            var there = Box2.CenteredAround(_transform.ToMapCoordinates(At(ground, next)).Position, WGCathedralPlanner.Room(next).Size);
            var here = _transform.GetWorldMatrix(ship).TransformBox(ship.Comp.LocalAABB);
            if (eyes.Any(eye => here.Enlarged(Seen).Contains(eye) || there.Enlarged(Seen).Contains(eye)))
                return false;

            // Somebody has set down on their way: they wait.
            _met.Clear();
            _maps.FindGridsIntersecting(map, there, ref _met, approx: true, includeMap: false);
            if (_met.Any(grid => grid.Owner != ground && !HasComp<WGConvoyShipComponent>(grid)))
                return false;
        }

        _at = (_at + 1) % _way.Count;
        foreach (var ship in _line)
        {
            var comp = Comp<WGConvoyShipComponent>(ship);
            _wrecks.Put(ship, At(ground, line[comp.Number]), Turn(comp.Faces, line[comp.Number]));
        }

        foreach (var (_, mob) in _world.Visitors())
        {
            if (!HasComp<WGConvoyShipComponent>(Transform(mob).GridUid))
                continue;

            _popup.PopupEntity(Loc.GetString("wg-cathedral-convoy-goes"), mob, mob, PopupType.Small);
            _audio.PlayEntity(Goes, mob, mob);
        }

        return true;
    }
}
