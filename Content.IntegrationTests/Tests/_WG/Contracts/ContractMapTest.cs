#nullable enable
using System.Linq;
using System.Numerics;
using Content.Server._WG.Contracts;
using Content.Shared._WG.Contracts;
using Content.Shared._WG.Lattice;
using Content.Shared.Mind;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.Contracts;

/// <summary>
/// The board's map: a space offer posts the circle its site will be in and is placed inside it when taken, a run
/// carries the stations it goes through, and the board's state carries the stations to pin and the Lattice's bands.
/// </summary>
[TestFixture]
[TestOf(typeof(WGContractSystem))]
public sealed class ContractMapTest
{
    private const string Picket = "WGTestMapPicket";
    private const string Courier = "WGTestMapCourier";
    private const float MinDistance = 3000f;
    private const float MaxDistance = 5000f;

    [TestPrototypes]
    private const string Prototypes = $@"
- type: wgContract
  id: {Picket}
  contractor: WGContractorCaelPort
  category: Bounty
  tier: 1
  title: wg-contract-cael-errand-spares
  briefing: wg-contract-cael-errand-spares-brief
  reward: 500, 500
  minutes: 30
  weight: 0
  objective: !type:WGContractPicket
    encounters: [ WGContractTargetClaimJumper ]
    minDistance: 3000
    maxDistance: 5000
    stationClearance: 500

- type: wgContract
  id: {Courier}
  contractor: WGContractorCaelPort
  category: Delivery
  tier: 1
  title: wg-contract-cael-errand-spares
  briefing: wg-contract-cael-errand-spares-brief
  reward: 500, 500
  minutes: 30
  weight: 0
  objective: !type:WGContractCourier
    package: WGContractParcel
    from: Board
    to: Other
    destinations: [ WGContractorSevastopol ]
";

    [Test]
    public async Task OffersShowWhereTheirWorkIs()
    {
        // Dirty: the test builds stations the next test should not inherit.
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;
        var contracts = entMan.System<WGContractSystem>();
        var xforms = entMan.System<SharedTransformSystem>();

        EntityUid central = default, sevastopol = default, board = default, mob = default;
        var pickets = new System.Collections.Generic.List<int>();
        await server.WaitAssertion(() =>
        {
            central = ContractFlowTest.Station(server, map, Vector2.Zero, "Frontier");
            sevastopol = ContractFlowTest.Station(server, map, new Vector2(4000f, 0f), "Sevastopol");
            board = entMan.SpawnEntity("WGContractBoard", new EntityCoordinates(ContractFlowTest.Largest(server, central), 4.5f, 4.5f));
            mob = entMan.SpawnEntity("MobHuman", new EntityCoordinates(ContractFlowTest.Largest(server, central), 2.5f, 2.5f));
            // The sector's field, on the map the stations stand on, as the round's sector has it: one anchor and its threshold.
            var field = entMan.EnsureComponent<WGLatticeFieldComponent>(map.MapUid);
            field.Anchors.Add(new Vector2(3000f, 0f));
            field.Strengths.Add(1f);
            field.Thresholds.Add(0.05f);
            var minds = entMan.System<SharedMindSystem>();
            var mind = minds.CreateMind(pair.Player!.UserId, "Test Mapper");
            minds.TransferTo(mind.Owner, mob);
        });

        // A picket posts its circle: within the band round its contractor, as big as the band allows.
        await server.WaitAssertion(() =>
        {
            var centre = xforms.GetWorldPosition(ContractFlowTest.Largest(server, central));
            for (var i = 0; i < 5; i++)
            {
                var offer = contracts.PostOffer(Picket);
                Assert.That(offer, Is.Not.Null, "The picket was not posted.");
                Assert.That(offer!.Area, Is.Not.Null, "A space offer was posted with no area.");
                pickets.Add(offer.Id);
                Assert.That(offer.AreaRadius, Is.InRange(WGContractSystem.AreaMinRadius, WGContractSystem.AreaMaxRadius));
                Assert.That(offer.AreaRadius, Is.EqualTo(WGContractSystem.AreaRadius(MinDistance, MaxDistance, 1)).Within(0.01f));
                var distance = (offer.Area!.Value.Position - centre).Length();
                Assert.That(distance, Is.InRange(MinDistance, MaxDistance), "An area's middle lies outside its band.");

                var view = contracts.View(offer).Map;
                Assert.That(view, Is.Not.Null, "The offer sent no map shape.");
                Assert.That(view!.Centre, Is.EqualTo(offer.Area.Value.Position));
                Assert.That(view.Radius, Is.EqualTo(offer.AreaRadius));
            }
        });

        // Taken, its site lands inside the circle it posted.
        await server.WaitAssertion(() =>
        {
            var offer = contracts.PostOffer(Picket)!;
            var area = offer.Area!.Value;
            Assert.That(contracts.TryAccept(mob, offer.Id, board), Is.Null);
            Assert.That(offer.Site, Is.Not.Null, "The taken picket has no site.");
            Assert.That((offer.Site!.Value.Position - area.Position).Length(), Is.LessThanOrEqualTo(offer.AreaRadius + 1f),
                "The site was put outside the area the offer posted.");
        });

        // A run carries the stations it goes through, and the state the stations to pin.
        await server.WaitAssertion(() =>
        {
            var offer = contracts.PostOffer(Courier);
            Assert.That(offer, Is.Not.Null, "The courier run was not posted.");
            Assert.That(offer!.Area, Is.Null, "A run between stations was given a space area.");
            var route = contracts.View(offer).Map?.Route;
            Assert.That(route, Is.Not.Null.And.Count.EqualTo(2), "The run's map shape does not run between its two stations.");
            Assert.That((route![0] - xforms.GetWorldPosition(ContractFlowTest.Largest(server, central))).Length(), Is.LessThan(20f));
            Assert.That((route[1] - xforms.GetWorldPosition(ContractFlowTest.Largest(server, sevastopol))).Length(), Is.LessThan(20f));

            var state = contracts.State(mob);
            Assert.That(state.Map, Is.Not.Null, "The board's state has no map.");
            Assert.That(state.Map!.Stations.Count(s => s.Board), Is.EqualTo(1), "The public board's station was not pinned once.");
            Assert.That(state.Map.Stations.Any(s => (s.Position - route[1]).Length() < 1f), Is.True, "Sevastopol was not pinned.");
            // Read from the map the board's station stands on, not the station entity, which has none.
            var profile = server.ResolveDependency<IPrototypeManager>().Index<WGLatticeProfilePrototype>("WGDefault");
            Assert.That(state.Map.Bands, Has.Count.EqualTo(profile.Bands.Count), "The board's state has no Lattice bands.");
            // The field the client traces the edges from, and the Coda's garbling.
            Assert.That(state.Map.FieldAnchors, Is.EqualTo(new[] { new Vector2(3000f, 0f) }));
            Assert.That(state.Map.FieldStrengths, Is.EqualTo(new[] { 1f }));
            Assert.That(state.Map.Thresholds, Is.EqualTo(new[] { 0.05f }));
            Assert.That(state.Map.Reach, Is.EqualTo(profile.Reach));
            Assert.That(state.Map.Bands.Select(b => b.Garbled), Is.EqualTo(profile.Bands.Select(b => b.Garbled)));
            var shown = state.Offers.Where(o => pickets.Contains(o.Id)).ToList();
            Assert.That(shown, Has.Count.EqualTo(pickets.Count), "The posted pickets are not all on the board.");
            Assert.That(shown.All(o => o.Map?.Centre != null), Is.True, "An offered picket reached the board with no area.");
        });

        await pair.CleanReturnAsync();
    }
}
