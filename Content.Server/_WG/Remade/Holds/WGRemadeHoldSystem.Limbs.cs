using System.Linq;
using Content.Server._WG.Remade.Abilities;
using Content.Server._WG.Remade.Conversion;
using Content.Shared._WG.Wolfmed.Wounds;
using Content.Shared.Body.Components;
using Content.Shared.Mobs.Components;
using Robust.Shared.Random;

namespace Content.Server._WG.Remade.Holds;

/// <summary>
/// The limb toll: the Remade take a couple of limbs off someone and no more, however long they are at them. It counts
/// what the swarm tears off, what a maw eats and what their blows sever through Wolfmed, and past the limit it refuses
/// the next. A blast still takes what it takes.
/// </summary>
public sealed partial class WGRemadeHoldSystem
{
    /// <summary>A limb severed this long after a Remade's blow is the Remade's doing.</summary>
    private static readonly TimeSpan StruckWindow = TimeSpan.FromSeconds(2);

    /// <summary>Someone struck who has lost nothing is forgotten after this.</summary>
    private static readonly TimeSpan UnhurtMemory = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan PruneRate = TimeSpan.FromSeconds(5);

    private TimeSpan _nextPrune;

    private void InitializeLimbs()
    {
        SubscribeLocalEvent<WGRemadeMauledComponent, WolfmedSeverAttemptEvent>(OnSeverAttempt);
        SubscribeLocalEvent<WolfmedPartDamageEvent>(OnPartDamage);
        SubscribeLocalEvent<WolfmedPartAmputatedEvent>(OnAmputated);
    }

    /// <summary>
    /// A Remade, or a growth of theirs, is hurting someone: a limb that comes off in the next moment is counted against
    /// what they may take, and refused past it. <paramref name="feeder"/> sets the numbers when it is one.
    /// </summary>
    public void Struck(EntityUid victim, EntityUid? feeder)
    {
        if (TerminatingOrDeleted(victim)
            || !HasComp<BodyComponent>(victim)
            || !HasComp<MobStateComponent>(victim)
            || HasComp<WGRemadeComponent>(victim)
            || HasComp<WGRemadeAbilitiesComponent>(victim))
        {
            return;
        }

        var now = _timing.CurTime;
        var mauled = EnsureComp<WGRemadeMauledComponent>(victim);
        mauled.StruckUntil = now + StruckWindow;
        if (TryComp<WGRemadeFeederComponent>(feeder, out var comp))
        {
            mauled.MaxLimbs = comp.MaxLimbs;
            mauled.Memory = comp.LimbMemory;
        }

        if (mauled.Limbs == 0)
            mauled.ForgetAt = now + UnhurtMemory;
    }

    /// <summary>Whether the Remade may take another limb off them.</summary>
    public bool MayTakeLimb(EntityUid victim)
    {
        return !TryComp<WGRemadeMauledComponent>(victim, out var mauled)
            || mauled.Limbs < mauled.MaxLimbs
            || _timing.CurTime >= mauled.ForgetAt;
    }

    /// <summary>
    /// Takes a limb off someone if the Remade may still have one of theirs, and counts it. Returns the limb, detached.
    /// It leaves the last arm and the last leg while there is anything else to take.
    /// </summary>
    public EntityUid? TakeLimb(EntityUid victim)
    {
        if (!MayTakeLimb(victim) || !TryComp<BodyComponent>(victim, out var body))
            return null;

        var limbs = _body.WgLimbs((victim, body))
            .Where(part => _wolfmedBody.MayDetach(part.Id))
            .ToList();

        if (limbs.Count == 0)
            return null;

        var paired = limbs
            .Where(part => limbs.Count(other => other.Component.PartType == part.Component.PartType) > 1)
            .ToList();
        var limb = _random.Pick(paired.Count > 0 ? paired : limbs).Id;
        if (!_wolfmedBody.TryDetachPart(limb))
            return null;

        CountLimb(victim);
        return limb;
    }

    private void CountLimb(EntityUid victim)
    {
        var now = _timing.CurTime;
        var mauled = EnsureComp<WGRemadeMauledComponent>(victim);
        if (now >= mauled.ForgetAt)
            mauled.Limbs = 0;

        mauled.Limbs++;
        mauled.ForgetAt = now + TimeSpan.FromSeconds(mauled.Memory);
    }

    /// <summary>A blow is about to sever a limb: not a Remade's, once they have had their share.</summary>
    private void OnSeverAttempt(Entity<WGRemadeMauledComponent> ent, ref WolfmedSeverAttemptEvent args)
    {
        if (args.Cancelled || args.IsExplosion || _timing.CurTime >= ent.Comp.StruckUntil)
            return;

        if (!MayTakeLimb(ent))
            args.Cancelled = true;
    }

    private void OnPartDamage(ref WolfmedPartDamageEvent args)
    {
        if (args.Origin is { } origin && HasComp<WGRemadeFeederComponent>(origin))
            Struck(args.Body, origin);
    }

    private void OnAmputated(ref WolfmedPartAmputatedEvent args)
    {
        if (TryComp<WGRemadeMauledComponent>(args.Body, out var mauled) && _timing.CurTime < mauled.StruckUntil)
            CountLimb(args.Body);
    }

    private void UpdateLimbs(TimeSpan now)
    {
        if (now < _nextPrune)
            return;

        _nextPrune = now + PruneRate;
        var query = EntityQueryEnumerator<WGRemadeMauledComponent>();
        while (query.MoveNext(out var uid, out var mauled))
        {
            if (now >= mauled.ForgetAt && now >= mauled.StruckUntil)
                RemCompDeferred<WGRemadeMauledComponent>(uid);
        }
    }
}
