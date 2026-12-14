using System.Linq;
using System.Numerics;
using Content.Server._WG.Planets;
using Content.Shared._FarHorizons.StarSystem;
using Content.Shared._WG.Contracts;
using Content.Shared._WG.Lattice;
using Robust.Shared.Map;
using Robust.Shared.Random;

namespace Content.Server._WG.Contracts;

/// <summary>
/// Offer areas and the board's map: the circle a space site will be picked in, rolled when the offer is posted so the
/// map can show it, and what the map draws for each contract and behind them all.
/// </summary>
public sealed partial class WGContractSystem
{
    /// <summary>Smallest radius of an offer's area, in metres.</summary>
    public const float AreaMinRadius = 600f;

    /// <summary>Largest radius of an offer's area, in metres.</summary>
    public const float AreaMaxRadius = 3000f;

    /// <summary>An area's radius as a share of the width of the band round its contractor its site may be in.</summary>
    private const float AreaShare = 0.35f;

    /// <summary>Tries at a clear point inside an area before the site is looked for in the whole band instead.</summary>
    private const int AreaAttempts = 40;

    /// <summary>How far a sweep or deploy point keeps from grids and stations.</summary>
    private const float PointClearance = 1000f;

    /// <summary>How long the map's bands, worlds and stations are kept before they are read again.</summary>
    private static readonly TimeSpan MapContextLifetime = TimeSpan.FromSeconds(30);

    private WGContractMapContext? _mapContext;
    private TimeSpan _mapContextAt;

    /// <summary>The board's station the kept map was read round; another station's board reads its own.</summary>
    private EntityUid? _mapContextBoard;

    /// <summary>
    /// The band of open space round its contractor an objective's site is picked in, its clearance from grids and how
    /// many points it needs; null for work at stations or on a world.
    /// </summary>
    private (float Min, float Max, float Clearance, int Points)? SpaceBand(WGContract contract, WGContractObjective objective)
    {
        if (objective.Planet != null)
            return null;

        return objective switch
        {
            WGContractBounty o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractRecovery o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractTow o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractSurvey o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractEscort o => (o.MinDistance, o.MaxDistance, EscortClearance, 1),
            WGContractClear o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractRepair o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractDownload o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractInspect o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractOperation o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractPicket o => (o.MinDistance, o.MaxDistance, o.StationClearance, 1),
            WGContractSweep o => (o.MinDistance, o.MaxDistance, PointClearance, Math.Max(1, contract.Count)),
            WGContractDeploy o => (o.MinDistance, o.MaxDistance, PointClearance, Math.Max(1, contract.Count)),
            _ => null,
        };
    }

    /// <summary>An area's radius for a band, wide enough for every point a sweep or deploy spaces apart in it.</summary>
    public static float AreaRadius(float min, float max, int points)
    {
        var radius = Math.Clamp((Math.Max(min, max) - min) * AreaShare, AreaMinRadius, AreaMaxRadius);
        return points > 1 ? Math.Max(radius, SweepSpacing * MathF.Sqrt(points) * 1.2f) : radius;
    }

    /// <summary>
    /// Rolls the circle an offer's space site will be picked in. True for work with no space site; false if no clear
    /// circle can be found now, so the offer is not posted.
    /// </summary>
    private bool RollArea(WGContract contract, WGContractPrototype template)
    {
        if (SpaceBand(contract, Objective(contract)) is not { } band)
            return true;

        var radius = AreaRadius(band.Min, band.Max, band.Points);
        var far = Math.Max(band.Min, band.Max);
        // The circle's middle stays far enough in that most of it lies in the band; a narrow band's sits on its middle.
        var inner = band.Min + radius * 0.5f;
        var outer = far - radius * 0.5f;
        if (outer < inner)
            inner = outer = (band.Min + far) / 2f;

        if (PickSite(contract.Home, inner, outer, band.Clearance, quiet: true) is not { } centre)
            return false;

        contract.Area = centre;
        contract.AreaRadius = radius;
        return true;
    }

