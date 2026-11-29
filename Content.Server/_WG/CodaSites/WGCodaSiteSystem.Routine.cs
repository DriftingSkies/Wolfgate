using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using Content.Server.Shuttles.Components;
using Content.Shared.Buckle.Components;
using Content.Shared.Chat;
using Content.Shared.Damage;
using Content.Shared.Doors.Components;
using Content.Shared.IdentityManagement.Components;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Components;
using Content.Shared.Inventory;
using Content.Shared.Mobs.Systems;
using Content.Shared.Movement.Pulling.Components;
using Content.Shared.Movement.Pulling.Systems;
using Content.Shared.Physics;
using Content.Shared.SSDIndicator;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Random;

namespace Content.Server._WG.CodaSites;

/// <summary>
/// The sites' people going about their rounds (WGCodaRoutineComponent). Each walks from stop to stop over tiles it
/// may stand on, never a hull-edge tile, a docking airlock or anything solid; does and says something at each; greets
/// and answers visitors; and is put back at its post if it is ever off its grid, over space or lost.
/// </summary>
public sealed partial class WGCodaSiteSystem
{
    [Dependency] private RotateToFaceSystem _rotate = default!;
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private PullingSystem _pulling = default!;
    [Dependency] private MobStateSystem _mobState = default!;

    private static readonly Vector2i[] Cardinals = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
    private static readonly Regex NotLetters = new(@"[^\p{L}']+", RegexOptions.Compiled);

    /// <summary>How many tiles a search for a way may cover.</summary>
    private const int RouteCap = 500;

    /// <summary>How many stops in a row may be out of reach before it is put back at its post.</summary>
    private const int MaxLost = 3;

    private readonly Dictionary<string, List<string>> _lineKeys = new();
    private readonly HashSet<EntityUid> _walkers = new();
    private readonly List<(EntityUid Speaker, string Line, TimeSpan When, EntityUid? Towards)> _replies = new();

    private void ResetRoutines()
    {
        _walkers.Clear();
        _replies.Clear();
    }

