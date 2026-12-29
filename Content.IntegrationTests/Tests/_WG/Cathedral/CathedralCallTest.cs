#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Tests._WG.ChatFormatting;
using Content.IntegrationTests.Tests._WG.Planets;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.People;
using Content.Server.Speech.Components;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.People;
using Robust.Shared.GameObjects;
using Robust.Shared.Localization;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>Calls and their other halves, whoever gives which.</summary>
[TestFixture]
[TestOf(typeof(WGCallSystem))]
public sealed class CathedralCallTest
{
    /// <summary>A pilgrim who is asked stops and gives the other half. A visitor who gives it is told to walk on, whatever their accent does to it.</summary>
    [Test]
    public async Task BothWays()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var watch = await CathedralNewsTest.Build(pair, 3);
        var ent = watch.Ent;
        var loc = server.ResolveDependency<ILocalizationManager>();
        var place = CathedralLawsTest.Quiet(watch);
        var viewer = await PlanetFixture.AttachViewer(pair, watch.Ground, watch.Centre + place);
        Assert.That(await watch.Until(() => ent.HasComponent<WGCathedralVisitorComponent>(viewer) && WGCathedralBreath.At(watch.Now) is > 3 and < 30, 90), Is.True);
        var said = new List<(EntityUid Who, string Words)>();
        var pilgrims = new List<EntityUid>();
        await server.WaitPost(() =>
        {
            ent.System<WGChatStyleObserver>().Spoke = words => said.Add((words.Source, words.Message));
            var table = ent.System<WGTimetableSystem>();
            var lines = Enumerable.Range(0, watch.Table.Table!.Beadles).Where(one => !watch.Table.Gone[one] && watch.Table.Bodies[one] == null).Take(4).ToList();
            foreach (var line in lines)
            {
                var one = table.Bring((watch.Ground, watch.Table), line, new EntityCoordinates(watch.Ground, watch.Centre + place + new Vector2(3f, 0f)))!.Value;
                table.Stand(one, watch.Now);
                pilgrims.Add(one);
            }
        });

        // One in ten keeps it to themselves, so each is asked until one has answered.
        for (var i = 0; i < pilgrims.Count && said.Count(one => pilgrims.Contains(one.Who)) == 0; i++)
        {
            await server.WaitPost(() =>
            {
                var number = 0;
                foreach (var one in pilgrims)
                {
                    watch.Put(one, place + (number++ == i ? new Vector2(2f, 0f) : new Vector2(9f, 0f)));
                }

                watch.Speak(viewer, "Who keeps the lamp?");
            });
            await PlanetFixture.RunWorldSeconds(pair, 2.5f);
        }

        await server.WaitAssertion(() =>
        {
            var answers = said.Where(one => pilgrims.Contains(one.Who)).ToList();
            Assert.That(answers.Select(one => one.Words), Does.Contain(loc.GetString("wg-cathedral-answer-1")), "Nobody has the other half of it.");
            var who = answers[0].Who;
            Assert.That(watch.News.Suspicion(who, viewer), Is.LessThan(WGSuspicion.Stranger));

            // Now the other way round, with a lisp.
            said.Clear();
            foreach (var one in pilgrims)
            {
                watch.Put(one, place + (one == who ? new Vector2(2f, 0f) : new Vector2(9f, 0f)));
                watch.News.Put(one, viewer, 0f);
            }

            ent.AddComponent<LizardAccentComponent>(viewer);
            watch.News.Raise(who, (viewer, ent.GetComponent<WGCathedralVisitorComponent>(viewer)), 20f);
            watch.News.Put(viewer, 8, who);
            watch.Speak(viewer, "Not since.");
        });
        await PlanetFixture.RunWorldSeconds(pair, 2.5f);
        await server.WaitAssertion(() =>
        {
            Assert.That(said.Where(one => one.Who == viewer).Select(one => one.Words), Has.Some.Not.EqualTo("Not since."), "They have no lisp.");
            Assert.That(said.Where(one => pilgrims.Contains(one.Who)).Select(one => one.Words), Does.Contain(loc.GetString("wg-cathedral-call-right")), "It isn't right with a lisp.");
            ent.System<WGChatStyleObserver>().Spoke = null;
        });
        await pair.CleanReturnAsync();
    }
}
