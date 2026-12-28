using Content.Server._WG.Cathedral.Prisoners;
using Content.Server._WG.Cathedral.Relics;
using Content.Server._WG.Wolfmed.Life;
using Content.Shared._Onyx.Wounds;
using Content.Shared._WG.Lattice;
using Content.Shared._WG.Wolfmed.Life;
using Content.Shared.Damage;
using Content.Shared.Database;
using Content.Shared.FixedPoint;
using Content.Shared.Ghost;
using Content.Shared.Mind;
using Content.Shared.Mobs.Components;
using Content.Shared.Popups;
using Content.Shared.Rejuvenate;
using Content.Shared.Traits.Assorted;
using Robust.Shared.Player;

namespace Content.Server._WG.Lattice;

/// <summary>
/// The song keeps its dead. A member's body gets up again after a minute: badly hurt, or whole on the Choir's own
/// world. Taking the head, destroying the body or cutting the song out stops it.
/// </summary>
public sealed partial class WGChoirSystem
{
    [Dependency] private DamageableSystem _damageable = default!;
    [Dependency] private WolfmedLifeSystem _life = default!;
    [Dependency] private WolfmedSpawnInjurySystem _injuries = default!;

    private const string UnrevivableReason = "wg-choir-unrevivable";

    /// <summary>How long a dead member lies before the song gets them up.</summary>
    public static readonly TimeSpan RiseAfter = TimeSpan.FromSeconds(60);

    /// <summary>How long before rising the body stirs, for anyone near to see.</summary>
    private static readonly TimeSpan StirBefore = TimeSpan.FromSeconds(15);

    /// <summary>How often the song tries again for a body with nobody to come back to it.</summary>
    private static readonly TimeSpan RiseRetry = TimeSpan.FromSeconds(5);

    /// <summary>
    /// How hurt a body with wounds rises, as a share of its Dead threshold. At 1 the injuries would kill it again.
    /// </summary>
    private const float RiseInjury = 0.95f;

    /// <summary>How hurt anything else rises, as a share of the damage that would put it down.</summary>
    private const float RiseInjuryPlain = 0.9f;

    /// <summary>What they rise hurt with, and how much of it is each.</summary>
    private static readonly (string Type, float Share)[] RiseInjuries =
    [
        ("Blunt", 0.3f),
        ("Slash", 0.2f),
        ("Bloodloss", 0.5f),
    ];

    private readonly List<Entity<WGChoirMemberComponent>> _fallen = new();

    /// <summary>Whether something stands on the Choir's own world.</summary>
    public bool AtHome(EntityUid uid)
    {
        return HasComp<WGChoirHomeComponent>(Transform(uid).MapUid);
    }

    /// <summary>
    /// Whether a dead member is past the song's reach: there is no brain left in the body to sing to, or they are locked in
    /// a cell of the Shard's that has been turned against them.
    /// </summary>
    public bool StaysDead(EntityUid uid)
    {
        return HasComp<WGShroudedComponent>(uid) || HasComp<WGCathedralPrisonerComponent>(uid) || _life.OwnsDeath(uid) && !_life.HasBrain(uid);
    }

    /// <summary>Keeps a dead member down: their time starts again from now.</summary>
    public void HoldDown(Entity<WGChoirMemberComponent> ent)
    {
        ent.Comp.NextRise = _timing.CurTime + RiseAfter;
        ent.Comp.Stirred = false;
    }

    /// <summary>Counts each dead member's time down, stirs the body, and raises it.</summary>
    private void UpdateFallen(TimeSpan now)
    {
        _fallen.Clear();
        var members = EntityQueryEnumerator<WGChoirMemberComponent>();
        while (members.MoveNext(out var uid, out var member))
        {
            if (!_mobState.IsDead(uid))
            {
                member.DiedAt = null;
                continue;
            }

            if (member.DiedAt == null)
            {
                member.DiedAt = now;
                member.NextRise = now + RiseAfter;
                member.Stirred = false;
                member.Asked = false;
            }

            if (now >= member.NextRise || !member.Stirred && now >= member.NextRise - StirBefore)
                _fallen.Add((uid, member));
        }

        // Raising one changes its components, so it waits until the query is done.
        foreach (var ent in _fallen)
        {
            if (now >= ent.Comp.NextRise)
                TryRise(ent, now);
            else
                Stir(ent);
        }
    }

    private void Stir(Entity<WGChoirMemberComponent> ent)
    {
        ent.Comp.Stirred = true;
        if (!StaysDead(ent) && _rising.FindMind(ent) != null)
            _popup.PopupEntity(Loc.GetString("wg-choir-stir", ("body", ent.Owner)), ent, PopupType.MediumCaution);
    }

