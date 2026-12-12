using System.Numerics;
using Content.Server._WG.NpcCrew;
using Content.Shared._WG.Lattice;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Lattice;

/// <summary>
/// How an anchor station holds against being rammed. A ship that hits its hull or its wall faster than the profile's
/// <c>rejectSpeed</c> is torn out of place and set down <c>rejectDistance</c> farther out from the station. A core knocked loose
/// sets itself back down on fresh deck at a heavy cost to itself instead of being lost, so a breach needs the core worn
/// down. Left alone for <c>mendAfter</c>, the core and everything on the station mend.
/// </summary>
public sealed partial class WGLatticeSystem
{
    [Dependency] private DamageableSystem _damageable = default!;

    private static readonly ProtoId<DamageTypePrototype> LooseDamage = "Structural";

    /// <summary>Least time between two rejections of one ship, so one crash is answered once.</summary>
    private static readonly TimeSpan RejectGap = TimeSpan.FromSeconds(2);

    private readonly List<(EntityUid Ship, EntityUid Station, float Speed)> _rejects = new();
    private readonly Dictionary<EntityUid, TimeSpan> _rejected = new();
    private readonly List<(EntityUid Grid, float Into)> _pushed = new();
    private readonly HashSet<EntityUid> _loosed = new();
    private readonly HashSet<EntityUid> _damagedParts = new();
    private readonly HashSet<EntityUid> _moving = new();
    private TimeSpan _nextMend;

    private void InitializeRejection()
    {
        SubscribeLocalEvent<WGShipCollisionEvent>(OnShipCollision);
    }

    /// <summary>A ship crashing into an anchor station fast is queued to be thrown back.</summary>
    private void OnShipCollision(ref WGShipCollisionEvent args)
    {
        if (HasComp<WGLatticeAnchorStationComponent>(args.Grid) && !HasComp<WGLatticeAnchorStationComponent>(args.Other))
            _rejects.Add((args.Other, args.Grid, args.ClosingSpeed));
        else if (HasComp<WGLatticeAnchorStationComponent>(args.Other) && !HasComp<WGLatticeAnchorStationComponent>(args.Grid))
            _rejects.Add((args.Grid, args.Other, args.ClosingSpeed));
    }

    /// <summary>Throws back every ship queued since the last tick that came in fast enough. Run outside physics.</summary>
    private void UpdateRejection()
    {
        if (_rejects.Count == 0)
            return;

        var now = _timing.CurTime;
        foreach (var (ship, station, speed) in _rejects)
        {
            if (TerminatingOrDeleted(ship) || TerminatingOrDeleted(station)
                || _rejected.TryGetValue(ship, out var until) && now < until
                || !TryGetProfile(station, out var profile) || speed < profile.Armoury.RejectSpeed)
                continue;

            _rejected[ship] = now + RejectGap;
            Reject(ship, station, profile.Armoury);
        }

        _rejects.Clear();
    }

    /// <summary>Tears a ship, and whatever is docked to it, out of place and sets it down back along its path.</summary>
    private void Reject(EntityUid ship, EntityUid station, WGLatticeArmoury armoury)
    {
        if (!TryComp<PhysicsComponent>(ship, out var body) || body.BodyType != BodyType.Dynamic)
            return;

        var from = _transform.GetMapCoordinates(ship);
        var away = from.Position - _transform.GetWorldPosition(station);
        // Straight out from the station: by now the wall or the crash has already turned its velocity round.
        var back = away.LengthSquared() > 0.01f ? Vector2.Normalize(away) : Vector2.UnitX;
        var shift = back * armoury.RejectDistance;

        _moving.Clear();
        _moving.Add(ship);
        _shuttle.GetAllDockedShuttles(ship, _moving);
        foreach (var moved in _moving)
        {
            if (TerminatingOrDeleted(moved))
                continue;

            _transform.SetWorldPosition(moved, _transform.GetWorldPosition(moved) + shift);
            if (TryComp<PhysicsComponent>(moved, out var movedBody))
            {
                _physics.SetLinearVelocity(moved, back * 2f, body: movedBody);
                _physics.SetAngularVelocity(moved, 0f, body: movedBody);
            }
        }

        var to = new MapCoordinates(from.Position + shift, from.MapId);
        RaiseNetworkEvent(new WGLatticeRejectEvent(from.MapId, from.Position, to.Position), Filter.BroadcastMap(from.MapId));
        Tear(from, WGLatticeTear.Rift);
        Tear(to, WGLatticeTear.Rift);
        WarnAboard(ship, "wg-lattice-rejected");
        Strike(station, ship, 1f);
        Log.Info($"{ToPrettyString(station)} threw {ToPrettyString(ship)} back {armoury.RejectDistance} m.");
    }

    /// <summary>Queues the ships an anchor's wall just turned back, if they came at it fast enough.</summary>
    private void RejectPushed(EntityUid station)
    {
        foreach (var (grid, into) in _pushed)
            _rejects.Add((grid, station, into));
    }

