using System.Linq;
using Content.Server.Ghost.Roles.Components;
using Content.Server.Shuttles.Components;
using Content.Shared.Access.Components;
using Content.Shared.Doors.Components;
using Content.Shared.Physics;
using Content.Shared._WG.Contracts;
using Content.Shared.Shuttles.Components;
using Robust.Shared.Map.Components;
using Robust.Shared.Random;

namespace Content.Server._WG.Contracts;

/// <summary>
/// First-steps objectives: errands on foot between a station's contract pads, vermin loose aboard a station, a first
/// flight and a first landing.
/// </summary>
public sealed partial class WGContractSystem
{
    /// <summary>Compass points from north, clockwise, for naming where a pad stands.</summary>
    private static readonly string[] Directions =
    [
        "wg-contract-direction-n", "wg-contract-direction-ne", "wg-contract-direction-e", "wg-contract-direction-se",
        "wg-contract-direction-s", "wg-contract-direction-sw", "wg-contract-direction-w", "wg-contract-direction-nw",
    ];

    /// <summary>Rolls an errand, first flight or first landing; null if the objective is none of them.</summary>
    private bool? TryRollErrand(WGContract contract, WGContractPrototype template, EntityUid board)
    {
        switch (Objective(contract))
        {
            case WGContractErrand errand:
                // Done aboard the contractor's own station: Central for the Port Authority, the Halcyon or Helios for a
                // faction. The pad is picked when the job is taken, by the board it is taken at; here only that there
                // is another.
                if (Pads(contract.Home).Count < 2)
                    return false;

                contract.Destination = contract.Home;
                contract.Count = _random.Next(errand.Count.X, Math.Max(errand.Count.X, errand.Count.Y) + 1);
                contract.Reward += errand.PerPackage * contract.Count;
                return true;
            case WGContractPests pests:
                contract.Destination = contract.Home;
                contract.Count = _random.Next(pests.Count.X, Math.Max(pests.Count.X, pests.Count.Y) + 1);
                contract.Reward += pests.PerPest * contract.Count;
                return true;
            case WGContractLaunch:
            case WGContractLanding:
                contract.Destination = board;
                return true;
        }

        return null;
    }

    /// <summary>Hands out an errand's packages for a pad far enough from the board; null if the objective is none of these.</summary>
    private bool? TryStartErrand(WGContract contract, WGContractObjective objective, EntityUid board)
    {
        switch (objective)
        {
            case WGContractErrand errand:
            {
                var from = _transform.GetMapCoordinates(board);
                if (_station.GetOwningStation(board) is not { } station || BoardDrop(board) is not { } coords)
                    return false;

                var pads = Pads(station).Where(p =>
                {
                    var at = _transform.GetMapCoordinates(p);
                    return at.MapId == from.MapId && (at.Position - from.Position).Length() >= errand.MinDistance;
                }).ToList();
                if (pads.Count == 0)
                    return false;

                var pad = _random.Pick(pads);
                contract.Pad = pad;
                contract.Destination = station;
                var place = PadPlace(pad, station);
                for (var i = 0; i < contract.Count; i++)
                {
                    var package = SpawnAtPosition(errand.Package, coords);
                    Track(contract, package);
                    _meta.SetEntityName(package, Loc.GetString("wg-contract-errand-package-name", ("name", Name(package)), ("place", place)));
                }

                return true;
            }
            case WGContractPests pests:
                return LoosePests(contract, pests, board);
            case WGContractLaunch:
            case WGContractLanding:
                return true;
        }

        return null;
    }

