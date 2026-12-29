using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.People;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.People;
using NUnit.Framework;
using Robust.Shared.Maths;

namespace Content.Tests._WG.Cathedral;

/// <summary>Everyone on the Shard's roads walks one turn and is back where they began, on ground that can be walked on.</summary>
[TestFixture]
[TestOf(typeof(WGTimetableBuilder))]
public sealed class WGCathedralTimetableTest
{
    private const int Radius = 320;

    private static readonly (int Seed, WGCathedralPlan Plan, WGCathedralTimetable Table)[] Worlds = Enumerable.Range(1, 8)
        .AsParallel().AsOrdered().WithDegreeOfParallelism(4)
        .Select(seed =>
        {
            var plan = WGCathedralPlanner.Plan(seed, Radius, WGCathedralTestMaps.Maps);
            return (seed, plan, WGTimetableBuilder.Build(plan, seed));
        }).ToArray();

    private static readonly HashSet<WGCathedralCell> Barred = new()
    {
        WGCathedralCell.Grave, WGCathedralCell.OpenGrave, WGCathedralCell.YardGrave, WGCathedralCell.Built, WGCathedralCell.Hedge, WGCathedralCell.Tree, WGCathedralCell.Sapling, WGCathedralCell.Marsh,
        WGCathedralCell.Reeds, WGCathedralCell.Hole,
    };

    private static bool InChurch(WGCathedralPlan plan, Vector2i tile)
    {
        return tile.X >= plan.Church.Left && tile.X < plan.Church.Right && tile.Y >= plan.Church.Bottom && tile.Y < plan.Church.Top;
    }

    private static Vector2i Tile(Vector2 p) => new((int) MathF.Round(p.X), (int) MathF.Round(p.Y));

    [Test]
    public void EveryoneIsThere()
    {
        foreach (var (seed, _, table) in Worlds)
        {
            Assert.Multiple(() =>
            {
                Assert.That(table.Stays, Is.EqualTo(148 + WGCathedralTimetable.Squads * WGCathedralTimetable.SquadSize + WGCathedralTimetable.Packs * WGCathedralTimetable.PackSize), $"seed {seed}");
                Assert.That(table.Lines, Has.Length.EqualTo(table.Stays + table.Kept.Length), $"seed {seed}");
                Assert.That(table.Lines.Count(line => line.File >= 0), Is.EqualTo(48), $"seed {seed}");
                Assert.That(table.Beadles, Is.EqualTo(148), $"seed {seed}");
                Assert.That(table.Lines.Select(line => line.Seed), Is.EqualTo(Enumerable.Range(0, table.Lines.Length)), $"seed {seed}");
                Assert.That(table.Kept, Has.Length.EqualTo(24), $"seed {seed}");
                Assert.That(table.Kept.All(line => line.Kept), $"seed {seed}");
            });
        }
    }

    /// <summary>No line walks through anything, leaves the plan's ground or jumps, but over the edge, and all of them end where they began.</summary>
    [Test]
    public void TheyKeepToTheGround()
    {
        foreach (var (seed, plan, table) in Worlds)
        {
            var posts = plan.Fittings.Where(fitting => fitting.Kind is WGCathedralFitting.Lamp or WGCathedralFitting.Well)
                .Select(fitting => fitting.Tile).ToHashSet();
            var wrong = new List<string>();
            foreach (var line in table.Lines.Concat(table.Kept))
            {
                var last = line.WhereWalked(WGTimetableLine.Moving - 0.25);
                for (var t = 0.0; t < WGTimetableLine.Moving; t += 0.25)
                {
                    var place = line.WhereWalked(t);
                    var tile = Tile(place.At);
                    var step = (place.At - last.At).Length();
                    var over = last.At.Length() > Radius - 10 && place.At.Length() > Radius - 10 && step > 600;
                    if (step > 1.5f && !over)
                        wrong.Add($"line {line.Seed} file {line.File} jumps {step:0.0} at {t}: {last.At} to {place.At}");
                    if (!InChurch(plan, tile) && (!plan.Cells.TryGetValue(tile, out var cell) || Barred.Contains(cell) || posts.Contains(tile)))
                        wrong.Add($"line {line.Seed} file {line.File} stands on {(plan.Cells.TryGetValue(tile, out var on) ? on : "nothing")} at {tile}, {t} s");
                    last = place;
                }
            }

            Assert.That(wrong, Is.Empty, $"seed {seed}: {wrong.Count}\n{string.Join('\n', wrong.Take(12))}");
        }
    }

