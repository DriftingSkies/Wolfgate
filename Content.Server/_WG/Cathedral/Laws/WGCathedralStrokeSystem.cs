using System.Numerics;
using Content.Server._WG.Cathedral.Chapels;
using Content.Server._WG.Cathedral.Hounds;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Nave;
using Content.Shared._WG.Cathedral.People;
using Content.Shared.Interaction.Events;
using Content.Shared.NPC;
using Content.Shared.Weapons.Ranged.Events;
using Robust.Server.GameObjects;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Laws;

/// <summary>On one of the Shard's own whose mind is awake, while the stroke is held: it neither walks nor fights.</summary>
[RegisterComponent, Access(typeof(WGCathedralStrokeSystem))]
public sealed partial class WGHeldComponent : Component;

/// <summary>Everyone who belongs to the Shard stands still on the stroke. Timetable walkers stop because their lines do.</summary>
public sealed partial class WGCathedralStrokeSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private TransformSystem _transform = default!;
    [Dependency] private WGCathedralChapelSystem _chapels = default!;

    private bool _held, _naveHeld;

    /// <summary>Places round which they have been made to stand still, stroke or not, and until when.</summary>
    private readonly List<(EntityUid Map, Vector2 At, float Range, TimeSpan Until)> _holds = new();

    /// <summary>Whether it is the stroke now, and there is a bell and somebody to ring it.</summary>
    public bool Held => WGCathedralBreath.Held(WGCathedralBreath.At(_timing.CurTime)) && _chapels.Kept(WGCathedralChapelKind.Belfry);

    /// <summary>The same for wherever somebody is: while one hand does the work of two the nave has strokes of its own.</summary>
    public bool HeldAt(EntityUid uid)
    {
        if (Held)
            return true;

        var xform = Transform(uid);
        if (_holds.Count > 0)
        {
            var at = _transform.GetWorldPosition(xform);
            foreach (var hold in _holds)
            {
                if (hold.Map == xform.MapUid && (hold.At - at).LengthSquared() <= hold.Range * hold.Range)
                    return true;
            }
        }

        return TryComp<WGCathedralLayerComponent>(xform.MapUid, out var layer) && layer.Quick
               && layer.Held(_transform.GetWorldPosition(xform) - layer.Centre, _timing.CurTime);
    }

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<ActiveNPCComponent, ComponentAdd>(OnWoken);
        SubscribeLocalEvent<WGHeldComponent, AttackAttemptEvent>((_, _, args) => args.Cancel());
        SubscribeLocalEvent<WGHeldComponent, ShotAttemptedEvent>(OnShot);
    }

    /// <summary>Has whoever belongs to the Shard stand still round a place, as they do on the stroke.</summary>
    public void Hold(EntityUid map, Vector2 at, float range, TimeSpan time)
    {
        _holds.Add((map, at, range, _timing.CurTime + time));
        Refresh();
    }

    /// <summary>Whoever wakes while the bell rings stands still for the rest of it.</summary>
    private void OnWoken(Entity<ActiveNPCComponent> ent, ref ComponentAdd args)
    {
        if ((_held || _naveHeld || _holds.Count > 0) && (HasComp<WGPilgrimComponent>(ent) || HasComp<WGHoundComponent>(ent))
            && HasComp<WGCathedralLayerComponent>(Transform(ent).MapUid) && HeldAt(ent))
            EnsureComp<WGHeldComponent>(ent);
    }

    private void OnShot(Entity<WGHeldComponent> ent, ref ShotAttemptedEvent args)
    {
        args.Cancel();
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var held = Held;
        var nave = WGCathedralNave.Held(_timing.CurTime);
        var over = _holds.RemoveAll(hold => _timing.CurTime >= hold.Until) > 0;
        if (held == _held && nave == _naveHeld && !over)
            return;

        _held = held;
        _naveHeld = nave;
        Refresh();
    }

    /// <summary>Stops those who should stand still now, and lets the others go.</summary>
    private void Refresh()
    {
        var let = EntityQueryEnumerator<WGHeldComponent>();
        while (let.MoveNext(out var uid, out _))
        {
            if (!HeldAt(uid))
                RemCompDeferred<WGHeldComponent>(uid);
        }

        if (!_held && !_naveHeld && _holds.Count == 0)
            return;

        var awake = EntityQueryEnumerator<WGPilgrimComponent, ActiveNPCComponent, TransformComponent>();
        while (awake.MoveNext(out var uid, out _, out _, out var xform))
        {
            if (HasComp<WGCathedralLayerComponent>(xform.MapUid) && HeldAt(uid))
                EnsureComp<WGHeldComponent>(uid);
        }

        // In mid-stride, all four.
        var hounds = EntityQueryEnumerator<WGHoundComponent, ActiveNPCComponent, TransformComponent>();
        while (hounds.MoveNext(out var uid, out _, out _, out var xform))
        {
            if (HasComp<WGCathedralLayerComponent>(xform.MapUid) && HeldAt(uid))
                EnsureComp<WGHeldComponent>(uid);
        }
    }
}
