#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Pair;
using Content.IntegrationTests.Tests._WG.Planets;
using Content.Server._WG.Cathedral;
using Content.Server._WG.Cathedral.Laws;
using Content.Server._WG.Cathedral.Nave;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.People;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Nave;
using Content.Shared._WG.Cathedral.People;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>The fight in the nave: one hand a stroke, only while watched, and two ways to end it.</summary>
[TestFixture]
[TestOf(typeof(WGCathedralPrecentorSystem))]
public sealed class CathedralPrecentorTest
{
    private sealed record Nave(TestPair Pair, EntityUid Ground, EntityUid Viewer, WGCathedralNaveComponent Comp, WGCathedralLayerComponent Layer)
    {
        public IEntityManager Ent => Pair.Server.EntMan;
        public System.TimeSpan Now => Pair.Server.ResolveDependency<IGameTiming>().CurTime;
        public WGPrecentorComponent Precentor => Ent.GetComponent<WGPrecentorComponent>(Comp.Precentor!.Value);

        /// <summary>Runs until so many seconds into the breath, or into a third of one.</summary>
        public async Task Until(double into, double of = WGCathedralBreath.Length)
        {
            var wait = 0.0;
            await Pair.Server.WaitPost(() => wait = (into - WGCathedralBreath.At(Now) % of + of) % of);
            await PlanetFixture.RunWorldSeconds(Pair, (float) wait);
        }

        public void Hit(float amount, EntityUid? by = null)
        {
            var blunt = Pair.Server.ResolveDependency<IPrototypeManager>().Index<DamageTypePrototype>("Blunt");
            Ent.System<DamageableSystem>().TryChangeDamage(Comp.Precentor!.Value, new DamageSpecifier(blunt, amount), ignoreResistances: true, origin: by);
        }

        /// <summary>Stands the visitor somewhere, with their face to it.</summary>
        public void Put(Vector2 at)
        {
            var transform = Ent.System<SharedTransformSystem>();
            transform.SetCoordinates(Viewer, new EntityCoordinates(Ground, Layer.Centre + at));
            transform.SetLocalRotation(Viewer, (transform.GetWorldPosition(Comp.Precentor!.Value) - transform.GetWorldPosition(Viewer)).ToWorldAngle());
        }

        public List<EntityUid> Up()
        {
            var up = new List<EntityUid>();
            var all = Ent.EntityQueryEnumerator<WGRisenComponent>();
            while (all.MoveNext(out var uid, out var risen))
            {
                if (risen.LifeStage <= ComponentLifeStage.Running && !Ent.IsQueuedForDeletion(uid))
                    up.Add(uid);
            }

            return up;
        }

        /// <summary>The beadles who are in the nave, alive.</summary>
        public List<EntityUid> Beadles()
        {
            var table = Ent.GetComponent<WGTimetableComponent>(Ground);
            var transform = Ent.System<SharedTransformSystem>();
            return table.Bodies.Skip(table.Table!.LineOf(0)).Take(table.Mustered * WGCathedralTimetable.SquadSize)
                .Where(body => body is { } uid && Ent.EntityExists(uid) && Ent.System<MobStateSystem>().IsAlive(uid)
                               && Ent.GetComponent<TransformComponent>(uid).MapUid == Ground && WGCathedralNave.Contains(transform.GetWorldPosition(uid) - Layer.Centre))
                .Select(body => body!.Value).ToList();
        }

        /// <summary>A second at a time until something is so, for at most so long.</summary>
        public async Task<bool> Wait(System.Func<bool> so, int seconds)
        {
            for (var second = 0; second < seconds; second++)
            {
                var done = false;
                await Pair.Server.WaitPost(() => done = so());
                if (done)
                    return true;

                await PlanetFixture.RunWorldSeconds(Pair, 1f);
            }

            return false;
        }

        /// <summary>Nobody it wakes gets to whoever watches.</summary>
        public void Kill()
        {
            foreach (var uid in Up())
                Ent.System<MobStateSystem>().ChangeMobState(uid, MobState.Dead);
        }
    }