    private void UpdateRoutines(TimeSpan now)
    {
        SayReplies(now);
        var query = EntityQueryEnumerator<WGCodaRoutineComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var routine, out var xform))
        {
            if (!Settle((uid, routine), xform, now) || !TryComp<MapGridComponent>(routine.Grid, out var gridComp))
                continue;

            if (!Leash((uid, routine), xform, gridComp) || Held(uid))
            {
                Halt((uid, routine));
                continue;
            }

            var visitor = NearestVisitor(xform, out var distance);
            if (visitor == null || distance > routine.Wake)
            {
                Halt((uid, routine));
                continue;
            }

            if (_walkers.Contains(uid))
            {
                // A door that never opened, or a way that closed behind it.
                if (now >= routine.WalkUntil)
                {
                    Halt((uid, routine));
                    routine.StayUntil = now + TimeSpan.FromSeconds(5);
                }
            }
            else if (now >= routine.StayUntil)
            {
                NextStop((uid, routine), xform, gridComp, now);
            }

            if (now >= routine.NextLine && distance <= routine.Range)
                Talk((uid, routine), xform, visitor.Value, now);
        }
    }

    /// <summary>Sets someone down on a tile they can stand on, the first time they are seen on a grid.</summary>
    private bool Settle(Entity<WGCodaRoutineComponent> ent, TransformComponent xform, TimeSpan now)
    {
        var routine = ent.Comp;
        if (routine.Settled)
            return true;

        if (xform.GridUid is not { } grid || xform.ParentUid != grid || !TryComp<MapGridComponent>(grid, out var gridComp))
            return false;

        var tile = _map.TileIndicesFor(grid, gridComp, xform.Coordinates);
        if (!TryFindStand(grid, gridComp, tile, 6, out var post))
            return false;

        // Mapped or spawned inside something solid: moved to the nearest clear floor.
        if (post != tile)
            _transform.SetCoordinates(ent, _map.GridTileToLocal(grid, gridComp, post));

        routine.Settled = true;
        routine.Grid = grid;
        routine.Post = post;
        routine.Safe = post;
        routine.StayUntil = now + TimeSpan.FromSeconds(_random.Next(4, 15));
        // They are who they are, whatever covers their face: a hood doesn't make the keeper a stranger.
        RemComp<IdentityComponent>(ent);
        // Nobody plays them, so the mark of a player who has dropped out doesn't belong over their heads.
        RemComp<SSDIndicatorComponent>(ent);
        if (routine.Keeps)
        {
            foreach (var item in _inventory.GetHandOrInventoryEntities(ent.Owner))
                EnsureComp<UnremoveableComponent>(item);
        }

        // What each stop stands beside is found once: the furniture doesn't move.
        foreach (var _ in routine.Stops)
            routine.Targets.Add(new List<EntityUid>());
        if (routine.Stops.All(s => s.At.Count == 0))
            return true;

        var centre = _map.GridTileToLocal(grid, gridComp, post).Position;
        var children = Transform(grid).ChildEnumerator;
        while (children.MoveNext(out var child))
        {
            if (MetaData(child).EntityPrototype?.ID is not { } id
                || (Transform(child).LocalPosition - centre).Length() > routine.Roam)
                continue;

            for (var i = 0; i < routine.Stops.Count; i++)
            {
                if (routine.Stops[i].At.Any(at => at.Id == id))
                    routine.Targets[i].Add(child);
            }
        }

        return true;
    }

    /// <summary>
    /// Puts back anyone who is off their grid or over space, however they got there. Returns false while they are
    /// somewhere a round can't go on from, such as inside a locker.
    /// </summary>
    private bool Leash(Entity<WGCodaRoutineComponent> ent, TransformComponent xform, MapGridComponent gridComp)
    {
        var routine = ent.Comp;
        if (xform.GridUid == routine.Grid)
        {
            if (xform.ParentUid != routine.Grid)
                return false;

            var tile = _map.TileIndicesFor(routine.Grid, gridComp, xform.Coordinates);
            if (Floor(routine.Grid, gridComp, tile))
                return true;
        }

        if (TryComp<PullableComponent>(ent, out var pullable) && pullable.BeingPulled)
            _pulling.TryStopPull(ent, pullable);
        Return(ent, gridComp);
        return true;
    }

    /// <summary>Puts someone back where they last stood on their round.</summary>
    private void Return(Entity<WGCodaRoutineComponent> ent, MapGridComponent gridComp)
    {
        Halt(ent);
        ent.Comp.Lost = 0;
        _transform.SetCoordinates(ent, _map.GridTileToLocal(ent.Comp.Grid, gridComp, ent.Comp.Safe));
    }

    private void Halt(Entity<WGCodaRoutineComponent> ent)
    {
        _walkers.Remove(ent);
        ent.Comp.Path.Clear();
    }

    /// <summary>Buckled down or being dragged about: the round waits.</summary>
    private bool Held(EntityUid uid)
    {
        return TryComp<BuckleComponent>(uid, out var buckle) && buckle.Buckled
            || TryComp<PullableComponent>(uid, out var pullable) && pullable.BeingPulled;
    }

    /// <summary>The players the sites' people can see, hear and speak of.</summary>
    private IEnumerable<EntityUid> Visitors() => Players().Select(p => p.Mob);

    /// <summary>The nearest living player on the same map.</summary>
    private EntityUid? NearestVisitor(TransformComponent xform, out float distance)
    {
        distance = float.MaxValue;
        EntityUid? nearest = null;
        var here = _transform.GetWorldPosition(xform);
        foreach (var mob in Visitors())
        {
            var mobXform = Transform(mob);
            if (mobXform.MapUid != xform.MapUid)
                continue;

            var away = (_transform.GetWorldPosition(mobXform) - here).Length();
            if (away >= distance)
                continue;

            distance = away;
            nearest = mob;
        }

        return nearest;
    }

    // Where they may stand and walk.

    /// <summary>A tile of real floor: not empty, and not lattice or anything else open to space.</summary>
    private bool Floor(EntityUid grid, MapGridComponent gridComp, Vector2i tile)
    {
        var tileRef = _map.GetTileRef(grid, gridComp, tile);
        return !tileRef.Tile.IsEmpty && !_turf.IsSpace(tileRef);
    }

    /// <summary>Floor with floor on all four sides, so never the hull's edge, and nothing solid on it.</summary>
    private bool Standable(EntityUid grid, MapGridComponent gridComp, Vector2i tile)
    {
        if (!Floor(grid, gridComp, tile))
            return false;

        foreach (var side in Cardinals)
        {
            if (!Floor(grid, gridComp, tile + side))
                return false;
        }

        return !_turf.IsTileBlocked(grid, tile, CollisionGroup.MobMask, gridComp, minIntersectionArea: 0.02f);
    }

    /// <summary>A door on a tile, if it has one.</summary>
    private Entity<DoorComponent>? DoorOn(EntityUid grid, MapGridComponent gridComp, Vector2i tile)
    {
        foreach (var ent in _map.GetAnchoredEntities(grid, gridComp, tile))
        {
            if (TryComp<DoorComponent>(ent, out var door))
                return (ent, door);
        }

        return null;
    }

    /// <summary>
    /// A tile that can be walked across: one to stand on, or an inside door that opens to a push. Docking airlocks,
    /// bolted doors and doors on the hull's edge are never crossed.
    /// </summary>
    private bool Passable(EntityUid grid, MapGridComponent gridComp, Vector2i tile)
    {
        if (Standable(grid, gridComp, tile))
            return true;

        if (DoorOn(grid, gridComp, tile) is not { } door || !door.Comp.BumpOpen || HasComp<DockingComponent>(door)
            || _doors.IsBolted(door) || !Floor(grid, gridComp, tile))
            return false;

        foreach (var side in Cardinals)
        {
            if (!Floor(grid, gridComp, tile + side))
                return false;
        }

        return true;
    }

    /// <summary>The tile nearest a point that can be stood on, within a few tiles of it.</summary>
    public bool TryFindStand(EntityUid grid, MapGridComponent gridComp, Vector2i centre, int radius, out Vector2i found)
    {
        var offsets = new List<Vector2i>();
        for (var x = -radius; x <= radius; x++)
        {
            for (var y = -radius; y <= radius; y++)
                offsets.Add(new Vector2i(x, y));
        }

        foreach (var offset in offsets.OrderBy(o => o.LengthSquared))
        {
            found = centre + offset;
            if (Standable(grid, gridComp, found))
                return true;
        }

        found = centre;
        return false;
    }

    /// <summary>
    /// Clear floor near a point on a grid, or the point itself where there is none or no grid. Always a place on the
    /// grid or the map, never one inside whatever the point was measured from.
    /// </summary>
    private EntityCoordinates SafeSpot(EntityCoordinates wanted, int radius = 3)
    {
        var point = _transform.ToMapCoordinates(wanted);
        if (_transform.GetGrid(wanted) is not { } grid || !TryComp<MapGridComponent>(grid, out var gridComp))
            return _transform.ToCoordinates(point);

        var tile = _map.CoordinatesToTile(grid, gridComp, point);
        return TryFindStand(grid, gridComp, tile, radius, out var stand)
            ? _map.GridTileToLocal(grid, gridComp, stand)
            : _transform.ToCoordinates(grid, point);
    }

    /// <summary>
    /// Every tile that can be walked to from one, nearest first, each with the tile it was reached from. Kept within
    /// reach of a centre and under the cap.
    /// </summary>
    private List<Vector2i> Flood(EntityUid grid, MapGridComponent gridComp, Vector2i from, Vector2i centre, float reach,
        Dictionary<Vector2i, Vector2i> came)
    {
        var order = new List<Vector2i> { from };
        came[from] = from;
        for (var i = 0; i < order.Count && order.Count < RouteCap; i++)
        {
            foreach (var side in Cardinals)
            {
                var next = order[i] + side;
                if (came.ContainsKey(next) || (next - centre).Length > reach || !Passable(grid, gridComp, next))
                    continue;

                came[next] = order[i];
                order.Add(next);
            }
        }

        return order;
    }

    // The round.

    /// <summary>Picks the next stop on the round and sets off for it.</summary>
    private void NextStop(Entity<WGCodaRoutineComponent> ent, TransformComponent xform, MapGridComponent gridComp, TimeSpan now)
    {
        var routine = ent.Comp;
        if (routine.Stops.Count == 0)
        {
            routine.StayUntil = now + TimeSpan.FromMinutes(1);
            return;
        }

        routine.Stop = (routine.Stop + 1) % routine.Stops.Count;
        var stop = routine.Stops[routine.Stop];
        var grid = routine.Grid;
        var from = _map.TileIndicesFor(grid, gridComp, xform.Coordinates);
        var came = new Dictionary<Vector2i, Vector2i>();
        var reachable = Flood(grid, gridComp, from, routine.Post, routine.Roam + 1.5f, came);

        Vector2i? goal = null;
        routine.Focus = null;
        if (stop.At.Count > 0)
        {
            var targets = routine.Targets[routine.Stop];
            targets.RemoveAll(t => TerminatingOrDeleted(t));
            // A bed with someone on it is seen to first.
            var occupied = targets.Where(t => TryComp<StrapComponent>(t, out var strap) && strap.BuckledEntities.Count > 0).ToList();
            var pool = occupied.Count > 0 ? occupied : targets;
            _random.Shuffle(pool);
            foreach (var target in pool)
            {
                var at = _map.TileIndicesFor(grid, gridComp, Transform(target).Coordinates);
                var beside = reachable.Where(t => (t - at).LengthSquared == 1 && Standable(grid, gridComp, t)).ToList();
                if (beside.Count == 0)
                    continue;

                goal = beside[0];
                routine.Focus = target;
                break;
            }
        }
        else if (stop.Wander)
        {
            var open = reachable.Where(t => (t - from).LengthSquared >= 4 && Standable(grid, gridComp, t)).ToList();
            if (open.Count > 0)
                goal = _random.Pick(open);
        }
        else if (came.ContainsKey(routine.Post))
        {
            goal = routine.Post;
        }

        if (goal is not { } to)
        {
            // Nothing to stand by here, or no way to it: on to the next stop, and home if it keeps happening.
            routine.StayUntil = now + TimeSpan.FromSeconds(3);
            if (++routine.Lost >= MaxLost)
                Return(ent, gridComp);
            return;
        }

        routine.Lost = 0;
        routine.Path.Clear();
        for (var tile = to; tile != from; tile = came[tile])
            routine.Path.Insert(0, tile);

        if (routine.Path.Count == 0)
        {
            Arrive(ent, gridComp, now);
            return;
        }

        routine.WalkUntil = now + TimeSpan.FromSeconds(routine.Path.Count / routine.Speed + 20f);
        _walkers.Add(ent);
    }

    /// <summary>Moves everyone who is walking a little further along their way, opening inside doors as they come to them.</summary>
    private void Walk(float frameTime, TimeSpan now)
    {
        if (_walkers.Count == 0)
            return;

        foreach (var uid in _walkers.ToArray())
        {
            if (!TryComp<WGCodaRoutineComponent>(uid, out var routine) || routine.Path.Count == 0
                || !TryComp<MapGridComponent>(routine.Grid, out var gridComp))
            {
                _walkers.Remove(uid);
                continue;
            }

            var xform = Transform(uid);
            if (xform.ParentUid != routine.Grid || Held(uid))
            {
                Halt((uid, routine));
                continue;
            }

            var next = routine.Path[0];
            var target = _map.GridTileToLocal(routine.Grid, gridComp, next).Position;
            var delta = target - xform.LocalPosition;
            var distance = delta.Length();
            // Shoved or carried well off the way: the round starts again from wherever this is.
            if (distance > 2.5f)
            {
                Halt((uid, routine));
                continue;
            }

            if (DoorOn(routine.Grid, gridComp, next) is { } door && door.Comp.State != DoorState.Open)
            {
                if (now >= routine.NextDoor)
                {
                    routine.NextDoor = now + TimeSpan.FromSeconds(1.5);
                    _doors.TryOpen(door, door.Comp);
                }

                continue;
            }

            var step = routine.Speed * frameTime;
            if (distance <= step)
            {
                _transform.SetLocalPosition(uid, target, xform);
                routine.Path.RemoveAt(0);
                if (routine.Path.Count == 0)
                    Arrive((uid, routine), gridComp, now);
                continue;
            }

            _transform.SetLocalPosition(uid, xform.LocalPosition + delta / distance * step, xform);
            _transform.SetLocalRotation(uid, delta.ToWorldAngle(), xform);
        }
    }

    /// <summary>At a stop: turn to what is there, be seen doing something, and stay a while.</summary>
    private void Arrive(Entity<WGCodaRoutineComponent> ent, MapGridComponent gridComp, TimeSpan now)
    {
        var routine = ent.Comp;
        _walkers.Remove(ent);
        var stop = routine.Stops[routine.Stop];
        routine.Safe = _map.TileIndicesFor(routine.Grid, gridComp, Transform(ent).Coordinates);
        routine.StayUntil = now + TimeSpan.FromSeconds(_random.Next(stop.MinStay, stop.MaxStay + 1));

        if (routine.Focus is { } focus && !TerminatingOrDeleted(focus))
            _rotate.TryFaceCoordinates(ent, _transform.GetWorldPosition(focus));
        else if (stop.At.Count == 0 && !stop.Wander && routine.Faces is { } faces)
            _rotate.TryFaceCoordinates(ent, _transform.ToMapCoordinates(faces).Position);

        if (PickLine(routine, stop.Emotes) is { } emote)
            _chat.TrySendInGameICMessage(ent, emote, InGameICChatType.Emote, false, true);
    }

    // What they say.

    /// <summary>The Fluent keys "prefix-1", "prefix-2"... that exist.</summary>
    private List<string> LineKeys(string prefix)
    {
        if (_lineKeys.TryGetValue(prefix, out var keys))
            return keys;

        keys = new List<string>();
        for (var i = 1; Loc.TryGetString($"{prefix}-{i}", out _); i++)
            keys.Add($"{prefix}-{i}");

        _lineKeys[prefix] = keys;
        return keys;
    }

    /// <summary>One of a prefix's lines, not the one said last where there is another.</summary>
    private string? PickLine(WGCodaRoutineComponent routine, string? prefix, params (string, object)[] args)
    {
        if (prefix == null)
            return null;

        var keys = LineKeys(prefix);
        if (keys.Count == 0)
            return null;

        var key = _random.Pick(keys);
        if (key == routine.LastLine && keys.Count > 1)
            key = keys[(keys.IndexOf(key) + 1) % keys.Count];

        routine.LastLine = key;
        return Loc.GetString(key, args);
    }

    /// <summary>Something said unprompted: a greeting for a new face, a word for the wounded, a name, or the usual.</summary>
    private void Talk(Entity<WGCodaRoutineComponent> ent, TransformComponent xform, EntityUid visitor, TimeSpan now)
    {
        var routine = ent.Comp;
        routine.NextLine = now + TimeSpan.FromSeconds(_random.Next(routine.MinPause, routine.MaxPause + 1));
        var name = ("name", (object) Name(visitor));
        var stop = routine.Stop >= 0 && !_walkers.Contains(ent) ? routine.Stops[routine.Stop] : null;

        string? line = null;
        if (routine.Greets != null && TryComp<ActorComponent>(visitor, out var actor) && routine.Met.Add(actor.PlayerSession.UserId))
        {
            line = PickLine(routine, routine.Greets, name);
        }
        else if (routine.Hurt != null && _random.Prob(0.35f)
            && TryComp<DamageableComponent>(visitor, out var damage) && damage.TotalDamage > 15)
        {
            line = PickLine(routine, routine.Hurt, name);
        }
        else if (routine.NameLines != null && _random.Prob(routine.NameChance) && RoundNames(routine.NamesLiving) is { Count: > 0 } names)
        {
            line = PickLine(routine, routine.NameLines, ("name", _random.Pick(names)));
        }
        else if (routine.Exchange != null && _random.Prob(0.3f) && TryExchange(ent, xform, now))
        {
            return;
        }
        else if (stop?.Lines != null && _random.Prob(0.6f))
        {
            line = PickLine(routine, stop.Lines, name);
        }

        line ??= PickLine(routine, routine.Lines, name);
        if (line == null)
            return;

        if (routine.Notices)
            _rotate.TryFaceCoordinates(ent, _transform.GetWorldPosition(visitor));
        Voice(ent, line, now);
    }

    /// <summary>Says a line, and remembers having asked something if it was a question.</summary>
    private void Voice(EntityUid uid, string line, TimeSpan now)
    {
        if (line.EndsWith('?') && TryComp<WGCodaRoutineComponent>(uid, out var routine))
            routine.Asked = now;
        _chat.TrySendInGameICMessage(uid, line, InGameICChatType.Speak, false, true);
    }

    /// <summary>Names from this round: the dead, and the living too where asked.</summary>
    private List<string> RoundNames(bool living)
    {
        var names = DeadThisRound().ToList();
        if (living)
            names.AddRange(Visitors().Select(mob => Name(mob)).Where(n => !names.Contains(n)));
        return names;
    }

    /// <summary>Says one half of an exchange to another of its kind nearby, who answers a moment later.</summary>
    private bool TryExchange(Entity<WGCodaRoutineComponent> ent, TransformComponent xform, TimeSpan now)
    {
        var routine = ent.Comp;
        var calls = LineKeys($"{routine.Exchange}-a");
        if (calls.Count == 0)
            return false;

        var here = _transform.GetWorldPosition(xform);
        var others = EntityQueryEnumerator<WGCodaRoutineComponent, TransformComponent>();
        while (others.MoveNext(out var other, out var otherRoutine, out var otherXform))
        {
            if (other == ent.Owner || otherRoutine.Exchange != routine.Exchange || otherXform.GridUid != xform.GridUid
                || (_transform.GetWorldPosition(otherXform) - here).Length() > 10f)
                continue;

            var index = _random.Next(calls.Count) + 1;
            if (!Loc.TryGetString($"{routine.Exchange}-b-{index}", out var answer))
                return false;

            _rotate.TryFaceCoordinates(ent, _transform.GetWorldPosition(otherXform));
            _chat.TrySendInGameICMessage(ent, Loc.GetString($"{routine.Exchange}-a-{index}"), InGameICChatType.Speak, false, true);
            _replies.Add((other, answer, now + TimeSpan.FromSeconds(3), ent.Owner));
            otherRoutine.NextLine = now + TimeSpan.FromSeconds(_random.Next(otherRoutine.MinPause, otherRoutine.MaxPause + 1));
            return true;
        }

        return false;
    }

    /// <summary>
    /// A visitor spoke aloud: whoever is nearest and listening answers. In order: a name from this round, a yes or no
    /// to something it just asked, the topic the words fit best, more of the topic they were last on, and otherwise a
    /// vague word if it was the one being spoken to. Each visitor is told a topic's lines in order, so asking again
    /// goes further.
    /// </summary>
    private void Answer(EntityUid speaker, string message)
    {
        if (!TryComp<ActorComponent>(speaker, out var actor) || !IsVisitor(speaker))
            return;

        var now = _timing.CurTime;
        var user = actor.PlayerSession.UserId;
        var speakerXform = Transform(speaker);
        var here = _transform.GetWorldPosition(speakerXform);
        Entity<WGCodaRoutineComponent>? nearest = null;
        var best = float.MaxValue;
        var query = EntityQueryEnumerator<WGCodaRoutineComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var candidate, out var xform))
        {
            if (candidate.Answers == null || !candidate.Settled || xform.MapUid != speakerXform.MapUid)
                continue;

            var away = (_transform.GetWorldPosition(xform) - here).Length();
            if (away > candidate.Hears || away >= best)
                continue;

            best = away;
            nearest = (uid, candidate);
        }

        if (nearest is not { } listener || now < listener.Comp.NextAnswer)
            return;

        var routine = listener.Comp;
        var answers = routine.Answers;
        var words = NotLetters.Split(message.ToLowerInvariant().Replace("'", string.Empty)).Where(w => w.Length > 0).ToList();
        if (words.Count == 0)
            return;

        // Padded, so a key is only ever found as whole words.
        var text = $" {string.Join(' ', words)} ";
        var question = message.TrimEnd().EndsWith('?') || KeyList("wg-codasite-question-words").Contains(words[0]);
        var talking = routine.Thread.TryGetValue(user, out var thread) && now - thread.When < TimeSpan.FromSeconds(45);
        // Spoken to: mid-conversation, called by name, or nobody else here to be talking to.
        var direct = talking || Fit(text, $"{answers}-address-keys") > 0
            || VisitorsNear(Transform(listener), routine.Hears * 2f) <= 1;
        var name = ("name", (object) Name(speaker));

        // The topic whose words fit best; a phrase counts for each of its words, and the earlier topic wins a tie.
        string? topic = null;
        var fit = 0;
        foreach (var id in routine.Topics)
        {
            var score = Fit(text, $"{answers}-{id}-keys");
            if (score <= fit)
                continue;

            fit = score;
            topic = id;
        }

        string? line = null;
        // A whole name is always a name. Part of one might be an ordinary word, so a topic is taken first.
        if (NamedIn(text, speaker, out var other, out var dead, out var whole) && (whole || topic == null))
        {
            topic = null;
            line = PickLine(routine, $"{answers}-names-{(dead ? "dead" : "living")}", name, ("other", other));
        }
        else if (routine.Asked is { } asked && now - asked < TimeSpan.FromSeconds(30) && words.Count <= 3
            && (Fit(text, $"{answers}-yes-keys") > 0 || Fit(text, $"{answers}-no-keys") > 0))
        {
            topic = null;
            line = PickLine(routine, Fit(text, $"{answers}-yes-keys") > 0 ? $"{answers}-yes" : $"{answers}-no", name);
            routine.Asked = null;
        }
        else
        {
            if (topic != null)
            {
                line = Tell(routine, user, topic, name);
            }
            else if (direct && words.Count <= 5 && Fit(text, $"{answers}-more-keys") > 0)
            {
                // "Why?", "Go on": more of whatever they were on.
                if (talking && thread.Topic != null)
                {
                    topic = thread.Topic;
                    line = Tell(routine, user, topic, name);
                }
                else
                {
                    line = PickLine(routine, $"{answers}-more", name);
                }
            }
            else if (direct && question)
            {
                line = PickLine(routine, $"{answers}-unknown", name) ?? PickLine(routine, $"{answers}-other", name);
            }
            else if (direct && _random.Prob(0.5f))
            {
                line = PickLine(routine, $"{answers}-other", name);
            }
        }

        if (line == null)
            return;

        routine.Thread[user] = (topic ?? (talking ? thread.Topic : null), now);
        routine.NextAnswer = now + TimeSpan.FromSeconds(3);
        routine.NextLine = now + TimeSpan.FromSeconds(_random.Next(20, 35));
        // It stops to talk, and takes up its round where it left off.
        if (_walkers.Contains(listener))
        {
            Halt(listener);
            routine.Stop--;
        }

        var until = now + TimeSpan.FromSeconds(12);
        if (routine.StayUntil < until)
            routine.StayUntil = until;
        _replies.Add((listener, line, now + TimeSpan.FromSeconds(_random.Next(1, 3)), speaker));
    }

    /// <summary>The next line of a topic this visitor hasn't heard; once they have heard them all, a word to say so.</summary>
    private string? Tell(WGCodaRoutineComponent routine, Robust.Shared.Network.NetUserId user, string topic, (string, object) name)
    {
        var keys = LineKeys($"{routine.Answers}-{topic}");
        if (keys.Count == 0)
            return null;

        var told = routine.Told.GetValueOrDefault((user, topic));
        routine.Told[(user, topic)] = told + 1;
        if (told < keys.Count)
            return Loc.GetString(keys[told], name);

        return PickLine(routine, $"{routine.Answers}-again", name) ?? Loc.GetString(keys[told % keys.Count], name);
    }

    /// <summary>A Fluent list of words and phrases, split at its commas.</summary>
    private List<string> KeyList(string key)
    {
        if (_lineKeys.TryGetValue(key, out var keys))
            return keys;

        keys = Loc.TryGetString(key, out var listed)
            ? listed.Split(',').Select(k => k.Trim().ToLowerInvariant()).Where(k => k.Length > 0).ToList()
            : new List<string>();
        _lineKeys[key] = keys;
        return keys;
    }

    /// <summary>How well padded text fits a list of keys: the words of every key found in it.</summary>
    private int Fit(string text, string key)
    {
        var score = 0;
        foreach (var listed in KeyList(key))
        {
            if (text.Contains($" {listed} "))
                score += listed.Count(c => c == ' ') + 1;
        }

        return score;
    }

    /// <summary>
    /// Whether what was said names someone else from this round, dead or living, and whether by their whole name or
    /// only a part of it. A whole name is preferred to a part of another.
    /// </summary>
    private bool NamedIn(string text, EntityUid speaker, out string other, out bool dead, out bool whole)
    {
        other = string.Empty;
        dead = false;
        whole = false;
        var own = Name(speaker);
        var names = DeadThisRound().Select(n => (Name: n, Dead: true))
            .Concat(Visitors().Where(mob => mob != speaker).Select(mob => (Name: Name(mob), Dead: false)));
        foreach (var (candidate, isDead) in names)
        {
            if (candidate == own)
                continue;

            var parts = NotLetters.Split(candidate.ToLowerInvariant().Replace("'", string.Empty)).Where(p => p.Length > 0).ToList();
            if (parts.Count == 0)
                continue;

            if (text.Contains($" {string.Join(' ', parts)} "))
            {
                other = candidate;
                dead = isDead;
                whole = true;
                return true;
            }

            // Part of the name will do, if it is long enough not to be a small word.
            if (other.Length == 0 && parts.Any(p => p.Length >= 4 && text.Contains($" {p} ")))
            {
                other = candidate;
                dead = isDead;
            }
        }

        return other.Length > 0;
    }

    /// <summary>How many living players are within a distance.</summary>
    private int VisitorsNear(TransformComponent xform, float range)
    {
        var here = _transform.GetWorldPosition(xform);
        return Visitors().Count(mob => Transform(mob).MapUid == xform.MapUid
            && (_transform.GetWorldPosition(mob) - here).Length() <= range);
    }

    private void SayReplies(TimeSpan now)
    {
        for (var i = _replies.Count - 1; i >= 0; i--)
        {
            var (speaker, line, when, towards) = _replies[i];
            if (now < when)
                continue;

            _replies.RemoveAt(i);
            if (TerminatingOrDeleted(speaker))
                continue;

            if (towards is { } other && !TerminatingOrDeleted(other)
                && (!TryComp<WGCodaRoutineComponent>(speaker, out var routine) || routine.Notices))
                _rotate.TryFaceCoordinates(speaker, _transform.GetWorldPosition(other));
            Voice(speaker, line, now);
        }
    }
}
