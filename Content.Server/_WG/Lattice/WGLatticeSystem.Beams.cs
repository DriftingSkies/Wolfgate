using System.Numerics;
using Content.Shared._WG.Lattice;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;

namespace Content.Server._WG.Lattice;

/// <summary>
/// The live beams. A standing beam between two primary anchors burns any ship the Lattice is fighting, or any ship carrying a Monolith,
/// that comes within the profile's <c>beamWidth</c> of it, about once a second, and cracks a Ward a little each time.
/// Everyone else crosses the beams freely.
/// </summary>
public sealed partial class WGLatticeSystem
{
    private readonly Dictionary<EntityUid, TimeSpan> _nextBurn = new();
    private readonly HashSet<EntityUid> _burnable = new();

    /// <summary>Burns each foe or Scion ship on a standing beam whose next burn is due.</summary>
    private void UpdateBeams(TimeSpan now)
    {
        _burnable.Clear();
        _burnable.UnionWith(_foes);
        _burnable.UnionWith(_scionShips);

        foreach (var ship in _burnable)
        {
            if (TerminatingOrDeleted(ship) || _nextBurn.TryGetValue(ship, out var next) && now < next
                || !TryComp<MapGridComponent>(ship, out var grid) || Transform(ship).MapUid is not { } map
                || Disarmed(map) || !TryGetMapProfile(map, out var profile) || !LoadHex(map))
                continue;

            var armoury = profile.Armoury;
            var bounds = _transform.GetWorldMatrix(ship).TransformBox(grid.LocalAABB);
            if (NearestBeam(bounds, armoury.BeamWidth) is not { } from)
                continue;

            _nextBurn[ship] = now + TimeSpan.FromSeconds(armoury.BeamEvery);
            var mapId = Transform(ship).MapID;
            // A metre inside the hull's edge nearest the beam, so the burn lands on deck and not in the space beside it.
            var edge = bounds.ClosestPoint(from);
            var inward = bounds.Center - edge;
            var hit = new MapCoordinates(inward.Length() > 1f ? edge + Vector2.Normalize(inward) : bounds.Center, mapId);
            Smite(ship, hit, armoury.BeamShieldDamage, armoury.BeamFracture, "Default", armoury.BeamIntensity,
                armoury.BeamSlope, armoury.BeamMaxTile, null);
            RaiseNetworkEvent(new WGLatticeLanceEvent(mapId, from, new List<Vector2> { hit.Position }, WGLatticeLance.Lash), Filter.BroadcastMap(mapId));
            PlayAround(hit, armoury.Lash, 250f, 4f);
        }

        // Forget ships long gone, so the table stays small.
        if (_nextBurn.Count > 64)
        {
            foreach (var ship in new List<EntityUid>(_nextBurn.Keys))
            {
                if (!_burnable.Contains(ship))
                    _nextBurn.Remove(ship);
            }
        }
    }

    /// <summary>How far from the anchors at its ends a beam starts to burn, in metres: it burns in the open, not at their doors.</summary>
    private const float BeamEndClear = 150f;

    /// <summary>The point on the nearest standing beam within a distance of a box, if any; the hex must be loaded.</summary>
    private Vector2? NearestBeam(Box2 bounds, float width)
    {
        Vector2? best = null;
        var nearest = width;
        var centre = bounds.Center;
        for (var i = 0; i < _hexCorners.Count; i++)
        {
            if (!_hexUp[i])
                continue;

            var a = _hexCorners[i];
            var b = _hexCorners[(i + 1) % _hexCorners.Count];
            var on = ClosestOnSegment(a, b, centre);
            if (Vector2.Distance(on, a) < BeamEndClear || Vector2.Distance(on, b) < BeamEndClear)
                continue;

            var distance = Vector2.Distance(bounds.ClosestPoint(on), on);
            if (distance <= nearest)
            {
                nearest = distance;
                best = on;
            }
        }

        return best;
    }

    private static Vector2 ClosestOnSegment(Vector2 a, Vector2 b, Vector2 point)
    {
        var line = b - a;
        var length = line.LengthSquared();
        if (length <= 0.0001f)
            return a;

        var t = Math.Clamp(Vector2.Dot(point - a, line) / length, 0f, 1f);
        return a + line * t;
    }

    private bool TryGetMapProfile(EntityUid map, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out WGLatticeProfilePrototype? profile)
    {
        profile = null;
        return TryComp<WGLatticeFieldComponent>(map, out var field) && _proto.TryIndex(field.Profile, out profile);
    }
}
