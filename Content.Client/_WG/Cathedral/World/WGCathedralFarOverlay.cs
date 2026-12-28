using System.Numerics;
using Content.Client._FarHorizons.StarSystem;
using Content.Client.Parallax;
using Content.Shared._FarHorizons.CCVar;
using Content.Shared._FarHorizons.StarSystem;
using Content.Shared._FarHorizons.StarSystem.Helpers;
using Content.Shared._WG.Cathedral.World;
using Content.Shared._WG.Rests;
using Robust.Client.Graphics;
using Robust.Shared.Configuration;
using Robust.Shared.Enums;
using Robust.Shared.Prototypes;

namespace Content.Client._WG.Cathedral.World;

/// <summary>
/// Draws the Shard very small from anywhere on a map it hangs over, on the bearing it lies on, as the pockets' stars are.
/// It fades as a ship comes near enough to see the world itself.
/// </summary>
public sealed class WGCathedralFarOverlay : Overlay
{
    /// <summary>Its drawn radius in metres, and how far from its middle its steeple and its ring reach, in radii.</summary>
    private const float Radius = 0.3f, Reach = 2.5f;

    /// <summary>Metres from it at which it starts to show, and at which it is all there.</summary>
    private const float Near = 700f, Far = 1500f;

    private readonly IEntityManager _entMan;
    private readonly IConfigurationManager _cfg;
    private readonly WGCathedralOrbitSystem _orbit;
    private readonly PlanetOverlay _builder;
    private Planet? _planet;
    private ShaderInstance? _shader;

    public override OverlaySpace Space => OverlaySpace.WorldSpaceBelowWorld;

    public WGCathedralFarOverlay(IEntityManager entMan, IPrototypeManager proto, IConfigurationManager cfg, WGCathedralOrbitSystem orbit)
    {
        ZIndex = ParallaxSystem.ParallaxZIndex + 2;
        _entMan = entMan;
        _cfg = cfg;
        _orbit = orbit;
        _builder = new PlanetOverlay(entMan, proto);
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        return _cfg.GetCVar(FHCCVars.RenderStarSystem) && _entMan.HasComponent<WGCathedralOrbitComponent>(args.MapUid);
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (!_entMan.TryGetComponent<WGCathedralOrbitComponent>(args.MapUid, out var sky)
            || !_entMan.TryGetComponent<StarSystemMapComponent>(args.MapUid, out var system) || system.StarSystem is not { } stars)
            return;

        var view = args.WorldAABB;
        var eye = args.Viewport.Eye?.Position.Position ?? view.Center;
        var fade = Math.Clamp(((sky.At - eye).Length() - Near) / (Far - Near), 0f, 1f);
        var box = Box2.CenteredAround(WGSectorStars.SeenAt(eye, sky.At), new Vector2(Radius * Reach * 2f));
        if (fade <= 0f || !box.Intersects(view))
            return;

        foreach (var planet in stars.Planets)
        {
            if (planet.Shader != WGCathedralOrbitSystem.Shader || ReferenceEquals(planet, _planet))
                continue;

            _planet = planet;
            _shader = _builder.SetupPlanetShader(planet, stars.Star);
        }

        if (_planet is not { } shard || _shader is not { } shader || (shard.Position - sky.At).LengthSquared() > 1f)
            return;

        // The shader places the body in its own units: hand it a frame round the body, with no parallax.
        shader.SetParameter("planetaryRadiusFactor", 1f);
        shader.SetParameter("planetRadius", 1f);
        shader.SetParameter("parallaxCenter", shard.Position);
        shader.SetParameter("viewportMin", shard.Position - new Vector2(Reach));
        shader.SetParameter("viewportSize", new Vector2(Reach * 2f));
        _orbit.Feed(shard, stars.Star, shader, view.Width / args.Viewport.Size.X / Radius);
        args.WorldHandle.UseShader(shader);
        args.WorldHandle.DrawRect(box, Color.White.WithAlpha(fade));
        args.WorldHandle.UseShader(null);
    }
}