    /// <summary>Nobody moves on the stroke, and one turn later everyone is where they were.</summary>
    [Test]
    public void TheyStopOnTheStrokeAndComeRound()
    {
        var (_, _, table) = Worlds[0];
        var turn = TimeSpan.FromSeconds(WGTimetableLine.Turn);
        foreach (var line in table.Lines)
        {
            for (var breath = 0; breath < 6; breath++)
            {
                var stroke = TimeSpan.FromSeconds(breath * WGCathedralBreath.Length + WGCathedralBreath.Stroke);
                Assert.That(line.Where(stroke + TimeSpan.FromSeconds(3.9)).At, Is.EqualTo(line.Where(stroke).At));
                var now = stroke - TimeSpan.FromSeconds(31.3);
                Assert.That((line.Where(now + turn).At - line.Where(now).At).Length(), Is.LessThan(0.01f));
            }
        }
    }

    /// <summary>A file steps in off the edge by the road the hand has just lain on, and is never turned round.</summary>
    [Test]
    public void FilesKeepTheHandsTime()
    {
        foreach (var (seed, plan, table) in Worlds)
        {
            for (var file = 0; file < 3; file++)
            {
                var lead = table.Lines.First(line => line.File == file);
                var stroke = TimeSpan.FromSeconds(file * 2 * WGCathedralBreath.Length + WGCathedralBreath.Stroke);
                Assert.That(WGCathedralBreath.Over(stroke, 6), Is.EqualTo(file * 2));
                var enters = lead.Where(TimeSpan.FromSeconds((file * 2 + 1) * WGCathedralBreath.Length + 1));
                var road = plan.Roads[file * 2];
                Assert.That((enters.At - Vector2.Normalize(road.Line[^1]) * (Radius - 11)).Length(), Is.LessThan(3f), $"seed {seed} file {file}");
                Assert.That(lead.Stops, Has.Count.EqualTo(2));
                Assert.That(lead.Stops[1].Seconds, Is.GreaterThan(15f), $"seed {seed} file {file} has no time in the nave");
            }
        }
    }

    /// <summary>There is room for two more behind the fourth pair of a file and behind the last, and nobody ever comes near it.</summary>
    [Test]
    public void FilesLeaveAGap()
    {
        foreach (var (seed, _, table) in Worlds)
        {
            const int people = WGTimetableBuilder.FilePairs * 2;
            Assert.That(table.Files + table.Gaps.Length / 2 * people, Is.EqualTo(table.Beadles), $"seed {seed}");
            for (var gap = 0; gap < table.Gaps.Length; gap++)
            {
                var file = table.Lines.Skip(table.Files + gap / 2 * people).Take(people).ToArray();
                Assert.That(file.Select(line => line.File), Has.All.EqualTo(table.Gaps[gap].File), $"seed {seed}");
                // From the head of the file on, the two who go before it and the two who come after.
                var before = file[(gap % 2 + 1) * WGTimetableBuilder.FileGap * 2 - 1];
                Assert.That(table.Gaps[gap].Behind - before.Behind, Is.EqualTo(WGTimetableBuilder.FileSpacing).Within(0.01f), $"seed {seed} gap {gap}");
                for (var t = 0.0; t < WGTimetableLine.Moving; t += 2)
                {
                    var place = table.Gaps[gap].WhereWalked(t);
                    // In the church they fold up, two rows deep.
                    if (place.At.Length() < WGCathedralPlanner.RingRadius - 5f || place.At.Length() > Radius - 30)
                        continue;

                    Assert.That(file.Min(line => (line.WhereWalked(t).At - place.At).Length()), Is.GreaterThan(0.8f), $"seed {seed} gap {gap} at {t}");
                }
            }
        }
    }

