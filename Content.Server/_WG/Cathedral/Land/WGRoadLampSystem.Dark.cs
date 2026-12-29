using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.People;
using Content.Server._WG.Cathedral.Prisoners;
using Content.Server._WG.Numob;
using Content.Server._WG.Remade.Prey;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared.Damage;
using Content.Shared.Light.Components;
using Content.Shared.Light.EntitySystems;
using Robust.Shared.Map.Components;
using Robust.Shared.Random;
using Robust.Shared.Utility;

namespace Content.Server._WG.Cathedral.Land;

/// <summary>What comes up where a road is dark: one of the Remade every few minutes for as long as a visitor is there. It stays out of the light.</summary>
public sealed partial class WGRoadLampSystem
{
    /// <summary>The most of them on the world at once.</summary>
    private const int MostUp = 4;

    /// <summary>The least and most tiles from a visitor at which one comes up, and from the middle of the road.</summary>
    private const float ComesFrom = 15f, ComesTo = 26f, Beside = 7f;

    /// <summary>Tiles from such a place within which footing is looked for (<see cref="WGSquadSystem.Footing"/>).</summary>
    private const int Footing = 2;

    /// <summary>Tiles from everybody at which one that nobody is near is gone.</summary>
    private const float Gone = 40f;

    /// <summary>How long a road has to have been dark until the first comes, how long until each of the others, and how often one finds out where somebody is.</summary>
    private static readonly TimeSpan First = TimeSpan.FromSeconds(90), Then = TimeSpan.FromMinutes(3), FindsEvery = TimeSpan.FromSeconds(4);

    /// <summary>How long one goes for somebody in the light who has hurt it.</summary>
    private static readonly TimeSpan StungFor = TimeSpan.FromSeconds(15);

    [Dependency] private MobSensesSystem _senses = default!;
    [Dependency] private SharedRoofSystem _roofs = default!;
    [Dependency] private WGCathedralCellSystem _cells = default!;

    private void InitializeDark()
    {
        SubscribeLocalEvent<MobJudgeHostileEvent>(OnJudge);
        SubscribeLocalEvent<WGOutOfTheDarkComponent, DamageChangedEvent>(OnStung);
    }

    /// <summary>The road somebody is on in the dark. On the evening with no lamps that is all of every road.</summary>
    private WGLitRoad? RoadOf(WGRoadLampsComponent lamps, Vector2 at)
    {
        return AllOut
            ? lamps.Roads.FirstOrDefault(road => road.Road.Line.Any(point => (point - at).LengthSquared() <= Wide * Wide))
            : DarkAt(lamps, at, Wide);
    }

    /// <summary>Looks after those that are up, and has another come where it is time.</summary>
    private void Stir(Entity<WGTimetableComponent> ground, WGCathedralLayerComponent layer, WGRoadLampsComponent lamps, TimeSpan now)
    {
        var up = new List<(Entity<WGOutOfTheDarkComponent> Ent, Vector2 At)>();
        var all = EntityQueryEnumerator<WGOutOfTheDarkComponent, TransformComponent>();
        while (all.MoveNext(out var uid, out var dark, out var xform))
        {
            if (!_mobs.IsAlive(uid))
            {
                RemCompDeferred<WGOutOfTheDarkComponent>(uid);
                continue;
            }

            var at = _transform.GetWorldPosition(xform) - layer.Centre;
            // Once the road is lit it is gone as soon as nobody looks.
            if (xform.MapUid != ground.Owner || !_table.IsNear(uid, Gone)
                || !AllOut && lamps.Roads[dark.Road].Dark.Count == 0 && !_table.IsNear(uid, WGTimetableSystem.Unseen))
            {
                QueueDel(uid);
                continue;
            }

            // It carries nobody off and eats nobody: whoever is down is left lying.
            RemComp<WGRemadeTakesPreyComponent>(uid);
            up.Add(((uid, dark), at));
        }

        if (!AllOut && !lamps.Roads.Any(road => road.Dark.Count > 0))
            return;

        var there = new Dictionary<WGLitRoad, List<(EntityUid Mob, Vector2 At)>>();
        foreach (var (_, mob) in _world.Visitors())
        {
            if (!HasComp<WGCathedralVisitorComponent>(mob) || _cells.IsDown(mob))
                continue;

            var at = _transform.GetWorldPosition(mob) - layer.Centre;
            if (RoadOf(lamps, at) is { } road)
                there.GetOrNew(road).Add((mob, at));
        }

        foreach (var (ent, at) in up)
        {
            if (now < ent.Comp.Finds || !there.TryGetValue(lamps.Roads[ent.Comp.Road], out var others))
                continue;

            ent.Comp.Finds = now + FindsEvery;
            var nearest = others.MinBy(one => (one.At - at).LengthSquared()).Mob;
            _senses.Report(ent, nearest, Transform(nearest).Coordinates, now, now + FindsEvery * 2, alert: true);
        }

        foreach (var (road, others) in there)
        {
            // On the evening with no lamps the time runs from when somebody first set foot on the road.
            if (road.Stirs == default)
                road.Stirs = now + First;
            if (now < road.Stirs || up.Count >= MostUp || up.Exists(one => one.Ent.Comp.Road == road.Road.Index)
                || Hole(ground, lamps, road, others) is not { } hole || lamps.Comes.Count == 0 || !_table.Spend(ground))
                continue;

            road.Stirs = now + Then;
            var uid = SpawnAttachedTo(_random.Pick(lamps.Comes), _squads.Footing(ground, layer.Centre + hole));
            var dark = EnsureComp<WGOutOfTheDarkComponent>(uid);
            dark.Road = road.Road.Index;
            // Only those with rules ask whom they may go for.
            EnsureComp<MobRulesComponent>(uid);
            up.Add(((uid, dark), hole));
            Log.Info($"{ToPrettyString(uid)} has come up on road {road.Road.Index}.");
        }
    }

