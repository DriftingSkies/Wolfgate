using System.Linq;
using Content.Server._WG.Cathedral.World;
using Content.Server._WG.Shipyard;
using Content.Server.Chat.Systems;
using Content.Server.Popups;
using Content.Shared._Mono.Ships.Components;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared.Chat;
using Content.Shared.GameTicking;
using Content.Shared.Interaction;
using Content.Shared.Mind.Components;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Rooms;

/// <summary>A ship on a chain in the Chapel of Ships, for a crew who were lost this round.</summary>
[RegisterComponent, Access(typeof(WGCathedralShipLogSystem), Other = AccessPermissions.ReadExecute)]
public sealed partial class WGCathedralShipModelComponent : Component
{
    /// <summary>Which of the lost she is, the newest first.</summary>
    [ViewVariables]
    public int Number = -1;

    /// <summary>What is left to be said, and when the next of it is.</summary>
    [ViewVariables]
    public readonly Queue<string> Says = new();

    [ViewVariables]
    public TimeSpan Next;
}

/// <summary>What was said last aboard a ship of this round, and what became of her.</summary>
public sealed class WGLostShip
{
    public required string Name;
    public required ProtoId<VesselPrototype> Hull;
    public readonly List<(string Who, string Line)> First = new(), Last = new();

    /// <summary>Players who died aboard, and haven't been brought back since.</summary>
    public readonly HashSet<EntityUid> Dead = new();

    /// <summary>Since when there has been nobody alive aboard.</summary>
    public TimeSpan? Empty;

    /// <summary>When she was given up for lost. Nothing is added to it after that.</summary>
    public TimeSpan? Lost;

    /// <summary>The hull, if she stood on the Shard with nobody aboard as it sank. Whoever puts her together takes this one.</summary>
    public EntityUid? Left;
}

/// <summary>
/// Keeps the last things that were said aboard every ship. Once her crew are dead and she is gone or empty she hangs in the
/// Chapel of Ships, and whoever lays a hand on her hears them.
/// </summary>
public sealed partial class WGCathedralShipLogSystem : EntitySystem
{
    /// <summary>Lines that are kept of each ship, from the beginning and from the end, and letters of each.</summary>
    private const int FirstLines = 5, LastLines = 10, Longest = 120;

    private static readonly TimeSpan Every = TimeSpan.FromSeconds(1), Between = TimeSpan.FromSeconds(2.5), EmptyFor = TimeSpan.FromMinutes(5);

    [Dependency] private ChatSystem _chat = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private MobStateSystem _mobs = default!;
    [Dependency] private PopupSystem _popup = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;

