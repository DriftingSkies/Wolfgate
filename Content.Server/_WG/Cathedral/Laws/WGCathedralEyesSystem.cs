using System.Numerics;
using Content.Server._WG.Cathedral.Sight;
using Content.Server._WG.Cathedral.World;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared.Bed.Sleep;
using Content.Shared.Examine;
using Content.Shared.Eye.Blinding.Components;
using Content.Shared.Ghost;
using Content.Shared.Mobs.Systems;
using Content.Shared.Movement.Components;
using Content.Shared.Standing;

namespace Content.Server._WG.Cathedral.Laws;

/// <summary>Whether a visitor is looking at something. What nobody looks at on the Shard isn't settled.</summary>
public sealed partial class WGCathedralEyesSystem : EntitySystem
{
    /// <summary>Tiles on a player's screen to either side of them, and up and down.</summary>
    public const int Across = 10, Down = 7;

    /// <summary>The cosine of how far to either side of the way they face somebody still looks at a thing.</summary>
    private const float Quarter = 0.707f;

    [Dependency] private ExamineSystemShared _examine = default!;
    [Dependency] private MobStateSystem _mobs = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private StandingStateSystem _standing = default!;
    [Dependency] private WGCathedralSightSystem _sight = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;

    /// <summary>
    /// Whether any visitor on their feet with open eyes has a thing on their screen, in front of them and nothing between.
    /// What the Choir see doesn't count.
    /// </summary>
    /// <param name="thing">What is looked at.</param>
    /// <param name="most">Tiles it may be away.</param>
    public bool On(EntityUid thing, int most = Across)
    {
        var xform = Transform(thing);
        if (!HasComp<WGCathedralLayerComponent>(xform.MapUid))
            return false;

        var at = _transform.GetWorldPosition(xform);
        foreach (var (_, mob) in _world.Visitors())
        {
            if (Transform(mob).MapUid == xform.MapUid && Looks(mob, at, most) && CanLook(mob)
                && _examine.InRangeUnOccluded(mob, thing, most * 1.5f))
                return true;
        }

        return false;
    }

    /// <summary>Whether somebody has eyes that count: a visitor's, open, and not lying on the floor.</summary>
    public bool CanLook(EntityUid mob)
    {
        return !HasComp<GhostComponent>(mob) && _mobs.IsAlive(mob) && !_standing.IsDown(mob) && !HasComp<SleepingComponent>(mob)
               && !_sight.IsShut(mob) && CompOrNull<BlindableComponent>(mob)?.IsBlind != true && !_world.Belongs(mob);
    }

    private bool Looks(EntityUid mob, Vector2 at, int most)
    {
        var off = at - _transform.GetWorldPosition(mob);
        // As it lies on their screen, which they can turn.
        var seen = TryComp<InputMoverComponent>(mob, out var mover) ? (-mover.RelativeRotation).RotateVec(off) : off;
        if (MathF.Abs(seen.X) > Math.Min(most, Across) + 0.5f || MathF.Abs(seen.Y) > Math.Min(most, Down) + 0.5f)
            return false;

        var distance = off.Length();
        return distance < 0.8f || Vector2.Dot(off / distance, _transform.GetWorldRotation(mob).ToWorldVec()) >= Quarter;
    }
}