    /// <summary>
    /// A primary core knocked loose is queued to set itself back down on its station. A blown-out tile leaves what stood
    /// on it loose on the map, so the station is found by its core, not by where the core now is.
    /// </summary>
    private bool TryHold(Entity<WGLatticeAnchorComponent> ent)
    {
        if (!ent.Comp.Primary || !ent.Comp.Active || StationOf(ent.Owner) is not { } station
            || !TryGetProfile(station, out var profile) || profile.Armoury.CoreLooseDamage <= 0f)
            return false;

        _loosed.Add(ent.Owner);
        return true;
    }

    /// <summary>The anchor station a core belongs to, if it still stands.</summary>
    private EntityUid? StationOf(EntityUid core)
    {
        var stations = EntityQueryEnumerator<WGLatticeAnchorStationComponent>();
        while (stations.MoveNext(out var uid, out var comp))
        {
            if (comp.Core == core && !TerminatingOrDeleted(uid))
                return uid;
        }

        return null;
    }

    /// <summary>Sets each loosed core back down on fresh deck, at a cost; one that can't be is lost.</summary>
    private void ReseatCores()
    {
        if (_loosed.Count == 0)
            return;

        foreach (var core in _loosed)
        {
            if (TerminatingOrDeleted(core) || !TryComp<WGLatticeAnchorComponent>(core, out var anchor) || !anchor.Active)
                continue;

            var xform = Transform(core);
            if (xform.Anchored)
                continue;

            // Only one still within its station's bounds is set back down; one thrown clear is lost.
            var at = _transform.GetWorldPosition(xform);
            if (StationOf(core) is not { } station || !TryComp<MapGridComponent>(station, out var grid)
                || !TryGetProfile(station, out var profile)
                || !_transform.GetWorldMatrix(station).TransformBox(grid.LocalAABB).Enlarged(2f).Contains(at))
            {
                Breach((core, anchor));
                continue;
            }

            var tile = _maps.WorldToTile(station, grid, at);
            if (!_maps.TryGetTileRef(station, grid, tile, out var under) || under.Tile.IsEmpty)
                _maps.SetTile(station, grid, tile, new Tile(_tiles[profile.StationTile].TileId));

            if (!_transform.AnchorEntity(core, xform, station, grid, tile))
            {
                Breach((core, anchor));
                continue;
            }

            var damage = new DamageSpecifier(_proto.Index(LooseDamage), profile.Armoury.CoreLooseDamage);
            _damageable.TryChangeDamage(core, damage, ignoreResistances: true);
            _popup.PopupEntity(Loc.GetString("wg-lattice-core-holds"), core, Content.Shared.Popups.PopupType.LargeCaution);
            PlayAround(_transform.GetMapCoordinates(core), profile.Armoury.CoreHolds, 400f, 10f);
        }

        _loosed.Clear();
    }

    /// <summary>Once a second: every station left alone long enough mends its core and its damaged parts.</summary>
    private void UpdateMending()
    {
        var now = _timing.CurTime;
        if (now < _nextMend)
            return;

        _nextMend = now + TimeSpan.FromSeconds(1);
        var stations = EntityQueryEnumerator<WGLatticeAnchorStationComponent>();
        while (stations.MoveNext(out var station, out var comp))
        {
            if (!TryGetProfile(station, out var profile) || now - comp.LastHit < TimeSpan.FromSeconds(profile.Armoury.MendAfter))
                continue;

            if (Exists(comp.Core) && TryComp<WGLatticeAnchorComponent>(comp.Core, out var anchor) && anchor.Active)
                Mend(comp.Core, profile.Armoury.CoreMend);
        }

        foreach (var part in new List<EntityUid>(_damagedParts))
        {
            if (TerminatingOrDeleted(part) || Transform(part).GridUid is not { } station
                || !TryComp<WGLatticeAnchorStationComponent>(station, out var comp) || !TryGetProfile(station, out var profile))
            {
                _damagedParts.Remove(part);
                continue;
            }

            if (now - comp.LastHit >= TimeSpan.FromSeconds(profile.Armoury.MendAfter) && !Mend(part, profile.Armoury.PartMend))
                _damagedParts.Remove(part);
        }
    }

    /// <summary>Takes up to an amount of damage off something, spread over what it has. False once it is whole.</summary>
    private bool Mend(EntityUid uid, float amount)
    {
        if (amount <= 0f || !TryComp<DamageableComponent>(uid, out var damageable) || damageable.TotalDamage <= 0)
            return false;

        var fraction = MathF.Min(1f, amount / damageable.TotalDamage.Float());
        _damageable.TryChangeDamage(uid, damageable.Damage * -fraction, true, false, damageable);
        return damageable.TotalDamage > 0;
    }

    /// <summary>Notes a hit on a station, for its mending, and a damaged part to mend later.</summary>
    private void NoteHit(EntityUid station, EntityUid? part = null)
    {
        if (TryComp<WGLatticeAnchorStationComponent>(station, out var comp))
            comp.LastHit = _timing.CurTime;

        if (part is { } damaged)
            _damagedParts.Add(damaged);
    }
}
