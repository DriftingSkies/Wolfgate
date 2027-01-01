using System.Linq;
using System.Numerics;
using Content.Client.UserInterface.Systems.Actions.Controls;
using Content.Client.UserInterface.Systems.Actions.Widgets;
using Content.Shared._WG.Cathedral.Sight;
using Content.Shared.CCVar;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Client.UserInterface;
using Robust.Shared.Configuration;
using Robust.Shared.Timing;

namespace Content.Client._WG.Cathedral.Sight;

/// <summary>Has the button that shuts your eyes glow until you have used it once.</summary>
public sealed partial class WGShutEyesGlowSystem : EntitySystem
{
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private IUserInterfaceManager _ui = default!;

    private WGShutEyesGlow? _glow;

    /// <inheritdoc/>
    public override void Shutdown()
    {
        base.Shutdown();
        Clear();
    }

    /// <inheritdoc/>
    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);
        var button = Button();
        if (_glow?.Parent == button)
            return;

        // The bar hands its buttons other actions as they come and go.
        Clear();
        if (button != null)
            button.AddChild(_glow = new WGShutEyesGlow());
    }

    private void Clear()
    {
        // It goes with its button when the whole screen does.
        if (_glow is { Disposed: false })
            _glow.Orphan();
        _glow = null;
    }

    /// <summary>The button to point out, if it is on the bar and they haven't used it yet.</summary>
    private ActionButton? Button()
    {
        if (CompOrNull<WGShutEyesComponent>(_player.LocalEntity) is not { Known: false, Quiet: false, Action: { } action })
            return null;

        return _ui.GetActiveUIWidgetOrNull<ActionsBar>()?.ActionsContainer.GetButtons().FirstOrDefault(one => one.ActionId == action);
    }
}

/// <summary>Gold light round the button it is put on, coming and going.</summary>
public sealed partial class WGShutEyesGlow : Control
{
    /// <summary>How far the light reaches, and the seconds it takes to come and go.</summary>
    private const float Reach = 10f, Takes = 2.4f;

    private static readonly Color Light = Color.FromHex("#ffd58a");

    [Dependency] private IConfigurationManager _config = default!;
    [Dependency] private IGameTiming _timing = default!;

    public WGShutEyesGlow()
    {
        IoCManager.InjectDependencies(this);
        MouseFilter = MouseFilterMode.Ignore;
    }

    /// <inheritdoc/>
    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);
        var strength = _config.GetCVar(CCVars.ReducedMotion) ? 0.75f : 0.6f + 0.4f * MathF.Sin((float) (_timing.RealTime.TotalSeconds % Takes / Takes) * MathF.Tau);
        var steps = Math.Max(1, (int) MathF.Round(Reach * UIScale));
        for (var i = 0; i < steps; i++)
        {
            var fade = 1f - i / (float) steps;
            handle.DrawRect(new UIBox2(new Vector2(-i), PixelSize + new Vector2(i)), Light.WithAlpha(fade * fade * 0.8f * strength), false);
        }
    }
}