    /// <summary>Who stays walks the line that was kept for them, in no squad. Those who pass such a line say good evening to it, and to nobody else just then.</summary>
    [Test]
    public void KeptLinesAreGreeted()
    {
        foreach (var (seed, _, table) in Worlds)
        {
            for (var kept = 0; kept < table.Kept.Length; kept++)
            {
                var line = table.Lines[table.Stays + kept];
                Assert.That(table.SquadOf(table.Stays + kept), Is.EqualTo(-1));
                Assert.That(line.WhereWalked(77), Is.EqualTo(table.Kept[kept].WhereWalked(77)), $"seed {seed}");
                Assert.That(line.Kept, Is.False, $"seed {seed}");
            }

            foreach (var greet in table.Greets)
            {
                var (caller, place) = (table.Lines[greet.Caller].WhereWalked(greet.At), table.Kept[greet.Answerer].WhereWalked(greet.At));
                Assert.That((caller.At - place.At).Length(), Is.LessThan(4f), $"seed {seed}: line {greet.Caller} calls across the world at {greet.At}");
                Assert.That((caller.Doing, place.Doing), Is.EqualTo((WGDoing.Walk, WGDoing.Walk)));
                Assert.That(table.Meets.Where(meet => meet.Caller == greet.Caller || meet.Answerer == greet.Caller).Select(meet => Math.Abs(meet.At - greet.At)), Has.All.GreaterThan(7.9),
                    $"seed {seed}: line {greet.Caller} talks to two at once");
            }

            var greeted = table.Greets.Select(greet => greet.Answerer).Distinct().Count();
            TestContext.Out.WriteLine($"seed {seed}: {table.Greets.Length} good evenings a turn, on {greeted} of {table.Kept.Length} lines");
            Assert.That(greeted, Is.GreaterThan(table.Kept.Length / 2), $"seed {seed}");
        }
    }

    /// <summary>Beadles walk close together, and a chapel's squad is home when the hand is on it and gone after it when it has left.</summary>
    [Test]
    public void BeadlesWalkInSquads()
    {
        foreach (var (seed, plan, table) in Worlds)
        {
            for (var squad = 0; squad < WGCathedralTimetable.Squads; squad++)
            {
                var first = table.LineOf(squad);
                Assert.That(table.SquadOf(first), Is.EqualTo(squad));
                var men = table.Lines.Skip(first).Take(WGCathedralTimetable.SquadSize).ToArray();
                Assert.That(men[0].Stops.Select(stop => stop.Seconds), Has.All.GreaterThan(5f), $"seed {seed} squad {squad} has no rest");
                Assert.That(men[0].Length / WGTimetableLine.Pace + men[0].Stops.Sum(stop => stop.Seconds), Is.EqualTo((float) WGTimetableLine.Moving).Within(0.5f));
                for (var t = 0.0; t < WGTimetableLine.Moving; t += 3)
                {
                    var lead = men[0].WhereWalked(t).At;
                    Assert.That(men.Max(man => (man.WhereWalked(t).At - lead).Length()), Is.LessThan(5f), $"seed {seed} squad {squad} at {t}");
                }
            }

            for (var chapel = 0; chapel < 6; chapel++)
            {
                var lead = table.Lines[table.LineOf(chapel + 1)];
                var centre = new Vector2(plan.Chapels[chapel].Centre.X, plan.Chapels[chapel].Centre.Y);
                var stroke = TimeSpan.FromSeconds(chapel * WGCathedralBreath.Length + WGCathedralBreath.Stroke);
                Assert.That((lead.Where(stroke).At - centre).Length(), Is.LessThan(20f), $"seed {seed} chapel {chapel}");
                Assert.That((lead.Where(stroke + TimeSpan.FromSeconds(60)).At - centre).Length(), Is.GreaterThan(40f), $"seed {seed} chapel {chapel}");
                var back = Enumerable.Range(1, 6).First(n => (lead.Where(stroke + TimeSpan.FromSeconds(n * WGCathedralBreath.Length)).At - centre).Length() < 20f);
                Assert.That(back, Is.InRange(2, 3), $"seed {seed} chapel {chapel}");
            }
        }
    }

    /// <summary>Hounds run four together, on their own lines behind all the beadles', and the two packs are never on top of each other.</summary>
    [Test]
    public void HoundsRunInPacks()
    {
        foreach (var (seed, _, table) in Worlds)
        {
            var packs = Enumerable.Range(WGCathedralTimetable.Squads, WGCathedralTimetable.Packs).ToArray();
            foreach (var pack in packs)
            {
                var first = table.LineOf(pack);
                var hounds = Enumerable.Range(first, WGCathedralTimetable.PackSize).ToArray();
                Assert.That(hounds.Select(table.SquadOf), Has.All.EqualTo(pack));
                Assert.That(WGCathedralTimetable.IsPack(pack), Is.True);
                for (var t = 0.0; t < WGTimetableLine.Moving; t += 3)
                {
                    var lead = table.Lines[first].WhereWalked(t).At;
                    Assert.That(hounds.Max(hound => (table.Lines[hound].WhereWalked(t).At - lead).Length()), Is.LessThan(4f), $"seed {seed} pack {pack} at {t}");
                }
            }

            Assert.That(table.LineOf(packs[^1]) + WGCathedralTimetable.PackSize, Is.EqualTo(table.Stays));
            var apart = Enumerable.Range(0, (int) WGTimetableLine.Moving)
                .Count(t => (table.Lines[table.LineOf(packs[0])].WhereWalked(t).At - table.Lines[table.LineOf(packs[1])].WhereWalked(t).At).Length() > 30f);
            Assert.That(apart, Is.GreaterThan(WGTimetableLine.Moving * 0.7), $"seed {seed}");
        }
    }

