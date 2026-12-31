using System.Linq;
using Content.Server._WG.Augments;
using Content.Server._WG.Cathedral.Chapels;
using Content.Server._WG.Cathedral.Prisoners;
using Content.Server._WG.Cathedral.Relics;
using Content.Server._WG.Wolfmed.Life;
using Content.Shared.Body.Components;
using Content.Shared.Body.Organ;
using Content.Shared.Body.Part;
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
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Lattice;

/// <summary>Dead Choir members get up after a minute, hurt, or whole on the Shard. Losing the head, the body or the song stops it.</summary>
public sealed partial class WGChoirSystem
{
    [Dependency] private DamageableSystem _damageable = default!;
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private WolfmedLifeSystem _life = default!;
    [Dependency] private WolfmedSpawnInjurySystem _injuries = default!;

    private const string UnrevivableReason = "wg-choir-unrevivable";

    /// <summary>How long a dead member lies before the song gets them up.</summary>
    public static readonly TimeSpan RiseAfter = TimeSpan.FromSeconds(60);

    /// <summary>How long before rising the body stirs, for anyone near to see.</summary>
    private static readonly TimeSpan StirBefore = TimeSpan.FromSeconds(15);

    /// <summary>How often the song tries again for a body with nobody to come back to it.</summary>
    private static readonly TimeSpan RiseRetry = TimeSpan.FromSeconds(5);

    /// <summary>How hurt a body with wounds rises, as a share of its Dead threshold. At 1 the injuries would kill it again.</summary>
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

    /// <summary>Whether a dead member can't get up: no head or brain left on the body, or it is kept, under the Shroud, in a turned cell or on a turned bier.</summary>
    public bool StaysDead(EntityUid uid)
    {
        return HasComp<WGShroudedComponent>(uid) || HasComp<WGCathedralPrisonerComponent>(uid) || HasComp<WGKeptDeadComponent>(uid)
               || _life.OwnsDeath(uid) && (!_life.HasBrain(uid) || LostHead(uid));
    }

    /// <summary>Whether a dead member's player is online, and could still be raised in their own body or be asked back to it.</summary>
    public bool MayRise(EntityUid uid)
    {
        return !TerminatingOrDeleted(uid) && TryComp<WGChoirMemberComponent>(uid, out var member) && _mobState.IsDead(uid) && !member.Asked && !StaysDead(uid)
               && _rising.FindMind(uid) is { } mindId && TryComp<MindComponent>(mindId, out var mind) && _player.TryGetSessionById(mind.UserId, out _);
    }

    /// <summary>Whether a body that is made with a head has none on it.</summary>
    private bool LostHead(EntityUid uid)
    {
        var place = false;
        foreach (var (_, part) in _body.GetBodyChildren(uid))
        {
            if (part.PartType == BodyPartType.Head)
                return false;

            place |= part.Children.Values.Any(slot => slot.Type == BodyPartType.Head);
        }

        return place;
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
                || !_mobState.IsDead(body))
                return;

            // They said yes while something keeps them down. They are asked again once it doesn't.
            if (StaysDead(body) || member.NextRise > _timing.CurTime + RiseRetry)
            {
                member.Asked = false;
                return;
            }

            if (!TryComp<MindComponent>(mindId, out var mind)
                || mind.UserId != session.UserId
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

    /// <summary>Heals a member fully. Loose body parts and handcuffs are left alone, and revives are switched off until they leave the Choir.</summary>
    private void Mend(Entity<WGChoirMemberComponent> ent)
    {
        ent.Comp.AllowRevivesBefore ??= CompOrNull<MobThresholdsComponent>(ent)?.AllowRevives;
        MakeWhole(ent);
    }

    /// <summary>
    /// Heals a body fully, and takes away the organs that were cut out of it: it grows new ones, and the old would sell.
    /// Only those it was born with, never an implant somebody has bought.
    /// </summary>
    public void MakeWhole(EntityUid mob)
    {
        RaiseLocalEvent(mob, new RejuvenateEvent { WGCleanupLooseParts = false, WGFreeCuffs = false });
        if (CompOrNull<BodyComponent>(mob)?.Prototype is not { } kind || !_proto.TryIndex(kind, out var body))
            return;

        var born = body.Slots.Values.SelectMany(slot => slot.Organs.Values).ToHashSet();
        var organs = AllEntityQuery<OrganComponent>();
        while (organs.MoveNext(out var uid, out var organ))
        {
            if (organ.OriginalBody == mob && organ.Body == null && MetaData(uid).EntityPrototype is { } proto && born.Contains(proto.ID) && !HasComp<WGAugmentPaidComponent>(uid))
                QueueDel(uid);
        }
    }

    /// <summary>Nothing but the song brings a member back. Whoever couldn't be revived before keeps their own reason.</summary>
    private void MarkUnrevivable(EntityUid mob)
    {
        if (EnsureComp<UnrevivableComponent>(mob, out var unrevivable))
            return;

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