    /// <summary>A place out in the open beside a dark stretch that is near enough to a visitor and out of everybody's sight.</summary>
    private Vector2? Hole(EntityUid ground, WGRoadLampsComponent lamps, WGLitRoad road, List<(EntityUid Mob, Vector2 At)> others)
    {
        for (var attempt = 0; attempt < 12; attempt++)
        {
            var (from, to) = AllOut || road.Dark.Count == 0 ? (0, road.Road.Line.Length - 1) : _random.Pick(road.Dark);
            var point = _random.Next(from, to + 1);
            var way = road.Road.Line[Math.Min(point + 1, road.Road.Line.Length - 1)] - road.Road.Line[Math.Max(point - 1, 0)];
            if (way.LengthSquared() < 0.01f)
                continue;

            way = Vector2.Normalize(way);
            var at = road.Road.Line[point] + new Vector2(way.Y, -way.X) * (_random.Prob(0.5f) ? Beside : -Beside);
            if (_table.Nearest(at, ghosts: false) >= ComesFrom && others.Exists(one => (one.At - at).Length() <= ComesTo) && IsOpen(ground, at))
                return at;
        }

        return null;
    }

    /// <summary>Whether there is no roof over a place, measured from the church, or over any footing that would be found for it.</summary>
    private bool IsOpen(EntityUid ground, Vector2 at)
    {
        if (!TryComp<RoofComponent>(ground, out var roof) || !TryComp<MapGridComponent>(ground, out var grid) || !TryComp<WGCathedralLayerComponent>(ground, out var layer))
            return true;

        for (var x = -Footing; x <= Footing; x++)
        for (var y = -Footing; y <= Footing; y++)
        {
            if (_roofs.IsRooved((ground, grid, roof), (layer.Centre + at + new Vector2(x, y)).Floored()))
                return false;
        }

        return true;
    }

    /// <summary>It goes for nobody who is down or stands in the light, unless they have hurt it from there.</summary>
    private void OnJudge(ref MobJudgeHostileEvent args)
    {
        if (!TryComp<WGOutOfTheDarkComponent>(args.Mob, out var dark) || !TryGet(out var ground, out var lamps) || !TryComp<WGCathedralLayerComponent>(ground, out var layer))
            return;

        if (_cells.IsDown(args.Target) || RoadOf(lamps, _transform.GetWorldPosition(args.Target) - layer.Centre) == null
            && (!dark.Stung.TryGetValue(args.Target, out var until) || _timing.CurTime >= until))
            args.Rule(MobVerdict.Ignore);
    }

    private void OnStung(Entity<WGOutOfTheDarkComponent> ent, ref DamageChangedEvent args)
    {
        if (args is { DamageIncreased: true, Origin: { } by })
            ent.Comp.Stung[by] = _timing.CurTime + StungFor;
    }
}
