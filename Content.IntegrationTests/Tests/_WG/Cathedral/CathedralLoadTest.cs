#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading.Tasks;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Dormancy;
using Content.Server._WG.NpcSquads;
using Content.Shared._WG.CCVar;
using Content.Shared.Mobs.Components;
using Content.Shared.NPC;
using Prometheus;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Physics.Components;
using Robust.Shared.Player;
using GameTick = Robust.Shared.Timing.GameTick;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>
/// Not a check: builds the whole world as a live server would, prints what it is made of, and what a tick costs with
/// nobody on it, with a crew, with a crowd spread over it, with all of a full server, and with the alarm on top of that.
/// Run by hand. The crowd are dummy sessions, who are made to acknowledge what they are sent, or every tick would send
/// each of them the whole world again.
/// </summary>
[TestFixture, Explicit]
public sealed class CathedralLoadTest
{
    private const int Radius = 320, WarmTicks = 200, MeasureTicks = 300;

    /// <summary>How many ticks behind the server a player's answers are, as over a real connection.</summary>
    private const int AckLag = 5;

    /// <summary>Somewhere in the nave, from the middle of the church.</summary>
    private static readonly Vector2 Nave = new(0.5f, -20.5f);

    private static readonly string[] Pvs = { "Get Chunks", "Update Chunks & Overrides", "Serialize States", "Process Leave", "Wait Previous Jobs", "Clean Dirty" };

    /// <param name="most">How many come.</param>
    /// <param name="sites">Whether places nobody is near are put to sleep, as on a live server.</param>
    [TestCase(200, true, TestName = "LoadOfAFullServer")]
    [TestCase(200, false, TestName = "LoadWithNothingAsleep")]
    [TestCase(0, true, TestName = "LoadOfNobody")]
    public async Task ACrowdOfVisitors(int most, bool sites)
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        await pair.Server.WaitPost(() => pair.Server.CfgMan.SetCVar(PlanetCVars.SiteStash, sites));
        var bare = pair.Server.EntMan.EntityCount;
        var building = Stopwatch.StartNew();
        var watch = await CathedralNewsTest.Build(pair, 3, Radius);
        await TestContext.Out.WriteLineAsync($"Built in {building.Elapsed.TotalSeconds:0} s, {watch.Ent.EntityCount - bare} entities on top of {bare}.");
        await Measure(watch, "Nobody there");
        await Census(watch, 60);

        var spots = Spots(watch);
        var here = new List<EntityUid>();
        foreach (var crowd in new[] { 12, 60, 200 }.Where(one => one <= most))
        {
            var more = await pair.Server.AddDummySessions(crowd - here.Count);
            await pair.Server.WaitPost(() =>
            {
                foreach (var player in more)
                {
                    here.Add(Arrive(watch, player, spots[here.Count % spots.Count] + new Vector2(here.Count / spots.Count % 3 - 1, here.Count / spots.Count / 3)));
                }
            });
            await Measure(watch, $"{crowd} visitors");
        }

        if (most > 0)
        {
            await Census(watch, 40);
            await pair.Server.WaitPost(() => watch.Ent.System<WGCathedralAlarmSystem>().Ring(watch.Centre, anyway: true));
            await Measure(watch, $"{here.Count} visitors and the alarm");
        }

