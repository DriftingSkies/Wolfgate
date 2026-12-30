using System.Linq;
using Content.Server._WG.Cathedral.Dissenters;
using Content.Server._WG.Cathedral.Feasts;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.World;
using Content.Server._WG.Numob;
using Content.Server.Chat.Systems;
using Content.Shared._WG.Cathedral.People;
using Content.Shared.Mobs.Systems;
using Robust.Server.GameObjects;
using Robust.Shared.Player;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.People;

/// <summary>A call that a player gives. The pilgrim they stand by has the other half of it, and one who belongs to the Shard can put it to a visitor.</summary>
public sealed partial class WGCallSystem : EntitySystem
{
    /// <summary>Tiles from which somebody is called, aloud and in a whisper.</summary>
    private const float Aloud = 4.5f, Whispered = 2f;

    /// <summary>One in how many says nothing, and how long before the same one is asked again.</summary>
    private const float Silent = 0.1f;
    private static readonly TimeSpan Again = TimeSpan.FromSeconds(30);

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private MobSensesSystem _senses = default!;
    [Dependency] private MobStateSystem _mobs = default!;
    [Dependency] private TransformSystem _transform = default!;
    [Dependency] private WGCathedralFeastSystem _feasts = default!;
    [Dependency] private WGCathedralNewsSystem _news = default!;
    [Dependency] private WGCathedralStrokeSystem _stroke = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;
    [Dependency] private WGDissenterSystem _dissenters = default!;
    [Dependency] private WGPlainWordsSystem _words = default!;
    [Dependency] private WGTimetableSystem _table = default!;

    /// <summary>Those who were asked lately, and until when nobody gets an answer from them.</summary>
    private readonly Dictionary<EntityUid, TimeSpan> _asked = new();

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<EntitySpokeEvent>(OnSpoke);
    }

    /// <summary>The number of the call that somebody has said, if that is all they said.</summary>
    public int? Number(string message)
    {
        var said = WGCathedralNewsSystem.Said(message);
        for (var call = 1; call <= WGTimetableSystem.Missing; call++)
        {
            if (WGCathedralNewsSystem.Said(Loc.GetString($"wg-cathedral-call-{call}")) == said)
                return call;
        }

        return null;
    }

    private void OnSpoke(EntitySpokeEvent args)
    {
        if (args.Channel != null || !HasComp<ActorComponent>(args.Source) || !args.InCommon() || !_world.OnWorld(Transform(args.Source).MapUid) || _stroke.Held
            || Number(_words.Meant(args)) is not { } call)
            return;

        var range = args.IsWhisper ? Whispered : Aloud;
        if (_world.Belongs(args.Source) && Nearest<WGCathedralVisitorComponent>(args.Source, range, one => !one.Comp.Vehicle) is { } visitor)
            _news.Put(visitor, call, args.Source);

        if (Nearest<WGWatcherComponent>(args.Source, range, IsPilgrim) is { } pilgrim)
            Ask(pilgrim, args.Source, call);
    }

    /// <summary>Has a pilgrim stop for a call, and give the answer if it has one. Nobody who is awake, or has seen through whoever asks, does either.</summary>
    private void Ask(EntityUid pilgrim, EntityUid by, int call)
    {
        // One whose own mind never woke has nobody they could be after.
        if (_dissenters.IsAwake(pilgrim) || HasComp<WGRunnerComponent>(pilgrim) || HasComp<WGShakenComponent>(pilgrim) || _news.Suspicion(pilgrim, by) >= WGSuspicion.Stranger
            || (!TryComp<WGTimetableWalkerComponent>(pilgrim, out var walker) || walker.Lost) && _senses.InContact(pilgrim))
            return;

        var now = _timing.CurTime;
        _table.StopFor(pilgrim, by, now);
        if (call == WGTimetableSystem.Missing)
        {
            _table.WaitFor(by, now);
            return;
        }

        foreach (var old in _asked.Where(one => now >= one.Value).Select(one => one.Key).ToArray())
        {
            _asked.Remove(old);
        }

        if (_feasts.On?.Mute != true && _asked.TryAdd(pilgrim, now + Again) && !_random.Prob(Silent))
            _table.SaySoon(pilgrim, Loc.GetString($"wg-cathedral-answer-{call}"), now);
    }

    /// <summary>Whether somebody is one of the pilgrims and nobody else's to play. Beadles ask and don't answer.</summary>
    private bool IsPilgrim(Entity<WGWatcherComponent> ent)
    {
        return !ent.Comp.Beadle && HasComp<WGPilgrimComponent>(ent) && !HasComp<ActorComponent>(ent);
    }

    /// <summary>Whoever of a kind is nearest to somebody, awake or not, and has them in sight.</summary>
    private EntityUid? Nearest<T>(EntityUid to, float range, Func<Entity<T>, bool> which) where T : IComponent
    {
        var map = Transform(to).MapUid;
        var at = _transform.GetWorldPosition(to);
        EntityUid? nearest = null;
        var all = EntityQueryEnumerator<T, TransformComponent>();
        while (all.MoveNext(out var uid, out var comp, out var xform))
        {
            if (uid == to || xform.MapUid != map || !which((uid, comp)))
                continue;

            var distance = (_transform.GetWorldPosition(xform) - at).Length();
            if (distance > range || !_mobs.IsAlive(uid) || !_senses.CanSeeEntity(uid, to, range))
                continue;

            (range, nearest) = (distance, uid);
        }

        return nearest;
    }
}
