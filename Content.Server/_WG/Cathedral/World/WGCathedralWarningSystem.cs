using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Chapels;
using Content.Server._WG.PlanetComms;
using Content.Server._WG.ReaverCampaign.Systems;
using Content.Server.Chat.Systems;
using Content.Server.GameTicking;
using Content.Shared.Station.Components;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.World;
using Content.Shared.Humanoid;
using Content.Shared.Interaction.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.World;

/// <summary>Warns the sector: bells before a rising, notices, and the time left for whoever is on the Shard.</summary>
public sealed partial class WGCathedralWarningSystem : EntitySystem
{
    private static readonly Color Notice = Color.FromHex("#C9A15A");
    private static readonly SoundSpecifier Bell = new SoundPathSpecifier("/Audio/_WG/Cathedral/Shard/toll.ogg");

    /// <summary>The sound the Monolith makes when it sees, whole and unchanged: this is a piece of it.</summary>
    private static readonly SoundSpecifier Arrives = new SoundPathSpecifier("/Audio/_WG/Fragments/seeing.ogg");
    private static readonly SoundSpecifier Leaves = new SoundPathSpecifier("/Audio/_WG/Cathedral/Shard/sinks.ogg");
    private static readonly SoundSpecifier Knell = new SoundPathSpecifier("/Audio/_WG/Cathedral/Shard/knell.ogg");

    [Dependency] private ChatSystem _chat = default!;
    [Dependency] private GameTicker _ticker = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private MobStateSystem _mobs = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private WGCathedralWorldSystem _worlds = default!;
    [Dependency] private WGPlanetCommsSystem _comms = default!;

    /// <summary>The sinking whose last breath has been told already.</summary>
    private TimeSpan _knelled;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGCathedralPhaseEvent>(OnPhase);
        SubscribeLocalEvent<WGCathedralBellEvent>(OnBell);
        SubscribeLocalEvent<WGCathedralStillEvent>(OnStill);
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        if (!_worlds.TryGetWorld(out var world) || world.Value.Comp is not { Phase: WGCathedralPhase.Sinking } comp
            || _knelled == comp.Sinks || _timing.CurTime < comp.Sinks - TimeSpan.FromSeconds(WGCathedralBreath.Length))
            return;

        // The last breath: on the world itself the bell is struck on every beat until it goes.
        _knelled = comp.Sinks;
        _audio.PlayGlobal(Knell, Visitors(), true);
        TellVisitors("wg-cathedral-world-knell");
    }

    private void OnPhase(ref WGCathedralPhaseEvent args)
    {
        var world = args.World.Comp;
        switch (world.Phase)
        {
            case WGCathedralPhase.Tolling when world.Spot is { } spot:
                Tell("wg-cathedral-world-coming",
                    ("feast", _proto.TryIndex(world.Feast, out var feast) ? Loc.GetString(feast.Announce) : string.Empty),
                    ("distance", WGReaverCampaignSystem.Kilometres(Vector2.Zero, spot)),
                    ("bearing", WGReaverCampaignSystem.Bearing(Vector2.Zero, spot)),
                    ("stay", Minutes(world.Stay)));
                break;
            case WGCathedralPhase.Up when world.Spot is { } spot:
                Tell("wg-cathedral-world-up",
                    ("distance", WGReaverCampaignSystem.Kilometres(Vector2.Zero, spot)),
                    ("bearing", WGReaverCampaignSystem.Bearing(Vector2.Zero, spot)));
                _audio.PlayGlobal(Arrives, Everyone(), true, AudioParams.Default.WithVolume(-4f));
                break;
            case WGCathedralPhase.Sinking:
                Tell("wg-cathedral-world-sinks", ("minutes", Minutes(world.Sinks - _timing.CurTime)));
                break;
            case WGCathedralPhase.Under when args.From == WGCathedralPhase.Tolling:
                Tell("wg-cathedral-world-skipped");
                break;
            case WGCathedralPhase.Under:
                _audio.PlayGlobal(Leaves, Everyone(), true, AudioParams.Default.WithVolume(-6f));
                TellVisitors("wg-cathedral-world-gone");
                break;
        }
    }

    /// <summary>The last of its chapels is lost, and nothing is sung there any more.</summary>
    private void OnStill(ref WGCathedralStillEvent args)
    {
        if (args.Still && _worlds.TryGetWorld(out var world) && world.Value.Comp.Phase is WGCathedralPhase.Up or WGCathedralPhase.Sinking)
            Tell("wg-cathedral-world-quiet");
    }

    private void OnBell(ref WGCathedralBellEvent args)
    {
        var everyone = Everyone();
        _audio.PlayGlobal(Bell, everyone, true, AudioParams.Default.WithVolume(-3f));
        RaiseNetworkEvent(new WGCathedralTollEvent(), everyone);
        if (args.World.Comp.Spot is { } spot)
            TurnPets(args.World.Comp.Sector, spot, args.Bell);
    }

    /// <summary>Turns each station's pets toward the place, a quarter of the way a bell. A pet is any pettable creature that nobody plays.</summary>
    private void TurnPets(EntityUid sector, Vector2 spot, int bell)
    {
        var left = Math.Max(1, 5 - bell);
        var pets = EntityQueryEnumerator<InteractionPopupComponent, TransformComponent>();
        while (pets.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.MapUid != sector || !HasComp<StationMemberComponent>(xform.GridUid) || HasComp<ActorComponent>(uid)
                || HasComp<HumanoidAppearanceComponent>(uid) || !_mobs.IsAlive(uid))
                continue;

            var toward = (spot - _transform.GetWorldPosition(xform)).ToWorldAngle();
            var facing = _transform.GetWorldRotation(xform);
            _transform.SetWorldRotation(uid, facing + Angle.ShortestDistance(facing, toward) / left);
        }
    }

    /// <summary>Tells the sector, and straight to those on the world: there is no transceiver on it.</summary>
    private void Tell(string key, params (string, object)[] args)
    {
        var (text, sender) = (Loc.GetString(key, args), Loc.GetString("wg-cathedral-world-sender"));
        var cut = Filter.Empty().AddPlayers(_worlds.Visitors().Where(visitor => !_comms.CanReach(null, visitor.Mob)).Select(visitor => visitor.Session));
        _chat.DispatchGlobalAnnouncement(text, sender, colorOverride: Notice);
        if (cut.Count > 0)
            _comms.Ungated(() => _chat.DispatchFilteredAnnouncement(cut, text, sender: sender, colorOverride: Notice));
    }

    /// <summary>Tells everyone on the world something, wherever on it they are.</summary>
    private void TellVisitors(string key)
    {
        var text = Loc.GetString(key);
        foreach (var (_, mob) in _worlds.Visitors())
        {
            _popup.PopupEntity(text, mob, mob, PopupType.LargeCaution);
        }
    }

    private Filter Visitors()
    {
        return Filter.Empty().AddPlayers(_worlds.Visitors().Select(visitor => visitor.Session));
    }

    private Filter Everyone()
    {
        return Filter.Empty().AddWhere(_ticker.UserHasJoinedGame);
    }

    private static int Minutes(TimeSpan time)
    {
        return Math.Max(1, (int) Math.Round(time.TotalMinutes));
    }
}