    /// <summary>Checks an errand, first flight or first landing; false if the objective is none of them.</summary>
    private bool CheckErrand(WGContract contract, WGContractObjective objective)
    {
        switch (objective)
        {
            case WGContractErrand errand:
            {
                if (contract.Pad is not { } pad || TerminatingOrDeleted(pad))
                {
                    Void(contract, "wg-contract-reason-pad-gone");
                    return true;
                }

                var at = _transform.GetMapCoordinates(pad);
                foreach (var item in contract.Items)
                {
                    // Set down, not carried: a package in a hand or a bag is still on its way.
                    if (TerminatingOrDeleted(item) || !TryComp<WGContractItemComponent>(item, out var comp) || comp.Delivered
                        || _containers.IsEntityOrParentInContainer(item))
                        continue;

                    var spot = _transform.GetMapCoordinates(item);
                    if (spot.MapId != at.MapId || (spot.Position - at.Position).Length() > errand.Range)
                        continue;

                    comp.Delivered = true;
                    contract.Delivered++;
                    QueueDel(item);
                    _dirty = true;
                    if (contract.Delivered < contract.Count && contract.User is { } user)
                        Tell(new WGContractHolder(user, contract.Character), Loc.GetString("wg-contract-package-delivered",
                            ("title", Title(contract)), ("done", contract.Delivered), ("count", contract.Count)));
                }

                if (contract.Delivered >= contract.Count)
                    Complete(contract);
                return true;
            }
            case WGContractPests:
            {
                var left = PestsLeft(contract).Count;
                if (contract.Count - left != contract.Delivered)
                {
                    contract.Delivered = contract.Count - left;
                    _dirty = true;
                }

                if (left == 0)
                    Complete(contract);
                return true;
            }
            case WGContractLaunch launch:
                if (CrewBodies(contract).Any(body => Launched(body, contract.Destination, launch.Distance)))
                    Complete(contract);
                return true;
            case WGContractLanding:
                if (CrewBodies(contract).Any(Landed))
                    Complete(contract);
                return true;
        }

        return false;
    }

    /// <summary>How the board and app show an errand, first flight or first landing; false if the objective is none of them.</summary>
    private bool ViewErrand(WGContract contract, WGContractObjective objective, WGContractView view, bool active)
    {
        switch (objective)
        {
            case WGContractErrand:
            {
                view.Site = WGContractSite.Station;
                var place = contract.Pad is { } pad && !TerminatingOrDeleted(pad) && _station.GetOwningStation(pad) is { } station
                    ? PadPlace(pad, station)
                    : null;
                view.Location = Loc.GetString("wg-contract-location-errand", ("station", StationName(contract.Destination)),
                    ("place", place ?? string.Empty), ("known", place != null));
                view.Objectives.Add(new WGContractObjectiveView(Loc.GetString("wg-contract-objective-errand",
                    ("done", contract.Delivered), ("count", contract.Count), ("place", place ?? string.Empty), ("known", place != null)),
                    contract.Delivered >= contract.Count));
                if (active && contract.Pad is { } target && !TerminatingOrDeleted(target))
                    view.Coordinates = _transform.GetWorldPosition(target);
                return true;
            }
            case WGContractPests:
            {
                view.Site = WGContractSite.Station;
                view.Location = Loc.GetString("wg-contract-location-pests", ("station", StationName(contract.Destination)));
                view.Objectives.Add(new WGContractObjectiveView(Loc.GetString("wg-contract-objective-pests",
                    ("done", contract.Delivered), ("count", contract.Count), ("active", active)), active && contract.Delivered >= contract.Count));
                if (active && PestsLeft(contract).FirstOrDefault() is { Valid: true } pest)
                    view.Coordinates = _transform.GetWorldPosition(pest);
                return true;
            }
            case WGContractLaunch launch:
                view.Site = WGContractSite.Space;
                view.Location = Loc.GetString("wg-contract-location-launch", ("station", StationName(contract.Destination)),
                    ("metres", (int) launch.Distance));
                view.Objectives.Add(new WGContractObjectiveView(Loc.GetString("wg-contract-objective-launch",
                    ("station", StationName(contract.Destination)), ("metres", (int) launch.Distance)), false));
                return true;
            case WGContractLanding:
                view.Site = WGContractSite.Planet;
                view.Location = Loc.GetString("wg-contract-location-landing");
                view.Objectives.Add(new WGContractObjectiveView(Loc.GetString("wg-contract-objective-landing"), false));
                return true;
        }

        return false;
    }

