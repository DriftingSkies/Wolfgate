using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Vehicles.Core;
using Content.Shared._WG.Vehicles.Grid.Components;

namespace Content.Server._WG.Cathedral.News;

/// <summary>A vehicle with visitors in it: nobody sees them, so it is the vehicle the Shard's people see, hear and hunt.</summary>
public sealed partial class WGCathedralNewsSystem
{
    /// <summary>Tiles a second from which one goes, and from which it goes as fast as somebody who runs.</summary>
    private const float Rolls = 0.5f, Speeds = 4f;

    /// <summary>Every vehicle with a player alive in it, and whether none of them is of the Choir.</summary>
    private readonly Dictionary<EntityUid, bool> _crewed = new();

    /// <summary>Who is in which vehicle, and who was at the last look.</summary>
    private Dictionary<EntityUid, EntityUid> _inside = new(), _before = new();

    private void Mind(EntityUid vehicle, TimeSpan now)
    {
        var xform = Transform(vehicle);
        if (CompOrNull<WGCathedralLayerComponent>(xform.MapUid)?.Ground != true)
            return;

        if (!TryComp<WGCathedralVisitorComponent>(vehicle, out var visitor))
        {
            visitor = AddComp<WGCathedralVisitorComponent>(vehicle);
            (visitor.Vehicle, visitor.Came, visitor.Called) = (true, now, now);
        }

        // Whoever has got in since the last look brings along what is made of them.
        foreach (var inside in Comp<VehicleInteriorComponent>(vehicle).Passengers)
        {
            if (HasComp<WGCathedralVisitorComponent>(inside))
                PassOn(inside, vehicle);
        }

        var speed = MathF.Abs(CompOrNull<GridVehicleMoverComponent>(vehicle)?.CurrentSpeed ?? 0f);
        visitor.Conduct = WGConduct.Rides | (speed >= Speeds ? WGConduct.Runs : speed > Rolls ? WGConduct.Walks : WGConduct.None);
        visitor.Worst = 0f;
        _visitors.Add((vehicle, visitor, _transform.GetWorldPosition(xform)));
    }

    /// <summary>Has everybody make at least as much of one as they do of another.</summary>
    private void PassOn(EntityUid from, EntityUid to)
    {
        var watchers = EntityQueryEnumerator<WGWatcherComponent>();
        while (watchers.MoveNext(out _, out var watcher))
        {
            if (watcher.Known.TryGetValue(from, out var value))
                watcher.Known[to] = Math.Max(value, watcher.Known.GetValueOrDefault(to));
        }
    }
}
