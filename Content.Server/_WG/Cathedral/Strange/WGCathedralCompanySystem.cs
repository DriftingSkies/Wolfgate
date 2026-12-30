using System.Linq;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.RoundSetup;
using Content.Server.Chat.Systems;
using Content.Server.Radio.EntitySystems;
using Content.Shared._WG.Cathedral.Rooms;
using Content.Shared._WG.Cathedral.Strange;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Strange;

/// <summary>The extra member of a crew, from a visitor's third breath. They leave prints and sometimes answer with the others.</summary>
public sealed partial class WGCathedralCompanySystem : EntitySystem
{
    private static readonly TimeSpan Every = TimeSpan.FromSeconds(1);

    /// <summary>How many of a crew must speak, and how soon, before an extra answers, and the shortest and longest wait between answers.</summary>
    private const int Voices = 3;
    private static readonly TimeSpan Together = TimeSpan.FromSeconds(30), Pause = TimeSpan.FromSeconds(2.5), Again = TimeSpan.FromMinutes(10);

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private MetaDataSystem _meta = default!;
    [Dependency] private RadioSystem _radio = default!;
    [Dependency] private WGCathedralUncannySystem _uncanny = default!;
    [Dependency] private WGRoundSetupSystem _crews = default!;

    private readonly List<(EntityUid Mob, TimeSpan At)> _spoke = new();
    private (EntityUid Radio, string Name, TimeSpan At)? _answer;
    private TimeSpan _next, _quiet;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<EntitySpokeEvent>(OnSpoke);
        InitializeSigns();
        SubscribeLocalEvent<WGCathedralVisitorComponent, ComponentShutdown>((uid, _, _) => RemComp<WGCathedralCompanyComponent>(uid));
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;
        if (_answer is { } answer && now >= answer.At)
        {
            _answer = null;
            Answer(answer.Radio, answer.Name);
        }

        if (now < _next)
            return;

        _next = WGCathedralTurns.Next(now, Every);
        var visitors = EntityQueryEnumerator<WGCathedralVisitorComponent>();
        while (visitors.MoveNext(out var uid, out var visitor))
        {
            if (visitor.Vehicle)
                continue;

            if (TryComp<WGCathedralCompanyComponent>(uid, out var with))
                HoldDoor(uid, now);

            // Whoever has washed is nobody to be walked with.
            if (HasComp<WGNamelessComponent>(uid))
            {
                if (with != null)
                    RemCompDeferred<WGCathedralCompanyComponent>(uid);
                continue;
            }

            if (with != null && with.Own == visitor.Own || with == null && !_uncanny.TrySpend(uid))
                continue;

            with ??= AddComp<WGCathedralCompanyComponent>(uid);
            with.Own = visitor.Own;
            Dirty(uid, with);
        }

        UpdateReadings(now);
    }

    private void OnSpoke(EntitySpokeEvent args)
    {
        if (args.Channel?.ID != WGRoundSetupSystem.CrewChannel || !HasComp<WGCathedralCompanyComponent>(args.Source))
            return;

        var now = _timing.CurTime;
        _spoke.RemoveAll(one => now - one.At > Together || one.Mob == args.Source);
        _spoke.Add((args.Source, now));
        if (_spoke.Count < Voices || now < _quiet || !_spoke.All(one => _crews.CrewRadioName(one.Mob) == _crews.CrewRadioName(args.Source))
            || !TryComp<WGCathedralVisitorComponent>(args.Source, out var visitor) || !_uncanny.CanSpend(args.Source))
            return;

        _quiet = now + Again;
        foreach (var one in _spoke)
        {
            _uncanny.Spend(one.Mob);
        }

        _spoke.Clear();
        _answer = (args.Source, visitor.Kept, now + Pause);
    }

    /// <summary>One more of them says they are here.</summary>
    private void Answer(EntityUid radio, string name)
    {
        if (TerminatingOrDeleted(radio))
            return;

        var nobody = Spawn(null, MapCoordinates.Nullspace);
        _meta.SetEntityName(nobody, name);
        _radio.SendRadioMessage(nobody, Loc.GetString("wg-cathedral-here"), WGRoundSetupSystem.CrewChannel, radio);
        QueueDel(nobody);
    }
}
