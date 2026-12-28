using Robust.Shared.Random;
using System.Linq;
using Content.Server._WG.Cathedral.Rooms;
using Content.Shared._WG.Cathedral.People;
using Content.Shared._WG.Lattice;
using Content.Shared.Doors;
using Content.Shared.Doors.Components;
using Content.Shared.Humanoid;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Robust.Shared.Map;

namespace Content.Server._WG.Cathedral;

/// <summary>
/// The Toll and the one-way doors. The Great Doors open only from the nave. The Toll's doors open from inside, and
/// from the porch only while the toll is paid: a body left on the bier, which is carried in to the Charnel House, or a
/// living volunteer standing on it.
/// </summary>
public sealed partial class WGCathedralSystem
{
    [Dependency] private WGPenitentSystem _penitents = default!;

    private TimeSpan _nextToll;

    private void InitializeToll()
    {
        SubscribeLocalEvent<WGOneWayDoorComponent, BeforeDoorOpenedEvent>(OnOneWayOpen);
    }

    private void OnOneWayOpen(Entity<WGOneWayDoorComponent> ent, ref BeforeDoorOpenedEvent args)
    {
        if (args.User is not { } user)
            return;

        var door = _transform.GetWorldPosition(ent);
        var toUser = _transform.GetWorldPosition(user) - door;
        var inside = _transform.GetWorldRotation(Transform(ent).GridUid ?? ent).RotateVec(new System.Numerics.Vector2(ent.Comp.Inside.X, ent.Comp.Inside.Y));
        var fromInside = System.Numerics.Vector2.Dot(toUser, inside) > 0f;
        var cathedral = Transform(ent).GridUid is { } grid ? CompOrNull<WGCathedralGridComponent>(grid) : null;
        // Once the Lattice is unstrung, the Cathedral's doors stand open to all.
        var paid = cathedral != null && (cathedral.Vigil >= WGCathedralVigil.Open
                                         || ent.Comp.Toll && (_feasts.On?.TollFree == true || cathedral.TollPaidUntil > _timing.CurTime || _penitents.IsPenitent(user)));

        if (!fromInside && !paid)
        {
            args.Cancel();
            _popup.PopupEntity(Loc.GetString(ent.Comp.Toll ? "wg-cathedral-toll-unpaid" : "wg-cathedral-door-shut"), ent, user);
            return;
        }

        // The other leaf of the double door opens with it.
        foreach (var partner in Partners(ent))
            _door.TryOpen(partner);
    }

    /// <summary>The other leaves of a double door: one-way doors beside it along its wall.</summary>
    private IEnumerable<EntityUid> Partners(Entity<WGOneWayDoorComponent> ent)
    {
        var xform = Transform(ent);
        if (xform.GridUid is not { } grid || !TryComp<Robust.Shared.Map.Components.MapGridComponent>(grid, out var gridComp))
            yield break;

        var tile = _map.TileIndicesFor(grid, gridComp, xform.Coordinates);
        var along = new Vector2i(ent.Comp.Inside.Y, ent.Comp.Inside.X);
        foreach (var offset in new[] { along, -along })
        {
            foreach (var other in _map.GetAnchoredEntities(grid, gridComp, tile + offset))
            {
                if (other != ent.Owner && HasComp<WGOneWayDoorComponent>(other) && HasComp<DoorComponent>(other))
                    yield return other;
            }
        }
    }

    private void UpdateToll(TimeSpan now)
    {
        if (now < _nextToll)
            return;

        _nextToll = now + TimeSpan.FromSeconds(1);
        var biers = EntityQueryEnumerator<WGCathedralTollBierComponent, TransformComponent>();
        while (biers.MoveNext(out var uid, out var bier, out var xform))
        {
            if (xform.GridUid is not { } grid || !TryComp<WGCathedralGridComponent>(grid, out var cathedral))
                continue;

            foreach (var ent in _lookup.GetEntitiesInRange(xform.Coordinates, 0.6f))
            {
                // A person, or one of the Shard's own. Nobody is let in for a mouse.
                if (!TryComp<MobStateComponent>(ent, out var mob) || ent == uid || !HasComp<HumanoidAppearanceComponent>(ent) && !HasComp<WGPilgrimComponent>(ent))
                    continue;

                if (mob.CurrentState == MobState.Dead)
                {
                    // The toll is taken in: the body is laid out in the Charnel House.
                    if (Charnel(grid, uid) is { } charnel)
                        _transform.SetCoordinates(ent, charnel);
                    cathedral.TollPaidUntil = now + bier.PaidFor;
                    _popup.PopupCoordinates(Loc.GetString("wg-cathedral-toll-taken"), xform.Coordinates);
                    continue;
                }

                // A living volunteer holds the doors while they stand there, and pays in Drift.
                cathedral.TollPaidUntil = TimeSpan.FromTicks(Math.Max(cathedral.TollPaidUntil.Ticks, (now + TimeSpan.FromSeconds(3)).Ticks));
                _driftMind.Add(ent, bier.VolunteerDrift, WGDriftFlavour.Unmooring);
            }
        }
    }

    /// <summary>A bier in the Charnel House to lay the toll on: any bier on the grid but the Toll's own.</summary>
    private EntityCoordinates? Charnel(EntityUid grid, EntityUid tollBier)
    {
        var biers = EntityQueryEnumerator<WGCathedralBierComponent, TransformComponent>();
        var found = new List<EntityCoordinates>();
        while (biers.MoveNext(out var uid, out _, out var xform))
        {
            if (uid != tollBier && xform.GridUid == grid)
                found.Add(xform.Coordinates);
        }

        return found.Count == 0 ? null : _random.Pick(found);
    }
}
