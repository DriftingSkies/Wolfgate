using System.Numerics;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Planets;
using Content.Server._WG.Planets.Bounds;
using Content.Server._WG.RoundSetup;
using Content.Server._WG.ShipPa;
using Content.Shared.GameTicking;
using Robust.Server.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.World;

/// <summary>
/// Has a crash start now and then come out of the clouds over the Shard, be it up or under. Her crew were told of another world, and that is where she
/// falls if the Shard isn't ready for her.
/// </summary>
public sealed partial class WGCathedralCastawaySystem : EntitySystem
{
    /// <summary>Places that are looked at for one to fall on, and how many tiles round her count.</summary>
    private const int Tries = 60, Round = 8;

    /// <summary>How far out she falls, as shares of the world's radius.</summary>
    private const float Nearest = 0.5f, Farthest = 0.8f;

    private static readonly TimeSpan LookEvery = TimeSpan.FromSeconds(5), ToldAfter = TimeSpan.FromSeconds(4);

    /// <summary>What a ship may come down on: nobody misses it.</summary>
    private static readonly HashSet<WGCathedralCell> Open = new()
    {
        WGCathedralCell.Tree, WGCathedralCell.Sapling, WGCathedralCell.Reeds, WGCathedralCell.Track, WGCathedralCell.Rut,
    };

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private ShipPaSystem _pa = default!;
    [Dependency] private TransformSystem _transform = default!;
    [Dependency] private WGCathedralWorldSystem _worlds = default!;
    [Dependency] private WGPlanetBoundsSystem _bounds = default!;

    /// <summary>The lobbies whose ships are bound for the Shard, and how far each was moved as she began to fall: every piece of her by as much.</summary>
    private readonly Dictionary<int, Vector2?> _bound = new();

    /// <summary>The ships whose crews have yet to hear where they are, and where they were told that they would be.</summary>
    private readonly List<(TimeSpan At, EntityUid Hull, string Planet)> _tell = new();

    private bool _next;
    private TimeSpan _look;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGCrashPreparedEvent>(OnPrepared);
        SubscribeLocalEvent<WGCrashEntryEvent>(OnEntry);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(_ => Forget());
    }

    /// <summary>Has every crash start that still hangs in orbit fall on the Shard, or the next one if there is none.</summary>
    public void Bind()
    {
        _next = true;
        var waiting = EntityQueryEnumerator<WGCrashScenarioComponent>();
        while (waiting.MoveNext(out _, out var crash))
        {
            if (crash.Descending || crash.Crashed)
                continue;

            _bound.TryAdd(crash.LobbyId, null);
            _next = false;
        }

        _look = TimeSpan.Zero;
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;
        for (var i = _tell.Count - 1; i >= 0; i--)
        {
            var (at, hull, planet) = _tell[i];
            if (now < at)
                continue;

            _tell.RemoveAt(i);
            _pa.Announce(hull, Loc.GetString("wg-cathedral-castaway", ("planet", planet)));
        }

        if (now < _look || _bound.Count == 0 && !_next)
            return;

        // As the round starts the Shard has no gate yet. Its ground takes about a minute from there, and the crew have three.
        _look = now + LookEvery;
        if (_worlds.TryGetWorld(out var world) && !_worlds.EnsureGround(world.Value))
            Forget();
    }

    private void OnPrepared(ref WGCrashPreparedEvent args)
    {
        if (!_next && !(_worlds.Enabled && _random.Prob(_worlds.Rules.CrashStarts)))
            return;

        _next = false;
        _bound[args.Lobby] = null;
        Log.Info($"The crash start of crew {args.Lobby} is bound for the Shard.");
    }

    private void OnEntry(ref WGCrashEntryEvent args)
    {
        if (!_bound.TryGetValue(args.Lobby, out var moved))
            return;

        if (!_worlds.TryGetWorld(out var world) || !_worlds.GroundReady(world.Value)
            || !TryComp<WGPlanetNetworkComponent>(world.Value.Comp.Network, out var network) || TerminatingOrDeleted(network.OrbitMap))
        {
            _bound.Remove(args.Lobby);
            Log.Info($"The crash start of crew {args.Lobby} falls on {args.Planet} after all: the Shard isn't ready.");
            return;
        }

        var xform = Transform(args.Hull);
        if (xform.MapUid == network.OrbitMap)
            return;

        var by = moved ?? Place(network, _bounds.HullReach(args.Hull)) - _bounds.HullCentre(args.Hull);
        _bound[args.Lobby] = by;
        _transform.SetCoordinates(args.Hull, xform, new EntityCoordinates(network.OrbitMap, _transform.GetWorldPosition(xform) + by));
        _bounds.ClampHull(args.Hull);
        _tell.Add((_timing.CurTime + ToldAfter, args.Hull, args.Planet));
        args.Planet = Name(world.Value.Comp.PocketBody ?? world.Value.Owner);
        Log.Info($"{ToPrettyString(args.Hull)} of crew {args.Lobby} falls on the Shard.");
    }

    /// <summary>A place well out from the church with as little as may be in the way of a hull that reaches so far.</summary>
    private Vector2 Place(WGPlanetNetworkComponent network, float reach)
    {
        if (!_bounds.TryGetBounds(network.OrbitMap, out var centre, out var radius))
            radius = 0f;

        var land = CompOrNull<WGCathedralLandComponent>(network.GroundMap);
        var (best, least) = (centre, int.MaxValue);
        for (var i = 0; i < Tries && least > 0; i++)
        {
            var at = centre + _random.NextAngle().ToVec() * radius * _random.NextFloat(Nearest, Farthest);
            var count = land?.Plan is { } plan ? InTheWay(plan, at.Floored() - land.Origin, (int) reach + Round) : 0;
            if (count < least)
                (best, least) = (at, count);
        }

        return best;
    }

    /// <summary>How much of what the plan has lies within so many tiles of one, looked at every other tile.</summary>
    private static int InTheWay(WGCathedralPlan plan, Vector2i at, int reach)
    {
        var count = 0;
        for (var x = -reach; x <= reach; x += 2)
        {
            for (var y = -reach; y <= reach; y += 2)
            {
                if (x * x + y * y <= reach * reach && plan.Cells.TryGetValue(at + new Vector2i(x, y), out var cell) && !Open.Contains(cell))
                    count++;
            }
        }

        return count;
    }

    private void Forget()
    {
        _bound.Clear();
        _tell.Clear();
        _next = false;
    }
}