    /// <summary>
    /// A clear point inside the contract's posted area; if that has filled up since it was posted, or the offer has
    /// none, anywhere in the band round its contractor, widening as the plain search does.
    /// </summary>
    private MapCoordinates? PickSite(WGContract contract, float min, float max, float clearance, bool quiet = false)
    {
        if (contract.Area is { } area)
        {
            for (var attempt = 0; attempt < AreaAttempts; attempt++)
            {
                var point = area.Position + _random.NextAngle().ToVec() * contract.AreaRadius * MathF.Sqrt(_random.NextFloat());
                if (ClearSite(area.MapId, point, clearance))
                    return new MapCoordinates(point, area.MapId);
            }

            Log.Debug($"Contract {contract.Id}'s posted area has filled up; looking in its whole band.");
        }

        return PickSite(contract.Home, min, max, clearance, quiet);
    }

    /// <summary>Whether a point is open space a site may go at: clear of grids, reality anchors and players.</summary>
    private bool ClearSite(MapId map, Vector2 point, float clearance)
    {
        return _scheduler.IsClearSpace(map, point, SiteClearance, clearance)
               && !_lattice.NearAnchor(map, point, AnchorClearance)
               && !PlayerNear(new MapCoordinates(point, map), PlayerClearance);
    }

    /// <summary>Where a contract's work lies, as the board's map draws it; null for work with no place to show.</summary>
    private WGContractMapView? MapView(WGContract contract, WGContractPrototype proto)
    {
        var map = new WGContractMapView();
        if (contract.Area is { } area)
        {
            map.Centre = area.Position;
            map.Radius = contract.AreaRadius;
            map.Band = BandName(area);
        }

        switch (Objective(contract))
        {
            case WGContractCourier:
                AddStop(map, contract.Origin ?? contract.Pickup ?? PostedAt(contract, proto));
                AddStop(map, contract.Destination);
                break;
            case WGContractSupply { Planet: null }:
                AddStop(map, PostedAt(contract, proto));
                AddStop(map, contract.Destination);
                break;
            case WGContractMailRun:
                AddStop(map, PostedAt(contract, proto));
                foreach (var stop in contract.Stops)
                {
                    AddStop(map, stop);
                }

                break;
            case WGContractEscort:
                AddStop(map, contract.Home);
                AddStop(map, contract.Destination);
                break;
            case WGContractErrand:
                AddStop(map, contract.Home);
                break;
            case WGContractLaunch:
                AddStop(map, PostedAt(contract, proto));
                break;
        }

        if (contract.PlanetGround is { } ground && !TerminatingOrDeleted(ground) && WorldCentre(ground) is { } world)
        {
            map.Centre = world;
            map.Radius = 0f;
            map.World = Name(ground);
            map.Cavern = Objective(contract).Planet is { Cavern: true };
        }

        // A run or a world's work lies in the band of where it ends.
        if (map.Band == null && SectorMap() is { } sector && (map.Centre ?? (map.Route.Count > 0 ? map.Route[^1] : null)) is { } end)
            map.Band = BandName(new MapCoordinates(end, sector));

        return map.Centre != null || map.Route.Count > 0 ? map : null;
    }

    /// <summary>The map the public board's station is on: the sector.</summary>
    private MapId? SectorMap()
    {
        return BoardStation() is { } board && _station.GetLargestGrid(board) is { } grid ? Transform(grid).MapID : null;
    }

    /// <summary>The station an offer's cargo waits at before it is taken: the public board's, else its contractor's own.</summary>
    private EntityUid? PostedAt(WGContract contract, WGContractPrototype proto)
    {
        return _proto.Index(proto.Contractor).Board == WGContractBoards.Central ? BoardStation() : contract.Home;
    }

    private void AddStop(WGContractMapView map, EntityUid? station)
    {
        if (station is { } uid && !TerminatingOrDeleted(uid) && StationCentre(uid) is { } at)
            map.Route.Add(at);
    }

