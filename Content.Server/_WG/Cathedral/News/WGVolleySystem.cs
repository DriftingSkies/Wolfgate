using Content.Server._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared.Weapons.Ranged.Events;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.News;

/// <summary>Whoever has this fires only with everybody else who has it: one shot every four seconds, on the world's clock.</summary>
[RegisterComponent]
public sealed partial class WGVolleyComponent : Component;

/// <summary>Holds every shot back until the volley.</summary>
public sealed partial class WGVolleySystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private WGCathedralStrokeSystem _stroke = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGVolleyComponent, ShotAttemptedEvent>(OnShot);
    }

    private void OnShot(Entity<WGVolleyComponent> ent, ref ShotAttemptedEvent args)
    {
        var now = _timing.CurTime;
        if (!WGVolley.Now(now) || _stroke.HeldAt(ent))
            args.Cancel();
    }
}