    /// <summary>
    /// Lets a pest contract's vermin loose on clear floor about the station the board stands on, none too near the board.
    /// False if there isn't room for them all.
    /// </summary>
    private bool LoosePests(WGContract contract, WGContractPests pests, EntityUid board)
    {
        if (pests.Mobs.Count == 0 || _station.GetOwningStation(board) is not { } station || _station.GetLargestGrid(station) is not { } gridUid
            || !TryComp<MapGridComponent>(gridUid, out var grid))
            return false;

        // Only floor the crew can walk to from the board, through open floor and doors anyone may open: never a locked
        // room or a pocket walled off from the rest.
        var from = _transform.GetWorldPosition(board);
        if (BoardDrop(board) is not { } drop || Transform(drop.EntityId).GridUid != gridUid)
            return false;

        var floor = ReachableFloor(gridUid, grid, _map.TileIndicesFor(gridUid, grid, drop))
            .Where(tile => (_transform.ToMapCoordinates(_map.GridTileToLocal(gridUid, grid, tile)).Position - from).Length() >= pests.MinDistance)
            .ToList();
        var placed = 0;
        for (var attempt = 0; attempt < 400 && placed < contract.Count && floor.Count > 0; attempt++)
        {
            var at = _map.GridTileToLocal(gridUid, grid, _random.Pick(floor));

            var pest = Spawn(_random.Pick(pests.Mobs), at);
            // Not ghost roles: a player in one could keep it out of reach for good, and it is deleted when the job ends.
            RemComp<GhostTakeoverAvailableComponent>(pest);
            RemComp<GhostRoleComponent>(pest);
            contract.Spawned.Add(pest);
            placed++;
        }

        if (placed < contract.Count)
            return false;

        contract.Destination = station;
        return true;
    }

    /// <summary>How many tiles a walk from the board covers looking for floor to let pests loose on.</summary>
    private const int PestFloorTiles = 6000;

    /// <summary>
    /// The clear floor a walk from a tile reaches, through open floor and doors that ask for no access: where the crew
    /// can follow, so where pests may be let loose.
    /// </summary>
    private List<Vector2i> ReachableFloor(EntityUid gridUid, MapGridComponent grid, Vector2i start)
    {
        var floor = new List<Vector2i>();
        var seen = new HashSet<Vector2i> { start };
        var queue = new Queue<Vector2i>();
        queue.Enqueue(start);
        while (queue.Count > 0 && seen.Count <= PestFloorTiles)
        {
            var tile = queue.Dequeue();
            if (IsClearTile(gridUid, grid, tile) && Indoors(gridUid, grid, tile))
                floor.Add(tile);

            foreach (var step in new[] { new Vector2i(0, -1), new Vector2i(1, 0), new Vector2i(0, 1), new Vector2i(-1, 0) })
            {
                var next = tile + step;
                if (!seen.Add(next) || !_map.TryGetTileRef(gridUid, grid, next, out var nextTile) || _turf.IsSpace(nextTile))
                    continue;

                if (_turf.IsTileBlocked(gridUid, next, CollisionGroup.Impassable, grid) && !PublicDoor(gridUid, grid, next))
                    continue;

                queue.Enqueue(next);
            }
        }

        return floor;
    }

    /// <summary>
    /// Whether a tile is inside the hull: every side meets more of the station, not open space. Catwalks and floor outside
    /// an airlock border space, and pests let loose there would only suffocate.
    /// </summary>
    private bool Indoors(EntityUid gridUid, MapGridComponent grid, Vector2i tile)
    {
        foreach (var step in new[] { new Vector2i(0, -1), new Vector2i(1, 0), new Vector2i(0, 1), new Vector2i(-1, 0) })
        {
            if (!_map.TryGetTileRef(gridUid, grid, tile + step, out var side) || _turf.IsSpace(side))
                return false;
        }

        return true;
    }