    private static async Task<Nave> Build(TestPair pair, int seed, bool patrols = false)
    {
        var (_, ground) = await CathedralWorldTest.Build(pair, seed);
        var entMan = pair.Server.EntMan;
        var layer = entMan.GetComponent<WGCathedralLayerComponent>(ground);
        var table = entMan.GetComponent<WGTimetableComponent>(ground);
        // There are fewer until the first people sit in the pews.
        await CathedralTestGround.Done(pair, () => table.Mustered >= 5);
        Assert.That(table.Mustered, Is.GreaterThanOrEqualTo(5), "No beadles were ever mustered.");
        // At the foot of the choir, to its left, with the whole of it in view.
        var viewer = await PlanetFixture.AttachViewer(pair, ground, layer.Centre + new Vector2(-2.5f, 3.5f));
        await PlanetFixture.RunWorldSeconds(pair, 1.5f);
        var nave = new Nave(pair, ground, viewer, entMan.GetComponent<WGCathedralNaveComponent>(ground), layer);
        await pair.Server.WaitPost(() =>
        {
            // Whoever has got up may reach them before the test sees to it.
            entMan.System<SharedGodmodeSystem>().EnableGodmode(viewer);
            nave.Put(new Vector2(-2.5f, 3.5f));
            // With nobody left to call in, nobody carries the visitor off before the fight is over.
            if (!patrols)
                System.Array.Fill(table.Gone, true, table.Table!.LineOf(0), WGCathedralTimetable.Squads * WGCathedralTimetable.SquadSize);
        });
        return nave;
    }