        await pair.CleanReturnAsync();
    }

    /// <summary>Every place on the map in turn, the nave, and the roads between them.</summary>
    private static List<Vector2> Spots(CathedralNewsTest.Watch watch)
    {
        var plan = watch.Ent.GetComponent<WGCathedralLandComponent>(watch.Ground).Plan!;
        var spots = new List<Vector2> { Nave };
        foreach (var site in plan.Sites)
        {
            spots.Add(site.Heart);
            spots.Add((Vector2) site.Heart * 0.5f);
        }

        return spots;
    }

    private static EntityUid Arrive(CathedralNewsTest.Watch watch, ICommonSession player, Vector2 near)
    {
        var land = watch.Ent.GetComponent<WGCathedralLandComponent>(watch.Ground);
        var at = watch.Ent.System<WGSquadSystem>().Footing(watch.Ground, land.Origin + near + new Vector2(0.5f, 0.5f));
        var body = watch.Ent.SpawnAttachedTo("MobHuman", at);
        watch.Pair.Server.PlayerMan.SetAttachedEntity(player, body);
        return body;
    }

    /// <summary>What everything is, and where: the most of each prototype, by the map it is on, and how much of it is asleep.</summary>
    private static async Task Census(CathedralNewsTest.Watch watch, int most)
    {
        var text = new List<string>();
        await watch.Pair.Server.WaitPost(() =>
        {
            var ent = watch.Ent;
            var places = new Dictionary<string, (int All, int Held, int Paused, int Awake)>();
            var kinds = new Dictionary<string, (int All, int Held, int Paused)>();
            var all = ent.AllEntityQueryEnumerator<TransformComponent, MetaDataComponent>();
            while (all.MoveNext(out var uid, out var xform, out var meta))
            {
                var place = xform.MapUid is not { } map ? "nowhere" : ent.GetComponent<MetaDataComponent>(map) is { } named && named.EntityName.Length > 0 ? named.EntityName : $"map {map}";
                var held = (meta.Flags & MetaDataFlags.InContainer) != 0;
                var awake = ent.TryGetComponent<PhysicsComponent>(uid, out var body) && body.Awake;
                var was = places.GetValueOrDefault(place);
                places[place] = (was.All + 1, was.Held + (held ? 1 : 0), was.Paused + (meta.EntityPaused ? 1 : 0), was.Awake + (awake ? 1 : 0));
                var kind = meta.EntityPrototype?.ID ?? "(none)";
                var had = kinds.GetValueOrDefault(kind);
                kinds[kind] = (had.All + 1, had.Held + (held ? 1 : 0), had.Paused + (meta.EntityPaused ? 1 : 0));
            }

            text.Add($"Census of {ent.EntityCount} entities, {ent.Count<MobStateComponent>()} of them alive:");
            text.AddRange(places.OrderByDescending(one => one.Value.All).Take(12).Select(one => $"  @ {one.Key,-40} {one.Value.All,7}, {one.Value.Held,6} held, {one.Value.Paused,6} asleep, {one.Value.Awake,4} bodies awake"));
            text.AddRange(kinds.OrderByDescending(one => one.Value.All).Take(most).Select(one => $"  {one.Key,-42} {one.Value.All,7}, {one.Value.Held,6} held, {one.Value.Paused,6} asleep"));
            var stash = ent.System<WGSiteStashSystem>();
            text.Add($"  Regions: {string.Join(", ", stash.Regions.GroupBy(region => region.State).Select(group => $"{group.Count()} {group.Key}"))}; worst tick {stash.WorstTickMs:0.0} ms{stash.WorstTickWork}");
        });
        await TestContext.Out.WriteLineAsync(string.Join("\n", text));
    }

    private static async Task Measure(CathedralNewsTest.Watch watch, string title)
    {
        var server = watch.Pair.Server;
        var systems = server.ResolveDependency<IEntitySystemManager>();
        var pvs = systems.GetEntitySystem(systems.GetEntitySystemTypes().First(type => type.Name == "PvsSystem"));
        var ack = pvs.GetType().GetMethod("OnClientAck", BindingFlags.NonPublic | BindingFlags.Instance)!;

        async Task Tick()
        {
            await server.WaitPost(() =>
            {
                var tick = new GameTick(server.Timing.CurTick.Value - AckLag);
                foreach (var session in server.PlayerMan.Sessions.Where(one => one.Channel.GetType().Name == "DummyChannel"))
                {
                    ack.Invoke(pvs, new object[] { session, tick });
                }
            });
            await server.WaitRunTicks(1);
        }

        for (var tick = 0; tick < WarmTicks; tick++)
        {
            await Tick();
        }

        var usage = (Histogram) typeof(EntitySystemManager).GetField("_tickUsageHistogram", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var states = (Histogram) pvs.GetType().GetField("Histogram", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var types = systems.GetEntitySystemTypes().GroupBy(type => type.Name).ToDictionary(group => group.Key, group => group.First());
        var before = types.Keys.ToDictionary(name => name, name => usage.WithLabels(name).Sum);
        var sent = Pvs.ToDictionary(name => name, name => states.WithLabels(name).Sum);
        var held = GC.GetTotalAllocatedBytes();
        var (worst, wall) = (0.0, Stopwatch.StartNew());
        systems.MetricsEnabled = true;
        for (var tick = 0; tick < MeasureTicks; tick++)
        {
            var one = Stopwatch.StartNew();
            await Tick();
            worst = Math.Max(worst, one.Elapsed.TotalMilliseconds);
        }

        systems.MetricsEnabled = false;
        var spent = types.Keys.ToDictionary(name => name, name => (usage.WithLabels(name).Sum - before[name]) / MeasureTicks * 1000);
        var ours = types.Where(type => type.Value.Namespace?.StartsWith("Content.Server._WG.Cathedral") == true).ToDictionary(type => type.Key, type => spent[type.Key]);
        var awake = watch.Ent.EntityQuery<ActiveNPCComponent>().Count();
        var alive = watch.Ent.EntityQuery<WGCathedralVisitorComponent>().Count();
        var text = new List<string>
        {
            $"{title}: tick {wall.Elapsed.TotalMilliseconds / MeasureTicks:0.00} ms, the worst {worst:0.0} ms, systems {spent.Values.Sum():0.00} ms, the Shard's own {ours.Values.Sum():0.00} ms; "
            + $"{(GC.GetTotalAllocatedBytes() - held) / MeasureTicks / 1024} KB made a tick; {watch.Ent.EntityCount} entities, {awake} minds awake, {alive} visitors on their feet.",
            $"  Sending: {string.Join(", ", Pvs.Select(name => $"{name} {(states.WithLabels(name).Sum - sent[name]) / MeasureTicks * 1000:0.00}"))} ms",
        };
        text.AddRange(spent.OrderByDescending(one => one.Value).Take(24).Select(one => $"  {one.Key,-40} {one.Value,8:0.000} ms"));
        text.Add($"  The Shard's: {string.Join(", ", ours.OrderByDescending(one => one.Value).Take(12).Select(one => $"{one.Key} {one.Value:0.000}"))}");
        await TestContext.Out.WriteLineAsync(string.Join("\n", text));
    }
}