    /// <summary>Whether a tile holds a door anyone may open.</summary>
    private bool PublicDoor(EntityUid gridUid, MapGridComponent grid, Vector2i tile)
    {
        var anchored = _map.GetAnchoredEntitiesEnumerator(gridUid, grid, tile);
        var door = false;
        while (anchored.MoveNext(out var uid))
        {
            if (!HasComp<DoorComponent>(uid))
                continue;

            if (TryComp<AccessReaderComponent>(uid, out var reader) && reader.Enabled
                && (reader.AccessLists.Count > 0 || reader.AccessKeys.Count > 0))
                return false;

            door = true;
        }

        return door;
    }

    /// <summary>Takes back a pest contract's vermin still alive once it ends, or when only some could be let loose.</summary>
    private void ReleasePests(WGContract contract)
    {
        if (Objective(contract) is not WGContractPests)
            return;

        foreach (var pest in PestsLeft(contract))
        {
            // Never a body someone plays.
            if (!_mind.TryGetMind(pest, out _, out _))
                QueueDel(pest);
        }

        contract.Spawned.Clear();
    }

    /// <summary>A pest contract's vermin still alive.</summary>
    private List<EntityUid> PestsLeft(WGContract contract)
    {
        return contract.Spawned.Where(pest => !TerminatingOrDeleted(pest) && HasComp<Content.Shared.Mobs.Components.MobStateComponent>(pest)
                                              && !_mobState.IsDead(pest)).ToList();
    }

    /// <summary>The contract pads on a station's grids.</summary>
    private List<EntityUid> Pads(EntityUid station)
    {
        var pads = new List<EntityUid>();
        var query = EntityQueryEnumerator<WGContractDropComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.GridUid != null && _station.GetOwningStation(uid, xform) == station)
                pads.Add(uid);
        }

        return pads;
    }

    /// <summary>Where a pad stands, as a compass point from the middle of its station: "north-east".</summary>
    private string PadPlace(EntityUid pad, EntityUid station)
    {
        if (StationCentre(station) is not { } centre)
            return Loc.GetString("wg-contract-direction-unknown");

        var offset = _transform.GetWorldPosition(pad) - centre;
        if (offset.LengthSquared() < 25f)
            return Loc.GetString("wg-contract-direction-middle");

        var bearing = (Math.Atan2(offset.X, offset.Y) * 180 / Math.PI + 360) % 360;
        return Loc.GetString(Directions[(int) Math.Round(bearing / 45) % 8]);
    }

    /// <summary>
    /// Whether a body is aboard a ship it could fly, one that is no contractor's station, at least so far from a station.
    /// </summary>
    private bool Launched(EntityUid body, EntityUid? station, float distance)
    {
        if (Transform(body).GridUid is not { } grid || !FlyableShip(grid))
            return false;

        return station is not { } home || SiteDistance(home, _transform.GetMapCoordinates(body)) >= distance;
    }

    /// <summary>
    /// Whether a grid is a ship that can be flown and is no contractor's station. A bought ship is often a station of its
    /// own, for late joins, so owning one is no bar.
    /// </summary>
    private bool FlyableShip(EntityUid grid)
    {
        if (!HasComp<ShuttleComponent>(grid))
            return false;

        if (_station.GetOwningStation(grid) is { } owner && ContractorHomes().ContainsValue(owner))
            return false;

        var consoles = EntityQueryEnumerator<ShuttleConsoleComponent, TransformComponent>();
        while (consoles.MoveNext(out _, out _, out var consoleXform))
        {
            if (consoleXform.GridUid == grid)
                return true;
        }

        return false;
    }

    /// <summary>Whether a body stands on the ground of one of the sector's worlds that contracts go to.</summary>
    private bool Landed(EntityUid body)
    {
        return Transform(body).MapUid is { } ground && GroundWorld(ground) is { } world && !ExcludedWorlds.Contains(world);
    }
}
