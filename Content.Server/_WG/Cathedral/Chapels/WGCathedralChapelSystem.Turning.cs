using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.Procession;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.World;
using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Popups;

namespace Content.Server._WG.Cathedral.Chapels;

/// <summary>A chapel is turned by a hand on its altar while the Sultan's hymn is heard there, and taken back by one of the Choir's.</summary>
public sealed partial class WGCathedralChapelSystem
{
    /// <summary>Stretches of time a hand has to lie there for, and how long each is.</summary>
    private const int Stretches = 3;
    private static readonly TimeSpan Stretch = TimeSpan.FromSeconds(15);

    /// <summary>Times a chapel goes under turned: with the rise it was turned in, and with the next.</summary>
    private const int TurnsLast = 2;

    [Dependency] private SharedDoAfterSystem _doAfters = default!;
    [Dependency] private WGCathedralProcessionSystem _procession = default!;

    private void InitializeTurning()
    {
        SubscribeLocalEvent<WGChapelAltarComponent, InteractHandEvent>(OnAltarHand);
        SubscribeLocalEvent<WGChapelAltarComponent, WGAltarHandDoAfterEvent>(OnAltarHeld);
        SubscribeLocalEvent<WGChapelAltarComponent, ExaminedEvent>(OnAltarExamined);
    }

    private void FindAltar(Entity<WGCathedralLandComponent> ground, WGCathedralChapel chapel)
    {
        foreach (var place in Places(ground.Comp, chapel.Kind, WGCathedralPostKind.Altar))
        {
            if (place.Entity is { } uid && TryComp<WGChapelAltarComponent>(uid, out var altar))
                altar.Kind = chapel.Kind;
        }

        Shine(ground, chapel);
    }

    /// <summary>Lights a chapel's altar for whoever has it; nobody, once it is broken.</summary>
    private void Shine(Entity<WGCathedralLandComponent> ground, WGCathedralChapel chapel)
    {
        foreach (var place in Places(ground.Comp, chapel.Kind, WGCathedralPostKind.Altar))
        {
            if (place.Entity is not { } uid || TerminatingOrDeleted(uid) || !TryComp<WGChapelAltarComponent>(uid, out var altar))
                continue;

            _lights.SetEnabled(uid, chapel.State != WGChapelState.Broken);
            _lights.SetColor(uid, chapel.State == WGChapelState.Turned ? altar.Ours : altar.Theirs);
        }
    }

    private void OnAltarHand(Entity<WGChapelAltarComponent> ent, ref InteractHandEvent args)
    {
        if (args.Handled || !TryGet(ent.Comp.Kind, out _, out var chapel))
            return;

        args.Handled = true;
        if (Refuses(ent, chapel, args.User) is { } why)
        {
            _popup.PopupEntity(Loc.GetString(why), ent, args.User);
            return;
        }

        if (_doAfters.IsRunning(chapel.Hand))
        {
            _popup.PopupEntity(Loc.GetString("wg-cathedral-altar-busy"), ent, args.User);
            return;
        }

        var hold = new DoAfterArgs(EntityManager, args.User, Stretch, new WGAltarHandDoAfterEvent(), ent, ent)
        {
            BreakOnMove = true,
            BreakOnDamage = true,
            NeedHand = true,
            DistanceThreshold = 2f,
        };
        if (_doAfters.TryStartDoAfter(hold, out chapel.Hand))
            _popup.PopupEntity(Loc.GetString("wg-cathedral-altar-hand"), ent, args.User);
    }

    /// <summary>Why a hand on the altar does nothing, or null if it does.</summary>
    private string? Refuses(Entity<WGChapelAltarComponent> ent, WGCathedralChapel chapel, EntityUid user)
    {
        if (chapel.State == WGChapelState.Broken)
            return "wg-cathedral-altar-broken";

        if (_world.IsChoir(user))
            return chapel.State == WGChapelState.Turned ? null : "wg-cathedral-altar-kept";

        if (chapel.State == WGChapelState.Turned)
            return "wg-cathedral-altar-turned-already";

        return _procession.Covers(ent) ? null : "wg-cathedral-altar-cold";
    }

    private void OnAltarHeld(Entity<WGChapelAltarComponent> ent, ref WGAltarHandDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled || !TryGet(ent.Comp.Kind, out var ground, out var chapel) || Refuses(ent, chapel, args.User) != null)
            return;

        args.Handled = true;
        if (++chapel.Hands < Stretches)
        {
            _popup.PopupEntity(Loc.GetString("wg-cathedral-altar-warms", ("count", chapel.Hands)), ent, args.User);
            args.Repeat = true;
            return;
        }

        var turns = chapel.State != WGChapelState.Turned;
        if (turns)
            TurnFor(chapel.Kind, args.User);
        else
        {
            chapel.TurnedFor = 0;
            Log.Info($"{ToPrettyString(args.User)} took back the {chapel.Kind}.");
            Change(ground, chapel, WGChapelState.Stands);
        }

        _popup.PopupEntity(Loc.GetString(turns ? "wg-cathedral-altar-turned" : "wg-cathedral-altar-back"), ent, PopupType.Medium);
    }

    /// <summary>Turns a standing chapel to the visitors' side.</summary>
    public void TurnFor(WGCathedralChapelKind kind, EntityUid by)
    {
        if (!TryGet(kind, out var ground, out var chapel) || chapel.State != WGChapelState.Stands)
            return;

        (chapel.TurnedFor, chapel.TurnedBy) = (TurnsLast, by);
        Log.Info($"{ToPrettyString(by)} turned the {kind}.");
        Change(ground, chapel, WGChapelState.Turned);
    }

    private void OnAltarExamined(Entity<WGChapelAltarComponent> ent, ref ExaminedEvent args)
    {
        if (!TryGet(ent.Comp.Kind, out _, out var chapel))
            return;

        args.PushMarkup(Loc.GetString(chapel.State switch
        {
            WGChapelState.Broken => "wg-cathedral-altar-examine-broken",
            WGChapelState.Turned => "wg-cathedral-altar-examine-turned",
            _ => "wg-cathedral-altar-examine-stands",
        }));
    }
}
