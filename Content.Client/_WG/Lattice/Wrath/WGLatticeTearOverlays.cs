using System.Numerics;
using Content.Shared._WG.Lattice;
using Robust.Client.Graphics;
using Robust.Shared.Enums;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._WG.Lattice.Wrath;

/// <summary>The world-to-screen axes the distortion shaders need, in pixels per metre.</summary>
internal static class WGLatticeAxes
{
    public static (Vector2 Right, Vector2 Up) Of(in OverlayDrawArgs args)
    {
        var origin = args.Viewport.WorldToLocal(Vector2.Zero);
        var right = args.Viewport.WorldToLocal(Vector2.UnitX) - origin;
        var up = args.Viewport.WorldToLocal(Vector2.UnitY) - origin;
        right.Y = -right.Y;
        up.Y = -up.Y;
        return (right, up);
    }
}

/// <summary>
/// Reality torn where the Lattice's fire lands: a white-violet flash, a shockwave that throws the picture aside, the
/// world broken into blocks and a hexagon lattice burnt into it for a moment. A rift or a broken Ward also turns the
/// world to its violet negative and slips its rows.
/// </summary>
public sealed class WGLatticeTearOverlay : Overlay
{
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private IGameTiming _timing = default!;

    private const int Max = 12;
    private static readonly ProtoId<ShaderPrototype> Shader = "WGLatticeTear";
    private readonly WGLatticeWrathSystem _system;
    private readonly ShaderInstance _shader;
    private readonly Vector2[] _centres = new Vector2[Max];
    private readonly float[] _ages = new float[Max];
    private readonly float[] _kinds = new float[Max];

    public override OverlaySpace Space => OverlaySpace.WorldSpace;

    public override bool RequestScreenTexture => true;

    public WGLatticeTearOverlay(WGLatticeWrathSystem system)
    {
        IoCManager.InjectDependencies(this);
        _system = system;
        ZIndex = 194;
        _shader = _proto.Index(Shader).InstanceUnique();
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        var now = _timing.CurTime;
        var count = 0;
        var view = args.WorldAABB.Enlarged(80f);
        // The newest first: they are the ones still flaring.
        for (var i = _system.Hits.Count - 1; i >= 0 && count < Max; i--)
        {
            var (map, at, when, kind) = _system.Hits[i];
            if (map != args.MapId || !view.Contains(at))
                continue;

            _centres[count] = at;
            _ages[count] = (float) (now - when).TotalSeconds;
            _kinds[count] = (float) kind;
            count++;
        }

        for (var i = count; i < Max; i++)
        {
            _centres[i] = Vector2.Zero;
            _ages[i] = -1f;
            _kinds[i] = 0f;
        }

        return count > 0;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (ScreenTexture == null)
            return;

        var (right, up) = WGLatticeAxes.Of(args);
        _shader.SetParameter("SCREEN_TEXTURE", ScreenTexture);
        _shader.SetParameter("viewportMin", args.WorldAABB.BottomLeft);
        _shader.SetParameter("viewportSize", args.WorldAABB.Size);
        _shader.SetParameter("worldToScreenX", right);
        _shader.SetParameter("worldToScreenY", up);
        _shader.SetParameter("centres", _centres);
        _shader.SetParameter("ages", _ages);
        _shader.SetParameter("kinds", _kinds);
        _shader.SetParameter("still", _system.Still);
        args.WorldHandle.UseShader(_shader);
        args.WorldHandle.DrawRect(args.WorldAABB, Color.White);
        args.WorldHandle.UseShader(null);
    }
}

/// <summary>An anchor's reality waves running out: a violet front that shears space and crackles with the lattice.</summary>
public sealed class WGLatticeWrathWaveOverlay : Overlay
{
    [Dependency] private IPrototypeManager _proto = default!;

    private static readonly ProtoId<ShaderPrototype> Shader = "WGLatticeWrathWave";
    private readonly WGLatticeWrathSystem _system;
    private readonly ShaderInstance _shader;
    private readonly Vector2[] _centres = new Vector2[4];
    private Vector4 _radii;
    private Vector4 _reaches;

