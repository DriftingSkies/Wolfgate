#nullable enable
using System.Collections.Generic;
using System.Numerics;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Server._WG.ShipTactics;
using Content.Shared._Mono.Company;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.NpcCrew;

/// <summary>A crew's gun holds fire while a ship it must spare is in its line; Reavers fire through strangers, never their own.</summary>
public sealed partial class WGCrewTest
{
    [Test]
    public async Task GunsHoldFireThroughBystandersUnlessHostileOrReckless()
    {
        var deck = await CreateDeck(new Vector2(500, 3900), 3, true);
        var target = await CreateDeck(new Vector2(600, 3900), 3, true);
        var bystander = await CreateDeck(new Vector2(550, 3900), 3, true);
        EntityUid gun = default;
        await Server.WaitAssertion(() =>
        {
            ConvoyCrew(deck, "WGCrewPilot", "line");
            gun = SEntMan.SpawnAttachedTo("WGTestCrewCannon", new EntityCoordinates(deck, new Vector2(1.5f, 1.5f)));
            for (var y = 0; y < 3; y++)
            {
                SEntMan.SpawnAttachedTo("WallSolid", new EntityCoordinates(bystander, new Vector2(1.5f, y + 0.5f)));
            }
        });
        await RunTicks(5);

        var gunners = Server.System<WGGunnerDutySystem>();
        var xforms = Server.System<SharedTransformSystem>();
        MapCoordinates At() => xforms.ToMapCoordinates(new EntityCoordinates(target, new Vector2(1.5f, 1.5f)));
        await Server.WaitAssertion(() =>
        {
            Assert.That(gunners.ClearGuns(deck, "line", new List<EntityUid> { gun }, target, At()), Is.Empty,
                "A ship in the line of fire is spared.");
            xforms.SetCoordinates(bystander, new EntityCoordinates(MapData.MapUid, new Vector2(550, 3950)));
        });
        await RunTicks(Ticks(0.6));
        await Server.WaitAssertion(() =>
        {
            Assert.That(gunners.ClearGuns(deck, "line", new List<EntityUid> { gun }, target, At()), Is.EquivalentTo(new[] { gun }),
                "With the line clear the gun fires.");
            xforms.SetCoordinates(bystander, new EntityCoordinates(MapData.MapUid, new Vector2(550, 3900)));
            Server.System<WGCrewAlertSystem>().ReportShipThreat(deck, "line", bystander);
        });
        await RunTicks(Ticks(0.6));
        await Server.WaitAssertion(() =>
        {
            Assert.That(gunners.ClearGuns(deck, "line", new List<EntityUid> { gun }, target, At()), Is.EquivalentTo(new[] { gun }),
                "A hostile ship in the way is no reason to hold fire.");
        });

        var reaver = await CreateDeck(new Vector2(500, 3800), 3, true);
        var prey = await CreateDeck(new Vector2(600, 3800), 3, true);
        var bystanderTwo = await CreateDeck(new Vector2(550, 3800), 3, true);
        EntityUid reaverGun = default;
        await Server.WaitAssertion(() =>
        {
            reaverGun = SEntMan.SpawnAttachedTo("WGTestCrewCannon", new EntityCoordinates(reaver, new Vector2(1.5f, 1.5f)));
            for (var y = 0; y < 3; y++)
            {
                SEntMan.SpawnAttachedTo("WallSolid", new EntityCoordinates(bystanderTwo, new Vector2(1.5f, y + 0.5f)));
            }

            SEntMan.EnsureComponent<Content.Shared._Mono.Company.CompanyComponent>(reaver).CompanyName = "WGAshfallReavers";
        });
        await RunTicks(5);
        await Server.WaitAssertion(() =>
        {
            var at = xforms.ToMapCoordinates(new EntityCoordinates(prey, new Vector2(1.5f, 1.5f)));
            Assert.That(gunners.ClearGuns(reaver, "line", new List<EntityUid> { reaverGun }, prey, at), Is.EquivalentTo(new[] { reaverGun }),
                "The Reavers fire through a stranger in the way.");
            SEntMan.EnsureComponent<CompanyComponent>(bystanderTwo).CompanyName = "WGAshfallReavers";
        });
        await RunTicks(Ticks(0.6));
        await Server.WaitAssertion(() =>
        {
            var at = xforms.ToMapCoordinates(new EntityCoordinates(prey, new Vector2(1.5f, 1.5f)));
            Assert.That(gunners.ClearGuns(reaver, "line", new List<EntityUid> { reaverGun }, prey, at), Is.Empty,
                "But not through one of their own.");

            // In close: beside the prey, out of the line but inside the blast.
            xforms.SetCoordinates(bystanderTwo, new EntityCoordinates(MapData.MapUid, new Vector2(600, 3815)));
            Assert.That(gunners.ClearGuns(reaver, "line", new List<EntityUid> { reaverGun }, prey, at), Is.Empty,
                "Nor at a target one of their own is alongside, looked at afresh each time.");
            xforms.SetCoordinates(bystanderTwo, new EntityCoordinates(MapData.MapUid, new Vector2(600, 3840)));
            Assert.That(gunners.ClearGuns(reaver, "line", new List<EntityUid> { reaverGun }, prey, at), Is.EquivalentTo(new[] { reaverGun }));

            // A battery stands in its hub's line of fire on purpose.
            xforms.SetCoordinates(bystanderTwo, new EntityCoordinates(MapData.MapUid, new Vector2(550, 3800)));
            Server.System<WGShipTacticsSystem>().SetGuard(bystanderTwo, reaver);
        });
        await RunTicks(Ticks(0.6));
        await Server.WaitAssertion(() =>
        {
            var at = xforms.ToMapCoordinates(new EntityCoordinates(prey, new Vector2(1.5f, 1.5f)));
            Assert.That(gunners.ClearGuns(reaver, "line", new List<EntityUid> { reaverGun }, prey, at), Is.EquivalentTo(new[] { reaverGun }),
                "A stronghold's hub is not silenced by its own battery.");
        });
    }