    /// <summary>Stand anywhere by a road and people pass; it is never empty for long.</summary>
    [Test]
    public void TheRoadsAreWalked()
    {
        const int step = 2;
        foreach (var (seed, plan, table) in Worlds)
        {
            var steps = (int) WGTimetableLine.Moving / step;
            // Not the beadles, who are few in a small round.
            var places = table.Lines.Take(table.Beadles).Select(line => Enumerable.Range(0, steps).Select(t => line.WhereWalked(t * step).At).ToArray()).ToArray();
            var empty = 0;
            var spots = 0;
            var longest = 0;
            var gaps = new List<int>();
            foreach (var road in plan.Roads)
            {
                for (var i = 5; i < road.Line.Length; i += 20)
                {
                    spots++;
                    var run = 0;
                    for (var t = 0; t < steps; t++)
                    {
                        if (places.Any(line => Math.Abs(line[t].X - road.Line[i].X) < 10f && Math.Abs(line[t].Y - road.Line[i].Y) < 7f))
                        {
                            if (run > 0)
                                gaps.Add(run);
                            run = 0;
                            continue;
                        }

                        empty++;
                        run += step;
                        longest = Math.Max(longest, run);
                    }
                }
            }

            gaps.Sort();
            var share = empty / (float) (spots * steps);
            TestContext.Out.WriteLine($"seed {seed}: nobody in sight {share:P0}, usually for {gaps[gaps.Count / 2]} s, a tenth over {gaps[gaps.Count * 9 / 10]} s, at most {longest} s; {table.Meets.Length} meetings a turn");
            Assert.That(share, Is.LessThan(0.45f), $"seed {seed}");
        }
    }

    /// <summary>Somebody comes to sit before the viewport, and somebody goes through the door that stands by itself.</summary>
    [Test]
    public void PeopleComeToTheScenes()
    {
        var (visited, left) = (0, new List<string>());
        foreach (var (seed, plan, table) in Worlds)
        {
            foreach (var scene in plan.Sites.Where(site => site is { Kind: WGCathedralSiteKind.Scene, Map.Homes.Count: > 0 }))
            {
                var tile = scene.Heart + WGCathedralPlanner.Turn(scene.Map!.Homes[0], scene.Quarter);
                var spot = new Vector2(tile.X, tile.Y);
                if (table.Lines.Take(table.Beadles).Any(line => line.Way.Any(point => (point.At - spot).LengthSquared() < 0.01f)))
                    visited++;
                else
                    left.Add($"seed {seed}: {scene.Heart}, {scene.Map.Size}");
            }
        }

        Assert.That(visited, Is.GreaterThan(Worlds.Length));
        Assert.That(left, Has.Count.LessThanOrEqualTo(2), string.Join("; ", left));
    }

    /// <summary>A small world has one file and few people, and is drawn without trouble.</summary>
    [Test]
    public void ASmallWorldHasThemToo()
    {
        for (var seed = 1; seed <= 6; seed++)
        {
            var plan = WGCathedralPlanner.Plan(seed, 128, WGCathedralTestMaps.Maps);
            var table = WGTimetableBuilder.Build(plan, seed);
            Assert.That(table.Lines.Count(line => line.File >= 0), Is.EqualTo(16), $"seed {seed}");
            Assert.That(table.Lines.Count(line => line.File < 0), Is.GreaterThan(12), $"seed {seed}");
        }
    }

    [Test]
    public void SameSeedSameTable()
    {
        var plan = WGCathedralPlanner.Plan(3, Radius, WGCathedralTestMaps.Maps);
        var watch = Stopwatch.StartNew();
        var table = WGTimetableBuilder.Build(plan, 3);
        TestContext.Out.WriteLine($"Drawn in {watch.ElapsedMilliseconds} ms");
        var other = Worlds.First(world => world.Seed == 3).Table;
        for (var i = 0; i < table.Lines.Length; i++)
        {
            Assert.That(table.Lines[i].WhereWalked(100).At, Is.EqualTo(other.Lines[i].WhereWalked(100).At));
        }

        Assert.That(table.Meets, Is.EqualTo(other.Meets));
        Assert.That(table.Greets, Is.EqualTo(other.Greets));
    }
}
