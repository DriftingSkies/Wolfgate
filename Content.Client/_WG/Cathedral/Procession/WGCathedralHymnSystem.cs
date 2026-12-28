using System.Numerics;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Hope;
using Robust.Client.Player;
using Robust.Shared.Map;

namespace Content.Client._WG.Cathedral.Procession;

/// <summary>How far the Sultan's hymn has the player who hears it on the Shard. Within it the world is an ordinary one.</summary>
public sealed partial class WGCathedralHymnSystem : EntitySystem
{
    private const string Hers = "Sultan";

    /// <summary>Seconds it takes to come over them, and tiles over which it stops at its edge.</summary>
    private const float Comes = 1.5f, Edge = 2f;

    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    private readonly List<(MapId Map, Vector2 At, float Range)> _sung = new();

    /// <summary>How much of it there is, 0 to 1.</summary>
    public float Amount { get; private set; }

    /// <inheritdoc/>
    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);
        _sung.Clear();
        if (_player.LocalEntity is not { } me || !HasComp<WGCathedralLayerComponent>(Transform(me).MapUid))
        {
            Amount = 0f;
            return;
        }

        var hears = TryComp<WGHymnListenerComponent>(me, out var listener) && listener.Source == Hers;
        Amount = Math.Clamp(Amount + (hears ? frameTime : -frameTime) / Comes, 0f, 1f);
        var sources = EntityQueryEnumerator<WGHymnSourceComponent, TransformComponent>();
        while (sources.MoveNext(out _, out var hymn, out var xform))
        {
            if (!hymn.Silent && hymn.Source == Hers)
                _sung.Add((xform.MapID, _transform.GetWorldPosition(xform), hymn.Range));
        }
    }

    /// <summary>How much of it there is at a place, 0 to 1.</summary>
    public float At(MapId map, Vector2 at)
    {
        var most = 0f;
        foreach (var (on, where, range) in _sung)
        {
            if (on == map)
                most = Math.Max(most, Math.Clamp((range - (where - at).Length()) / Edge, 0f, 1f));
        }

        return most;
    }
}