    /// <summary>The fragments of a crew's round spare the allies the round spares.</summary>
    [Test]
    public async Task FragmentsSpareTheAlliesTheirRoundDoes()
    {
        var deck = await CreateDeck(new Vector2(500, 3700), 3, true);
        await Server.WaitAssertion(() =>
        {
            var crew = ConvoyCrew(deck, "WGCrewDeckhand", "flak", new Vector2(0.5f, 0.5f));
            var mate = ConvoyCrew(deck, "WGCrewDeckhand", "flak", new Vector2(2.5f, 2.5f));
            var protection = Server.System<WGCrewFriendlyFireSystem>();
            var round = SEntMan.SpawnEntity(null, new MapCoordinates(new Vector2(520, 3700), MapData.MapId));
            var fragment = SEntMan.SpawnEntity(null, new MapCoordinates(new Vector2(520, 3700), MapData.MapId));
            protection.InheritFire(round, fragment);
            Assert.That(SEntMan.HasComponent<WGCrewShipFireComponent>(fragment), Is.False, "A round no crew fired passes nothing on.");

            var firing = SEntMan.EnsureComponent<WGCrewShipFireComponent>(round);
            firing.Crew = crew;
            firing.Launched = true;
            protection.InheritFire(round, fragment);
            Assert.That(protection.Protected(fragment, mate), Is.True);
        });
    }

    /// <summary>
    /// An outsider's call to arms sets a crew on a stranger, but not on a ship of its own faction, whatever crew
    /// profile each flies under, nor on one of its formation.
    /// </summary>
    [Test]
    public async Task ACallToArmsSetsNoCrewOnItsOwnSide()
    {
        var deck = await CreateDeck(new Vector2(500, 3600), 3, true);
        var kin = await CreateDeck(new Vector2(600, 3600), 3, true);
        var partner = await CreateDeck(new Vector2(700, 3600), 3, true);
        var stranger = await CreateDeck(new Vector2(800, 3600), 3, true);
        await Server.WaitAssertion(() =>
        {
            ConvoyCrew(deck, "WGCrewPilot", "call", new Vector2(1.5f));
            SEntMan.EnsureComponent<CompanyComponent>(deck).CompanyName = "TSF";
            SEntMan.EnsureComponent<CompanyComponent>(kin).CompanyName = "TSFCivilian";
            Server.System<WGCrewSetupSystem>().MarkProfile(deck, "WGCrewProfileTsf");
            Server.System<WGCrewSetupSystem>().MarkProfile(kin, "WGCrewProfileHauler");
            Server.System<WGCrewEscortSystem>().AddAlly(deck, partner);

            var alerts = Server.System<WGCrewAlertSystem>();
            alerts.ReportCall(deck, "call", kin);
            alerts.ReportCall(deck, "call", partner);
            Assert.That(alerts.GetHostileShips(deck, "call"), Is.Empty, "Nobody turns on his own at another's word.");
            alerts.ReportCall(deck, "call", stranger);
            Assert.That(alerts.GetHostileShips(deck, "call"), Is.EquivalentTo(new[] { stranger }));
        });
    }
}