    /// <summary>Where a world lies on the sector map, from the network its ground belongs to.</summary>
    private Vector2? WorldCentre(EntityUid ground)
    {
        var networks = EntityQueryEnumerator<WGPlanetNetworkComponent>();
        while (networks.MoveNext(out var network))
        {
            if (network.GroundMap == ground)
                return network.Centre;
        }

        return null;
    }

    /// <summary>The surface built for the world whose centre lies nearest a point, within a kilometre.</summary>
    private string? SurfaceAt(Vector2 position)
    {
        string? best = null;
        var nearest = 1000f;
        var networks = EntityQueryEnumerator<WGPlanetNetworkComponent>();
        while (networks.MoveNext(out var network))
        {
            var distance = (network.Centre - position).Length();
            if (distance >= nearest)
                continue;

            nearest = distance;
            best = network.Surface;
        }

        return best;
    }

    /// <summary>The name of the Lattice band a point lies in, or null off the Lattice.</summary>
    private string? BandName(MapCoordinates point)
    {
        return _lattice.BandOf(point, out _) is { } band ? Loc.GetString(band.Name) : null;
    }

    /// <summary>The bands, worlds and contractor stations the map draws behind the offers, read again now and then.</summary>
    private WGContractMapContext MapContext(Dictionary<string, EntityUid> homes)
    {
        var now = _timing.CurTime;
        var boardStation = BoardStation();
        if (_mapContext != null && boardStation == _mapContextBoard && now >= _mapContextAt && now - _mapContextAt < MapContextLifetime)
            return _mapContext;

        var context = new WGContractMapContext();
        // A station entity sits in nullspace; the sector is the map its largest grid is on.
        if (boardStation is { } board && _station.GetLargestGrid(board) is { } grid && Transform(grid).MapUid is { } sector)
        {
            context.Sector = GetNetEntity(sector);
            if (TryComp<WGLatticeFieldComponent>(sector, out var field) && _proto.TryIndex(field.Profile, out var profile))
            {
                context.Anchors = field.HexAlive.Count;
                context.AnchorsStanding = field.HexAlive.Count(alive => alive);
                context.AnchorPoints.AddRange(field.Hex);
                context.AnchorAlive.AddRange(field.HexAlive);
                for (var i = 0; i < profile.Bands.Count; i++)
                {
                    var inner = i < field.Edges.Count ? field.Edges[i] : profile.Bands[i].Edge;
                    context.Bands.Add(new WGContractMapBand(Loc.GetString(profile.Bands[i].Name), inner) { Garbled = profile.Bands[i].Garbled });
                }

                context.Reach = profile.Reach;
                context.Thresholds.AddRange(field.Thresholds);
                for (var i = 0; i < field.Anchors.Count && i < field.Strengths.Count; i++)
                {
                    context.FieldAnchors.Add(field.Anchors[i]);
                    context.FieldStrengths.Add(field.Strengths[i]);
                }
            }

            if (TryComp<StarSystemMapComponent>(sector, out var system) && system.StarSystem is { } planets)
            {
                foreach (var planet in planets.Planets)
                {
                    // A world's hazard pay and quarantine come from the ground built for it, which sits at its centre.
                    var surface = SurfaceAt(planet.Position);
                    var hazard = surface != null && FaunaFor(surface) is { } fauna ? fauna.HazardPay : 1f;
                    var quarantined = surface != null && ExcludedWorlds.Contains(surface);
                    context.Worlds.Add(new WGContractMapWorld(planet.Name, planet.Position, planet.Radius, hazard, quarantined));
                }
            }
        }

        foreach (var group in homes.GroupBy(h => h.Value))
        {
            var first = group.Select(h => _proto.Index<WGContractorPrototype>(h.Key)).OrderBy(c => c.Order).First();
            if (StationCentre(group.Key) is { } at)
                context.Stations.Add(new WGContractMapStation(StationName(group.Key), first.Color, at, group.Key == boardStation));
        }

        _mapContext = context;
        _mapContextAt = now;
        _mapContextBoard = boardStation;
        return context;
    }
}
