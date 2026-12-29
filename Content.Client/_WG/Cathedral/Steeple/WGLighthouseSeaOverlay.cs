using System.Numerics;
using Content.Shared._WG.Cathedral.Land;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Client.ResourceManagement;
using Robust.Shared.Enums;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._WG.Cathedral.Steeple;

/// <summary>As it is sung the steeple is a lighthouse, and the sea is outside every one of its windows.</summary>
public sealed partial class WGLighthouseSeaOverlay : Overlay
{
    private static readonly ProtoId<ShaderPrototype> Unshaded = "unshaded";

    [Dependency] private IEntityManager _entities = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private IResourceCache _cache = default!;

    private WGEveningSea? _sea;

    public override OverlaySpace Space => OverlaySpace.WorldSpaceBelowWorld;

    public WGLighthouseSeaOverlay()
    {
        IoCManager.InjectDependencies(this);
        // Over the sky.
        ZIndex = 5;
    }

    /// <inheritdoc/>
    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        // The levels below are drawn first, each by itself, and yours over them.
        return _player.LocalEntity is { } me && _entities.TryGetComponent<TransformComponent>(me, out var xform) && xform.MapUid == args.MapUid
               && _entities.System<WGSteepleSightSystem>().Outside > 0f;
    }

    /// <inheritdoc/>
    protected override void Draw(in OverlayDrawArgs args)
    {
        if (!_entities.TryGetComponent<WGCathedralLayerComponent>(args.MapUid, out var layer))
            return;

        _sea ??= new WGEveningSea(_cache);
        var box = args.WorldAABB;
        var tiles = new Box2i((int) MathF.Floor(box.Left), (int) MathF.Floor(box.Bottom), (int) MathF.Ceiling(box.Right), (int) MathF.Ceiling(box.Top));
        // The candles on the deck don't reach it, and down the shaft there is no sea.
        args.WorldHandle.UseShader(_prototypes.Index(Unshaded).Instance());
        _sea.Draw(args.WorldHandle, tiles, _timing.RealTime, _entities.System<WGSteepleSightSystem>().Outside, but: WGSteepleSightSystem.Inside(layer));
        args.WorldHandle.UseShader(null);
    }
}