    /// <summary>Whoever is heard in the nave is looked at for a while, by as many as heard them. The third shot has them on their feet.</summary>
    [Test]
    public async Task TheyHear()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var nave = await Build(pair, 3);
        await nave.Until(10);
        await server.WaitAssertion(() =>
        {
            var visitor = nave.Ent.GetComponent<WGNaveVisitorComponent>(nave.Viewer);
            Assert.That(visitor.Until, Is.LessThan(nave.Now), "They look at somebody who stands still.");
            nave.Ent.System<WGCathedralNewsSystem>().Heard(nave.Viewer, WGSuspicion.Word, WGSuspicion.WordReach);
            Assert.That(visitor.Loud, Is.EqualTo(WGSuspicion.WordReach));
            Assert.That(visitor.Until, Is.GreaterThan(nave.Now), "Nobody hears a word in there.");

            var garrison = nave.Ent.System<WGCathedralGarrisonSystem>();
            for (var shot = 1; shot <= 3; shot++)
            {
                Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.Conducting), $"They stand up after {shot - 1} shots.");
                garrison.Noise(nave.Viewer, 1f);
            }

            Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.First), "They sleep through anything.");
            Assert.That(nave.Up(), Is.Not.Empty);
            nave.Kill();
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>First the one hand, then the other, then the robe, a stroke each. What nobody looks at was never touched.</summary>
    [Test]
    public async Task ByForce()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var nave = await Build(pair, 3);
        var strength = 0f;
        await nave.Until(10);
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Comp.Precentor, Is.Not.Null, "Nobody leads them.");
            Assert.That(nave.Precentor.Name, Is.Not.Empty);
            Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.Conducting));
            Assert.That(nave.Up(), Is.Empty);
            strength = nave.Precentor.Strength;
            nave.Hit(strength, nave.Viewer);
            Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.First));
            Assert.That(nave.Precentor.Left, Is.EqualTo(strength));
            Assert.That(nave.Precentor.Right, Is.Zero, "The far hand has it too.");
            Assert.That(nave.Precentor.LeftGone, Is.False, "It gives before the stroke.");
            Assert.That(nave.Up(), Has.Count.EqualTo(WGCathedralPrecentorSystem.AtOnce(WGCathedralNave.AtFirst)));
            // Whoever is on their feet is who sat there, and as it is sung nobody is there until they are back, or dead.
            var up = nave.Up()[0];
            var seat = nave.Ent.GetComponent<WGRisenComponent>(up).Seat;
            Assert.That(nave.Ent.GetComponent<WGFolkComponent>(up).Number, Is.EqualTo(nave.Ent.GetComponent<WGFolkComponent>(seat).Number));
            Assert.That(nave.Ent.GetComponent<WGFolkComponent>(seat).Away, Is.True);
            nave.Kill();
            Assert.That(nave.Ent.GetComponent<WGFolkComponent>(seat).Away, Is.False);
            Assert.That(nave.Comp.Count, Is.LessThan(WGCathedralNave.AtFirst), "Killing them empties no seats.");
            // Nobody looks.
            nave.Put(new Vector2(0.5f, -60f));
        });

        await nave.Until(1);
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Precentor.LeftGone, Is.False, "It gives with nobody there.");
            Assert.That(nave.Precentor.Left, Is.Zero, "What nobody saw is kept.");
            nave.Kill();
            nave.Put(new Vector2(-2.5f, 3.5f));
            nave.Hit(strength * 2f, nave.Viewer);
        });

        await nave.Until(WGCathedralBreath.Stroke - 1);
        await server.WaitPost(nave.Kill);
        await nave.Until(WGCathedralBreath.Stroke + 3);
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Precentor.LeftGone, Is.True, "It never gives.");
            Assert.That(nave.Precentor.RightGone, Is.False);
            Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.Second));
            Assert.That(nave.Layer.Silent, Is.EqualTo(WGChoirSides.Left));
            Assert.That(nave.Layer.Quick, Is.True);
        });

        // From the other side of it now; and there are three strokes in a breath.
        await nave.Until(2);
        EntityUid statue = default;
        var stone = 0f;
        await server.WaitPost(() =>
        {
            nave.Kill();
            nave.Put(new Vector2(3.5f, 3.5f));
            nave.Hit(strength, nave.Viewer);
            statue = nave.Ent.AllEntities<WGStrokeWatcherComponent>().First(one => one.Comp.Aisle).Owner;
            stone = Strike();
        });
        // The statues in the aisles walk at those as well, and can be hurt then.
        await nave.Until(WGCathedralNave.Third - 3.4, WGCathedralNave.Third);
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Layer.Quick, Is.True, "It is over already.");
            Assert.That(stone, Is.GreaterThan(0f));
            Assert.That(Strike(), Is.EqualTo(stone * 4f).Within(0.1f), "It is stone while it walks.");
        });
        await nave.Until(WGCathedralNave.Third - 0.5, WGCathedralNave.Third);
        await server.WaitAssertion(() =>
        {
            Assert.That(WGCathedralBreath.At(nave.Now), Is.LessThan(WGCathedralNave.Third + 1), "It waits for the world's stroke.");
            Assert.That(nave.Precentor.RightGone, Is.True);
            Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.Last));
            Assert.That(nave.Layer.Silent, Is.EqualTo(WGChoirSides.Both));
            Assert.That(nave.Layer.Quick, Is.False);
            Assert.That(nave.Comp.Count, Is.EqualTo(WGCathedralNave.AtFirst), "Not everybody is back in their seat.");
        });

        await nave.Until(WGCathedralNave.Third + 4);
        await server.WaitPost(() =>
        {
            nave.Kill();
            nave.Hit(strength, nave.Viewer);
        });
        await nave.Until(WGCathedralBreath.Stroke - 1);
        await server.WaitPost(() =>
        {
            nave.Kill();
            nave.Put(new Vector2(3.5f, 3.5f));
        });
        await nave.Until(WGCathedralBreath.Stroke + 3);
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Comp.Precentor, Is.Null, "It never falls.");
            Assert.That(nave.Ent.GetComponent<WGCathedralGridComponent>(nave.Ground).Silenced, Is.True, "The hymn goes on without it.");
        });
        await pair.CleanReturnAsync();
        return;

        // How much of a blow it takes.
        float Strike()
        {
            var taken = nave.Ent.GetComponent<DamageableComponent>(statue);
            var before = taken.TotalDamage;
            var blunt = server.ResolveDependency<IPrototypeManager>().Index<DamageTypePrototype>("Blunt");
            nave.Ent.System<DamageableSystem>().TryChangeDamage(statue, new DamageSpecifier(blunt, 8), origin: nave.Viewer);
            return (taken.TotalDamage - before).Float();
        }
    }

    /// <summary>Two squads come up the nave as soon as it is struck, wherever they were, and another after the next of the world's strokes.</summary>
    [Test]
    public async Task ItCallsPatrolsIn()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var nave = await Build(pair, 3, patrols: true);
        var garrison = nave.Ent.GetComponent<WGCathedralGarrisonComponent>(nave.Ground);
        await nave.Until(10);
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Beadles(), Is.Empty);
            nave.Hit(10f, nave.Viewer);
            nave.Kill();
            Assert.That(garrison.Squads.Count(squad => squad.Errand?.Door != null), Is.EqualTo(2), "It calls nobody.");
        });
        Assert.That(await nave.Wait(() => nave.Beadles().Count >= 2 * WGCathedralTimetable.SquadSize, 15), Is.True, $"They don't come: {nave.Beadles().Count} are there.");
        Assert.That(await nave.Wait(() => nave.Beadles().Count(beadle => Away(beadle) < 12f) >= WGCathedralTimetable.SquadSize, 25), Is.True,
            $"They stay by the doors: {string.Join(", ", nave.Beadles().Select(beadle => $"{Away(beadle):0}"))} tiles off.");
        await server.WaitAssertion(() =>
        {
            Assert.That(WGCathedralBreath.At(nave.Now), Is.LessThan(WGCathedralBreath.Stroke), "They wait for the bell.");
            foreach (var beadle in nave.Beadles())
                nave.Ent.System<MobStateSystem>().ChangeMobState(beadle, MobState.Dead);
            nave.Put(new Vector2(-2.5f, 3.5f));
        });

        await nave.Until(1);
        Assert.That(await nave.Wait(() => nave.Beadles().Count >= WGCathedralTimetable.SquadSize, 15), Is.True, "Nobody comes after the stroke.");
        await pair.CleanReturnAsync();
        return;

        float Away(EntityUid beadle)
        {
            var transform = nave.Ent.System<SharedTransformSystem>();
            return (transform.GetWorldPosition(beadle) - transform.GetWorldPosition(nave.Viewer)).Length();
        }
    }

    /// <summary>In the last verse it is enough to come in on one's turn.</summary>
    [Test]
    public async Task ByJoiningIn()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var nave = await Build(pair, 4);
        await nave.Until(WGCathedralBreath.Stroke - 2);
        await server.WaitPost(() =>
        {
            nave.Hit(nave.Precentor.Strength, nave.Viewer);
            nave.Kill();
        });
        await nave.Until(2);
        await server.WaitPost(() =>
        {
            Assert.That(nave.Precentor.LeftGone, Is.True);
            nave.Kill();
            nave.Put(new Vector2(3.5f, 3.5f));
            nave.Hit(nave.Precentor.Strength, nave.Viewer);
        });
        await nave.Until(WGCathedralNave.Third - 0.5, WGCathedralNave.Third);
        var wait = 0f;
        await server.WaitAssertion(() =>
        {
            Assert.That(nave.Precentor.Verse, Is.EqualTo(WGVerse.Last));
            nave.Kill();
            var part = nave.Ent.GetComponent<WGCathedralPlaceComponent>(nave.Viewer).Part;
            while (WGCathedralBreath.Turn(nave.Now + System.TimeSpan.FromSeconds(wait)) != part)
                wait += 0.5f;
        });
        await PlanetFixture.RunWorldSeconds(pair, wait + 1f);
        await server.WaitAssertion(() =>
        {
            nave.Kill();
            nave.Ent.System<Content.Server.Chat.Systems.ChatSystem>().TryEmoteWithChat(nave.Viewer, "WGHum", ignoreActionBlocker: true);
            Assert.That(nave.Precentor.Ending, Is.True, "They come in, and nothing comes of it.");
            Assert.That(nave.Layer.Closes(nave.Now), Is.True);
            Assert.That(nave.Comp.Successor, Is.EqualTo(nave.Ent.GetComponent<MetaDataComponent>(nave.Viewer).EntityName));
        });
        await nave.Until(WGCathedralBreath.Stroke + 1.5);
        await server.WaitAssertion(() => Assert.That(nave.Comp.Precentor, Is.Null, "It doesn't leave at the next stroke."));
        await pair.CleanReturnAsync();
    }
}