    /// <summary>Raises a member whose player is still in the body, and asks one who has left it as a ghost.</summary>
    private void TryRise(Entity<WGChoirMemberComponent> ent, TimeSpan now)
    {
        ent.Comp.NextRise = now + RiseRetry;
        if (StaysDead(ent)
            || _rising.FindMind(ent) is not { } mindId
            || !TryComp<MindComponent>(mindId, out var mind)
            || !_player.TryGetSessionById(mind.UserId, out var session))
            return;

        if (mind.CurrentEntity == ent.Owner)
        {
            Rise(ent);
            return;
        }

        if (ent.Comp.Asked)
            return;

        ent.Comp.Asked = true;
        AskBack(ent, mindId, session);
    }

    /// <summary>Asks a ghost whether they go back to their body. A no, or no answer, leaves it dead.</summary>
    private void AskBack(EntityUid body, EntityUid mindId, ICommonSession session)
    {
        _eui.OpenEui(new WolfmedChoiceEui(new WolfmedChoiceEuiState(
            Loc.GetString("wg-choir-rise-title"),
            Loc.GetString("wg-choir-rise-text"),
            Loc.GetString("wg-choir-rise-accept"),
            Loc.GetString("wg-choir-rise-deny")), accepted =>
        {
            if (!accepted
                || TerminatingOrDeleted(body)
                || !TryComp<WGChoirMemberComponent>(body, out var member)
                || !_mobState.IsDead(body)
                || StaysDead(body)
                || member.NextRise > _timing.CurTime + RiseRetry
                || !TryComp<MindComponent>(mindId, out var mind)
                || mind.OwnedEntity is { } owned && owned != body && !HasComp<GhostComponent>(owned))
                return;

            if (mind.OwnedEntity == body)
                _mind.UnVisit(mindId, mind);
            else
                _mind.TransferTo(mindId, body, mind: mind);

            Rise((body, member));
        }), session);
    }

    /// <summary>Gets a dead member up: whole at home, badly hurt anywhere else.</summary>
    public void Rise(Entity<WGChoirMemberComponent> ent)
    {
        var home = AtHome(ent);
        Mend(ent);
        MarkUnrevivable(ent);
        if (!home)
            Injure(ent);

        ent.Comp.DiedAt = null;
        _popup.PopupEntity(Loc.GetString("wg-choir-rise-others", ("body", ent.Owner)), ent, Filter.PvsExcept(ent), true, PopupType.LargeCaution);
        _popup.PopupEntity(Loc.GetString(home ? "wg-choir-rise-self-home" : "wg-choir-rise-self"), ent, ent, PopupType.LargeCaution);
        _adminLog.Add(LogType.Action, LogImpact.High, $"{ToPrettyString(ent):player} was raised by the Choir's song{(home ? " on its own world" : "")}");
    }

    /// <summary>
    /// Heals a member outright. The heal leaves loose body parts alone, which may be anyone's, leaves handcuffs on, and
    /// switches revives off, which is put back when they leave the Choir.
    /// </summary>
    private void Mend(Entity<WGChoirMemberComponent> ent)
    {
        ent.Comp.AllowRevivesBefore ??= CompOrNull<MobThresholdsComponent>(ent)?.AllowRevives;
        RaiseLocalEvent(ent, new RejuvenateEvent { WGCleanupLooseParts = false, WGFreeCuffs = false });
    }

    /// <summary>Nothing but the song brings a member back.</summary>
    private void MarkUnrevivable(EntityUid mob)
    {
        var unrevivable = EnsureComp<UnrevivableComponent>(mob);
        unrevivable.ReasonMessage = UnrevivableReason;
        Dirty(mob, unrevivable);
    }

    /// <summary>Lays on what the song doesn't mend away from home.</summary>
    private void Injure(EntityUid mob)
    {
        var wounds = HasComp<WoundHostComponent>(mob);
        FixedPoint2? limit;
        if (wounds
                ? !_thresholds.TryGetDeadThreshold(mob, out limit)
                : !_thresholds.TryGetIncapThreshold(mob, out limit))
            return;

        var total = limit.Value.Float() * (wounds ? RiseInjury : RiseInjuryPlain);
        var damage = new DamageSpecifier();
        foreach (var (type, share) in RiseInjuries)
        {
            damage.DamageDict[type] = FixedPoint2.New(total * share);
        }

        if (!_injuries.Defer(mob, damage))
            _damageable.TryChangeDamage(mob, damage, ignoreResistances: true, interruptsDoAfters: false);
    }
}
