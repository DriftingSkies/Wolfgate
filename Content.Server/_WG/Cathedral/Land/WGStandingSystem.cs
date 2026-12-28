using Content.Server._WG.Cathedral.World;
using Content.Server.Database;
using Content.Shared._WG.Cathedral.Land;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Land;

/// <summary>Counts those who wait in the close: one for each name on the Wall, from every round there has been, and one more for each death.</summary>
public sealed partial class WGStandingSystem : EntitySystem
{
    private static readonly TimeSpan Every = TimeSpan.FromSeconds(5);

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IServerDbManager _db = default!;
    [Dependency] private WGCathedralSystem _rites = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;

    /// <summary>The names that were on the Wall before this round.</summary>
    private int _before;
    private TimeSpan _next;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent((ref WGCathedralBuiltEvent _) => Count());
    }

    private async void Count()
    {
        try
        {
            var (_, total) = await _db.GetCathedralNamesAsync(0, 1, string.Empty);
            _before = Math.Max(0, total - _rites.DeadThisRound().Count);
        }
        catch (Exception e)
        {
            Log.Error($"The names on the Wall couldn't be counted: {e}");
        }
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        if (_timing.CurTime < _next)
            return;

        _next = _timing.CurTime + Every;
        if (!_world.TryGetGround(out var ground) || !TryComp<WGCathedralLayerComponent>(ground, out var layer))
            return;

        var count = Math.Min(WGStanding.Most, WGStanding.First + _before + _rites.DeadThisRound().Count);
        if (layer.Standing == count)
            return;

        layer.Standing = count;
        Dirty(ground.Value.Owner, layer);
    }
}