    public override OverlaySpace Space => OverlaySpace.WorldSpace;

    public override bool RequestScreenTexture => true;

    public WGLatticeWrathWaveOverlay(WGLatticeWrathSystem system)
    {
        IoCManager.InjectDependencies(this);
        _system = system;
        ZIndex = 191;
        _shader = _proto.Index(Shader).InstanceUnique();
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        var count = 0;
        var radii = new float[4];
        var reaches = new float[4];
        var pad = WGLatticeWrathMath.WaveWidth * 3f;
        foreach (var wave in _system.Waves)
        {
            if (count == 4)
                break;

            if (wave.Event.Map != args.MapId)
                continue;

            var front = _system.Front(wave);
            var near = Vector2.Distance(wave.Event.Origin, args.WorldAABB.ClosestPoint(wave.Event.Origin));
            if (front + pad < near || front > wave.Event.Reach + pad)
                continue;

            _centres[count] = wave.Event.Origin;
            radii[count] = front;
            reaches[count] = wave.Event.Reach;
            count++;
        }

        for (var i = count; i < 4; i++)
            _centres[i] = Vector2.Zero;

        _radii = new Vector4(radii[0], radii[1], radii[2], radii[3]);
        _reaches = new Vector4(reaches[0], reaches[1], reaches[2], reaches[3]);
        return count > 0;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (ScreenTexture == null)
            return;

        var (right, up) = WGLatticeAxes.Of(args);
        _shader.SetParameter("SCREEN_TEXTURE", ScreenTexture);
        _shader.SetParameter("viewportMin", args.WorldAABB.BottomLeft);
        _shader.SetParameter("viewportSize", args.WorldAABB.Size);
        _shader.SetParameter("worldToScreenX", right);
        _shader.SetParameter("worldToScreenY", up);
        _shader.SetParameter("centre0", _centres[0]);
        _shader.SetParameter("centre1", _centres[1]);
        _shader.SetParameter("centre2", _centres[2]);
        _shader.SetParameter("centre3", _centres[3]);
        _shader.SetParameter("radii", _radii);
        _shader.SetParameter("reaches", _reaches);
        _shader.SetParameter("width", WGLatticeWrathMath.WaveWidth);
        _shader.SetParameter("still", _system.Still);
        args.WorldHandle.UseShader(_shader);
        args.WorldHandle.DrawRect(args.WorldAABB, Color.White);
        args.WorldHandle.UseShader(null);
    }
}

/// <summary>A heavy hit close by: the screen's edges flare violet, its colours split and its rows tear, then settle.</summary>
public sealed class WGLatticeJoltOverlay : Overlay
{
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private IGameTiming _timing = default!;

    private const float Seconds = 0.9f;
    private static readonly ProtoId<ShaderPrototype> Shader = "WGLatticeJolt";
    private readonly ShaderInstance _shader;
    private TimeSpan _start;
    private float _peak;
    private float _strength;

    /// <summary>True with reduced motion: the flare only, no tearing.</summary>
    public bool Still;

    public override OverlaySpace Space => OverlaySpace.WorldSpace;

    public override bool RequestScreenTexture => true;

    public WGLatticeJoltOverlay()
    {
        IoCManager.InjectDependencies(this);
        ZIndex = 195;
        _shader = _proto.Index(Shader).InstanceUnique();
    }

    public void Start(TimeSpan now, float strength)
    {
        if (strength <= _strength)
            return;

        _start = now;
        _peak = strength;
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        var t = (float) (_timing.CurTime - _start).TotalSeconds / Seconds;
        // Hits at once, then drains away.
        _strength = t is < 0f or > 1f ? 0f : _peak * (1f - t) * (1f - t);
        return _strength > 0.001f;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (ScreenTexture == null)
            return;

        _shader.SetParameter("SCREEN_TEXTURE", ScreenTexture);
        _shader.SetParameter("strength", _strength);
        _shader.SetParameter("still", Still);
        args.WorldHandle.UseShader(_shader);
        args.WorldHandle.DrawRect(args.WorldAABB, Color.White);
        args.WorldHandle.UseShader(null);
    }
}
