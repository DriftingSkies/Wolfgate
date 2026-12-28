using System.Numerics;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared.Ghost;
using Content.Shared.Maps;
using Content.Shared.Movement.Pulling.Components;
using Content.Shared.Physics;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Laws;

/// <summary>
/// The Shard has no edge. Whoever walks out past its last trees comes in at the far side, still walking the way they were,
/// with whatever carries them and whatever they pull. Hulls are left to the world's bounds.
/// </summary>
public sealed partial class WGNoEdgeSystem : EntitySystem
{
    /// <summary>Tiles short of the world's radius where someone goes over, and where they come in.</summary>
    public const float Over = 8f, In = 11f;

    /// <summary>The most things in one line behind somebody.</summary>
    private const int Line = 8;

    private static readonly TimeSpan Every = TimeSpan.FromSeconds(0.25);

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private ISharedPlayerManager _players = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private TurfSystem _turf = default!;

    private TimeSpan _next;

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        if (_timing.CurTime < _next)
            return;

        _next = _timing.CurTime + Every;
        foreach (var session in _players.Sessions)
        {
            if (session.AttachedEntity is { } walker && !HasComp<GhostComponent>(walker))
                TryCross(walker);
        }
    }

    /// <summary>Takes someone over to the far side if they have walked out far enough; false if they haven't.</summary>
    public bool TryCross(EntityUid walker)
    {
        if (Transform(walker).MapUid is not { } map || !TryComp<WGCathedralLayerComponent>(map, out var layer) || !layer.Ground
            || !TryGetOutermost(walker, map, out var first))
            return false;

        var at = _transform.GetWorldPosition(first);
        var distance = (at - layer.Centre).Length();
        if (distance <= layer.Radius - Over)
            return false;

        var by = Clear(map, layer.Centre, (layer.Centre - at) * ((layer.Radius - In) / distance)) - at;
        var moved = new HashSet<EntityUid>();
        for (EntityUid? next = walker; next is { } one && moved.Count < Line; next = CompOrNull<PullerComponent>(one)?.Pulling)
        {
            if (!TryGetOutermost(one, map, out var whole) || !moved.Add(whole))
                break;

            _transform.SetWorldPosition(whole, _transform.GetWorldPosition(whole) + by);
        }

        return true;
    }

    /// <summary>What stands on the ground and carries something: itself, its chair or its vehicle. False in a hull.</summary>
    private bool TryGetOutermost(EntityUid uid, EntityUid map, out EntityUid outermost)
    {
        outermost = uid;
        while (Transform(outermost).ParentUid is { Valid: true } parent && parent != map)
        {
            outermost = parent;
        }

        return outermost != map && !HasComp<MapGridComponent>(outermost) && !Transform(outermost).Anchored;
    }

    /// <summary>The nearest place to a point of the rim where somebody can stand, looking along the rim both ways.</summary>
    private Vector2 Clear(EntityUid map, Vector2 centre, Vector2 at)
    {
        if (!TryComp<MapGridComponent>(map, out var grid))
            return centre + at;

        var tile = 1f / at.Length();
        for (var step = 0; step < 24; step++)
        {
            var turn = new Angle((step % 2 == 0 ? 1 : -1) * ((step + 1) / 2) * tile);
            var spot = centre + turn.RotateVec(at);
            var under = _maps.GetTileRef(map, grid, new EntityCoordinates(map, spot));
            if (!under.Tile.IsEmpty && !_turf.IsTileBlocked(under, CollisionGroup.MobMask))
                return spot;
        }

        return centre + at;
    }
}