    private readonly Dictionary<EntityUid, WGLostShip> _ships = new();
    private readonly HashSet<EntityUid> _crewed = new();
    private TimeSpan _next;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<EntitySpokeEvent>(OnSpoke);
        SubscribeLocalEvent<MobStateChangedEvent>(OnMobState);
        SubscribeLocalEvent<VesselComponent, EntityTerminatingEvent>(OnShipGone);
        SubscribeLocalEvent<ShipSoldEvent>(OnSold);
        SubscribeLocalEvent<WGCathedralShipModelComponent, InteractHandEvent>(OnTouched);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(_ => _ships.Clear());
    }

    /// <summary>The ships that were lost this round, the newest first.</summary>
    public List<WGLostShip> Lost()
    {
        return _ships.Values.Where(ship => ship.Lost != null).OrderByDescending(ship => ship.Lost).ToList();
    }

    /// <summary>Gives a ship up for lost because she was left on the Shard. False if she is no ship that anybody could build again.</summary>
    public bool LeaveBehind(EntityUid grid)
    {
        if (!TryComp<VesselComponent>(grid, out var vessel))
            return false;

        if (!_ships.TryGetValue(grid, out var ship))
            _ships[grid] = ship = new WGLostShip { Name = Name(grid), Hull = vessel.VesselId };
        if (ship.Left != null)
            return false;

        ship.Lost ??= _timing.CurTime;
        ship.Left = grid;
        return true;
    }

    /// <summary>One that was left behind has been taken apart to be put together elsewhere. Not if there is anybody aboard, dead or alive.</summary>
    public void TakeApart(WGLostShip ship)
    {
        if (ship.Left is not { } grid || TerminatingOrDeleted(grid) || !_world.OnWorld(Transform(grid).MapUid))
            return;

        var minds = EntityQueryEnumerator<MindContainerComponent, TransformComponent>();
        while (minds.MoveNext(out _, out var mind, out var xform))
        {
            if (mind.HasMind && xform.GridUid == grid)
                return;
        }

        QueueDel(grid);
    }

    private WGLostShip? ShipOf(EntityUid mob, bool make)
    {
        if (Transform(mob).GridUid is not { } grid || !TryComp<VesselComponent>(grid, out var vessel))
            return null;

        if (!_ships.TryGetValue(grid, out var ship) && make)
            _ships[grid] = ship = new WGLostShip { Name = Name(grid), Hull = vessel.VesselId };
        return ship?.Lost == null ? ship : null;
    }

    private void OnSpoke(EntitySpokeEvent args)
    {
        if (args.IsWhisper || args.Channel != null || !HasComp<ActorComponent>(args.Source) || string.IsNullOrWhiteSpace(args.Message) || ShipOf(args.Source, true) is not { } ship)
            return;

        var line = (Name(args.Source), args.Message.Length > Longest ? args.Message[..Longest] : args.Message);
        if (ship.First.Count < FirstLines)
            ship.First.Add(line);
        ship.Last.Add(line);
        if (ship.Last.Count > LastLines)
            ship.Last.RemoveAt(0);
    }

    private void OnMobState(MobStateChangedEvent args)
    {
        if (args.NewMobState == MobState.Dead)
        {
            if (HasComp<ActorComponent>(args.Target))
                ShipOf(args.Target, false)?.Dead.Add(args.Target);
            return;
        }

        if (args.OldMobState != MobState.Dead)
            return;

        foreach (var ship in _ships.Values)
        {
            ship.Dead.Remove(args.Target);
        }
    }

    /// <summary>One that is sold is gone, and not lost.</summary>
    private void OnSold(ref ShipSoldEvent args)
    {
        if (_ships.TryGetValue(args.Shuttle, out var ship) && ship.Lost == null)
            _ships.Remove(args.Shuttle);
    }

    private void OnShipGone(Entity<VesselComponent> ent, ref EntityTerminatingEvent args)
    {
        if (_ships.TryGetValue(ent, out var ship) && ship is { Dead.Count: > 0, Lost: null, Last.Count: > 0 })
            ship.Lost = _timing.CurTime;
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;
        var models = EntityQueryEnumerator<WGCathedralShipModelComponent>();
        while (models.MoveNext(out var uid, out var model))
        {
            if (model.Says.Count == 0 || now < model.Next)
                continue;

            model.Next = now + Between;
            _chat.TrySendInGameICMessage(uid, model.Says.Dequeue(), InGameICChatType.Whisper, false, ignoreActionBlocker: true);
        }

        if (now < _next)
            return;

        _next = now + Every;
        if (_ships.Values.All(ship => ship.Dead.Count == 0 || ship.Lost != null))
            return;

        _crewed.Clear();
        var players = EntityQueryEnumerator<ActorComponent, TransformComponent>();
        while (players.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.GridUid is { } grid && _mobs.IsAlive(uid))
                _crewed.Add(grid);
        }

        foreach (var (grid, ship) in _ships)
        {
            if (ship.Dead.Count == 0 || ship.Lost != null || ship.Last.Count == 0)
                continue;

            if (_crewed.Contains(grid))
                ship.Empty = null;
            else if (now - (ship.Empty ??= now) >= EmptyFor)
                ship.Lost = now;
        }
    }

    private void OnTouched(Entity<WGCathedralShipModelComponent> ent, ref InteractHandEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = true;
        if (ent.Comp.Says.Count > 0)
            return;

        var lost = Lost();
        if (Number(ent) is var number && number >= lost.Count)
        {
            _popup.PopupEntity(Loc.GetString("wg-cathedral-ship-blank"), ent, args.User);
            return;
        }

        var ship = lost[number];
        _popup.PopupEntity(Loc.GetString("wg-cathedral-ship-name", ("ship", ship.Name)), ent, args.User);
        ent.Comp.Next = _timing.CurTime + TimeSpan.FromSeconds(1);
        foreach (var (who, line) in ship.Last)
        {
            ent.Comp.Says.Enqueue(Loc.GetString("wg-cathedral-ship-line", ("name", who), ("line", line)));
        }
    }

    /// <summary>Which of the lost a model is: they are counted as they are first touched, so that no two are the same.</summary>
    private int Number(Entity<WGCathedralShipModelComponent> ent)
    {
        if (ent.Comp.Number >= 0)
            return ent.Comp.Number;

        var most = -1;
        var models = EntityQueryEnumerator<WGCathedralShipModelComponent>();
        while (models.MoveNext(out _, out var other))
        {
            most = Math.Max(most, other.Number);
        }

        return ent.Comp.Number = most + 1;
    }
}
