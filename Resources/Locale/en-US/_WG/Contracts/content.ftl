## Contractors

wg-contractor-cael-port = Caelestinus Port Authority
wg-contractor-cael-port-desc = Moves the sector's mail and freight out of Caelestinus Central and pays on time.
wg-contractor-cael-marshals = Caelestinus Marshals
wg-contractor-cael-marshals-desc = Keeps the lanes around Central clear of the people who make them dangerous.
wg-contractor-mmc = Mieyo Manufacturing Concern
wg-contractor-mmc-desc = MMC Hokkaido buys ore by the crate and pays crews to keep claim jumpers away.
wg-contractor-sevastopol = Sevastopol Data Storage
wg-contractor-sevastopol-desc = Keeps the sector's records. It wants its data moved by hand and never read.
wg-contractor-stellar-blessing = Stellar Blessing Colony Board
wg-contractor-stellar-blessing-desc = A colony ship of UN civilians building a new settlement from nothing.
wg-contractor-halcyon = TSFMC Logistics Command
wg-contractor-halcyon-desc = Supplies the Marine Corps aboard the Halcyon and pays crews to hunt pirates.
wg-contractor-camelot = Camelot Harbourmaster
wg-contractor-camelot-desc = Keeps distant Freeport Camelot fed, fuelled and trading.
wg-contractor-anomalous-lab = Anomalous Lab Directorate
wg-contractor-anomalous-lab-desc = An independent research station that pays well for anything strange, intact and delivered.

## Bounty targets

wg-contract-target-skip = Bail jumper {$designation}
wg-contract-target-data-thief = Data thief {$designation}
wg-contract-target-claim-jumper = Claim jumpers {$designation}
wg-contract-target-smuggler = Smuggler {$designation}
wg-contract-target-raider-pair = Raider pair {$designation}
wg-contract-target-gunship = Raider gunship {$designation}
wg-contract-target-warlord = Warlord {$designation}

wg-contract-goods-anomaly-core = anomaly cores

## Caelestinus Port Authority

wg-contract-cael-parcel-run = Parcel run to {$destination}
wg-contract-cael-parcel-run-brief = {$count ->
    [one] A sealed parcel is waiting at the board for {$destination}.
   *[other] {$count} sealed parcels are waiting at the board for {$destination}.
} The cargo travels by hand, so any shuttle will do. {$count ->
    [one] Walk it aboard the station and it is signed for.
   *[other] Walk them aboard the station and they are signed for.
}

wg-contract-cael-priority-mail = Priority mail for {$destination}
wg-contract-cael-priority-mail-brief = {$count} priority parcels for {$destination}, {$km} km out. The clock is short and the addressees are impatient. A quick shuttle is worth more than a big one here.

wg-contract-cael-fragile = Fragile goods to {$destination}
wg-contract-cael-fragile-brief = {$count ->
    [one] A fragile parcel goes
   *[other] {$count} fragile parcels go
} to {$destination}. {$count ->
    [one] It is insured, so a deposit is taken against it. Try not to get into a fight with it in your bag.
   *[other] They are insured, so a deposit is taken against them. Try not to get into a fight with them in your bag.
}

wg-contract-cael-general-freight = General freight to {$destination}
wg-contract-cael-general-freight-brief = {$count} crates of general stores for {$destination}, {$km} km out. Load them at the board, fly them over and drag them aboard. You will need a hold or a lot of patience.

wg-contract-cael-inbound-freight = Freight pickup at {$origin}
wg-contract-cael-inbound-freight-brief = {$count} crates of machine parts are sitting at {$origin} with Central's name on them. Collect them there and bring them home to Caelestinus Central. You will need a hold.

wg-contract-cael-bulk-freight = Bulk freight to {$destination}
wg-contract-cael-bulk-freight-brief = {$count} crates of heavy equipment for {$destination}, {$km} km out. This is work for a real freighter. A light shuttle will crawl. A deposit is held against the cargo.

wg-contract-cael-luxury-convoy = Insured convoy to {$destination}
wg-contract-cael-luxury-convoy-brief = {$count} crates of luxury goods for {$destination}, worth more than most of the ships that will carry them. The insurer wants a large deposit and expects you to arrive. Bring an escort if you can.

wg-contract-cael-station-stores = Station stores for Central
wg-contract-cael-station-stores-brief = Central's maintenance crews are short of stock and need {$goods}. Fill the manifest parcel from the board and carry it anywhere aboard the station.

wg-contract-cael-medical-stock = Medical stock for Central
wg-contract-cael-medical-stock-brief = The infirmary is running low and needs {$goods}. Buy them, make them or find them, then fill the manifest parcel and carry it aboard Central.

## Caelestinus Marshals

wg-contract-marshal-skip = Bail jumper near {$home}
wg-contract-marshal-skip-brief = {$target} skipped a hearing and is drifting about {$km} km from {$home} in an unarmed shuttle. They won't fight, but they will run. Disable or destroy the shuttle, with guns or a boarding party.

wg-contract-marshal-smuggler = Smuggler run near {$home}
wg-contract-marshal-smuggler-brief = {$target} is moving contraband through the lanes around {$home} in a lightly armed runner. Expect them to run and to shoot back. Destroy the ship.

wg-contract-marshal-raiders = Raider pair near {$home}
wg-contract-marshal-raiders-brief = Two raiders are working a lane about {$km} km out from {$home}, firing on anyone who comes close. Both hulls have to go. Bring a gunboat or a friend.

wg-contract-marshal-gunship = Raider gunship near {$home}
wg-contract-marshal-gunship-brief = A Reaver gunship with a boarding crew is holding a lane about {$km} km out from {$home}. This needs an armed ship with a crew aboard. The Marshals take a deposit so they know you mean it.

wg-contract-marshal-warlord = Warlord sighted near {$home}
wg-contract-marshal-warlord-brief = {$target} is sitting about {$km} km out from {$home} in a heavy warship with a veteran crew. Only take this with a warship and a crew to match. Whatever is left of the hull is yours to claim.

wg-contract-marshal-evidence = Evidence recovery
wg-contract-marshal-evidence-brief = A smuggler's hulk has turned up about {$km} km out from {$home}. Its cargo manifest is evidence in a case the Marshals would like to close. Find it aboard the wreck and bring it to the board. The wreck may not be empty.

## Mieyo Manufacturing Concern

wg-contract-mmc-iron-quota = Iron quota for Hokkaido
wg-contract-mmc-iron-quota-brief = MMC's smelters want {$goods}. Mine it, fill the manifest parcel from the board and carry it aboard Hokkaido. Any mining shuttle can do this.

wg-contract-mmc-bulk-minerals = Bulk minerals for Hokkaido
wg-contract-mmc-bulk-minerals-brief = Hokkaido's process lines need {$goods}. Fill the manifest parcel and carry it aboard Hokkaido.

wg-contract-mmc-precious-ore = Precious ore for Hokkaido
wg-contract-mmc-precious-ore-brief = MMC is buying {$goods} above market. The metallic rocks further out hold the most. Fill the manifest parcel and carry it aboard Hokkaido.

wg-contract-mmc-plasma-ore = Plasma ore for Hokkaido
wg-contract-mmc-plasma-ore-brief = The refinery is starved of plasma and wants {$goods}. Fill the manifest parcel and carry it aboard Hokkaido.

wg-contract-mmc-lithium = Lithium contract
wg-contract-mmc-lithium-brief = MMC needs {$goods} for cell production, and lithium is scarce. Look for it in chromite asteroids. Fill the manifest parcel and carry it aboard Hokkaido.

wg-contract-mmc-rare-ore = Rare ore order
wg-contract-mmc-rare-ore-brief = An order straight from MMC's directors: {$goods}. Expect a long search. Fill the manifest parcel and carry it aboard Hokkaido.

wg-contract-mmc-refined = Refined stock for Hokkaido
wg-contract-mmc-refined-brief = MMC's fabricators want finished stock: {$goods}. Smelt it, buy it or print it. Fill the manifest parcel and carry it aboard Hokkaido.

wg-contract-mmc-machine-parts = Machine parts for Hokkaido
wg-contract-mmc-machine-parts-brief = {$count} crates of drill and conveyor parts are waiting at the board for Hokkaido, {$km} km out. You will need a hold.

wg-contract-mmc-claim-jumpers = Claim jumpers near Hokkaido
wg-contract-mmc-claim-jumpers-brief = {$target} have parked a gun-fitted hull on an MMC claim about {$km} km from Hokkaido, and they warn off anyone who comes near. Remove them. A lightly armed civilian ship can manage it if it keeps moving.

wg-contract-mmc-survey-recorder = Lost survey craft
wg-contract-mmc-survey-recorder-brief = An MMC survey craft went quiet about {$km} km out from Hokkaido. Recover the flight recorder from its wreck and bring it to Hokkaido.

## Sevastopol Data Storage

wg-contract-sev-data-courier = Data courier to {$destination}
wg-contract-sev-data-courier-brief = {$count ->
    [one] An encrypted data case is
   *[other] {$count} encrypted data cases are
} ready at Sevastopol for {$destination}. Collect the cargo there, carry it by hand and walk it aboard {$destination}.

wg-contract-sev-data-inbound = Archive transfer to Sevastopol
wg-contract-sev-data-inbound-brief = {$count ->
    [one] A data case at the board is
   *[other] {$count} data cases at the board are
} bound for Sevastopol's archive, {$km} km out. The cargo travels by hand, so any shuttle will do.

wg-contract-sev-secure-transfer = Secure transfer to {$destination}
wg-contract-sev-secure-transfer-brief = {$count} encrypted cases from Sevastopol to {$destination}, on a tight clock. The deposit covers what the data is worth to the wrong people. Don't stop for anything.

wg-contract-sev-server-racks = Server racks for Sevastopol
wg-contract-sev-server-racks-brief = {$count} crates of rack hardware are waiting at the board for Sevastopol, {$km} km out. You will need a hold.

wg-contract-sev-hardware = Hardware for Sevastopol
wg-contract-sev-hardware-brief = Sevastopol's technicians need {$goods}. Fill the manifest parcel from the board and carry it aboard Sevastopol.

wg-contract-sev-core-recovery = Data core recovery
wg-contract-sev-core-recovery-brief = A ship carrying Sevastopol storage cores broke up about {$km} km out from the station. Its telemetry says one core survived. Find it in the wreck and bring it home before someone else reads it.

wg-contract-sev-data-thief = Data thief near Sevastopol
wg-contract-sev-data-thief-brief = {$target} walked out of Sevastopol with an archive and is running in an unarmed shuttle with one hired gun. Stop the ship. The data is not to leave the sector.

## Stellar Blessing Colony Board

wg-contract-sb-colony-stores = Colony stores
wg-contract-sb-colony-stores-brief = The colony is short of {$goods}. Fill the manifest parcel from the board and carry it aboard the Stellar Blessing. It makes a good first contract, since the colony is next door to Central.

wg-contract-sb-construction = Building stock for the colony
wg-contract-sb-construction-brief = The colony is building out and needs {$goods}. Fill the manifest parcel and carry it aboard the Stellar Blessing.

wg-contract-sb-settler-mail = Settlers' mail to {$destination}
wg-contract-sb-settler-mail-brief = {$count ->
    [one] A parcel from the colonists is
   *[other] {$count} parcels from the colonists are
} waiting aboard the Stellar Blessing for {$destination}. The post travels by hand, so any shuttle will do.

wg-contract-sb-inbound-supplies = Supplies for the colony
wg-contract-sb-inbound-supplies-brief = {$count} crates of colony stores are waiting at the board. Haul them over to the Stellar Blessing. It is close, but the crates need a hold or a long drag.

wg-contract-sb-medical-relief = Medical relief from {$origin}
wg-contract-sb-medical-relief-brief = {$origin} has set aside {$count} crates of medical supplies for the colony. Collect them there and bring them to the Stellar Blessing.

wg-contract-sb-ore-quota = Ore for the colony foundry
wg-contract-sb-ore-quota-brief = The colony foundry wants {$goods}. Fill the manifest parcel and carry it aboard the Stellar Blessing.

wg-contract-sb-lost-shuttle = Missing colony shuttle
wg-contract-sb-lost-shuttle-brief = A colonists' shuttle went missing about {$km} km from the Stellar Blessing. Their families want to know what happened. Bring back its flight recorder.

## TSFMC Logistics Command

wg-contract-tsf-munitions = Munitions run to the Halcyon
wg-contract-tsf-munitions-brief = {$count} crates of munitions for the Halcyon, {$km} km out. They are heavy and make you a target. A deposit is held against the load.

wg-contract-tsf-reactor-parts = Reactor parts for the Halcyon
wg-contract-tsf-reactor-parts-brief = {$count} crates of reactor components for the Halcyon's engineers. Each crate is bulk cargo, so bring a freighter with a strong drive and a crew to load it.

wg-contract-tsf-dispatches = Sealed dispatches to {$destination}
wg-contract-tsf-dispatches-brief = {$count ->
    [one] A sealed dispatch
   *[other] {$count} sealed dispatches
} from the Halcyon for {$destination}. The clock is short. Collect {$count ->
    [one] it
   *[other] them
} aboard the Halcyon and carry {$count ->
    [one] it
   *[other] them
} by hand.

wg-contract-tsf-med-supply = Field medical supply
wg-contract-tsf-med-supply-brief = The Corps' medics need {$goods}. Fill the manifest parcel from the board and carry it aboard the Halcyon.

wg-contract-tsf-armour-stock = Armour stock for the Halcyon
wg-contract-tsf-armour-stock-brief = The Halcyon's fabricators want {$goods} for plating and munitions. Fill the manifest parcel and carry it aboard the Halcyon.

wg-contract-tsf-raiders = Pirate sweep
wg-contract-tsf-raiders-brief = Two raiders are preying on traffic about {$km} km from the Halcyon. The Corps would rather pay a contractor than divert a patrol. Destroy both.

wg-contract-tsf-gunship = Gunship interdiction
wg-contract-tsf-gunship-brief = A Reaver gunship with a boarding crew is about {$km} km out from the Halcyon. Take this only in an armed ship with a crew aboard. Destroy it.

wg-contract-tsf-recorder = Downed patrol recorder
wg-contract-tsf-recorder-brief = A patrol craft was lost about {$km} km out from the Halcyon. Command wants its flight recorder back before anyone else listens to it. Expect the wreck to be dangerous.

## Camelot Harbourmaster

wg-contract-camelot-provisions = Provisions for Camelot
wg-contract-camelot-provisions-brief = The freeport's galleys need {$goods}. Fill the manifest parcel from the board and carry it aboard Camelot, {$km} km out.

wg-contract-camelot-fuel = Reactor fuel for Camelot
wg-contract-camelot-fuel-brief = Camelot's reactors are running thin. Bring {$goods} in the manifest parcel and carry it aboard Camelot, {$km} km out.

wg-contract-camelot-scrap-stock = Repair stock for Camelot
wg-contract-camelot-scrap-stock-brief = Camelot's repair crews are short of {$goods}. Fill the manifest parcel and carry it aboard Camelot.

wg-contract-camelot-long-haul = Long haul to Camelot
wg-contract-camelot-long-haul-brief = {$count} crates of stores for Freeport Camelot, {$km} km out. It is a long trip through open space, so bring fuel and a hold.

wg-contract-camelot-exports = Camelot exports to {$destination}
wg-contract-camelot-exports-brief = {$count} crates of the freeport's finest exports are waiting at Camelot for {$destination}. Collect them at Camelot and deliver them with the seals intact.

wg-contract-camelot-parcel = Freeport mail to {$destination}
wg-contract-camelot-parcel-brief = {$count ->
    [one] A parcel at Camelot is
   *[other] {$count} parcels at Camelot are
} addressed to {$destination}. The post travels by hand.

wg-contract-camelot-smuggler = Smuggler near Camelot
wg-contract-camelot-smuggler-brief = {$target} has been undercutting the freeport's traders with stolen goods. They fly a light runner near Camelot and will shoot back. Destroy the ship.

wg-contract-camelot-manifest = Lost freighter's manifest
wg-contract-camelot-manifest-brief = A freighter bound for Camelot never arrived. Its wreck is about {$km} km out. Recover the cargo manifest for the insurers and bring it to Camelot.

## Anomalous Lab Directorate

wg-contract-lab-samples = Sample courier to {$destination}
wg-contract-lab-samples-brief = {$count ->
    [one] A sealed sample case
   *[other] {$count} sealed sample cases
} from the Anomalous Lab for {$destination}. Collect the cargo at the Lab and carry it by hand. {$count ->
    [one] It hums.
   *[other] They hum.
} That is normal.

wg-contract-lab-instruments = Instruments for the Lab
wg-contract-lab-instruments-brief = {$count} crates of instruments and reagents are waiting at the board for the Anomalous Lab, {$km} km out. You will need a hold.

wg-contract-lab-cores = Anomaly cores wanted
wg-contract-lab-cores-brief = The Lab wants {$goods}, of any kind, as long as they are intact. Fill the manifest parcel from the board and carry it aboard the Anomalous Lab.

wg-contract-lab-fragments = Artifact fragments wanted
wg-contract-lab-fragments-brief = The Lab is piecing an artifact back together and needs {$goods}. Salvage turns them up. Fill the manifest parcel and carry it aboard the Anomalous Lab.

wg-contract-lab-materials = Lab materials
wg-contract-lab-materials-brief = The Lab's fabricators need {$goods}. Fill the manifest parcel and carry it aboard the Anomalous Lab.

wg-contract-lab-exotic-ore = Exotic ore for the Lab
wg-contract-lab-exotic-ore-brief = The Lab is paying for {$goods}. The far belts are the place to look. Fill the manifest parcel and carry it aboard the Anomalous Lab.

wg-contract-lab-anomaly-sample = Anomalous wreck
wg-contract-lab-anomaly-sample-brief = Something in a wreck about {$km} km from the Lab is giving off readings it should not. Recover the sample canister and bring it to the Lab. Handle it with care.

## Escort runs

wg-contract-escort-quiet = Trader {$designation}
wg-contract-escort-light = Freighter {$designation}
wg-contract-escort-heavy = Convoy freighter {$designation}

wg-contract-cael-escort-trader = Shepherd a trader to {$destination}
wg-contract-cael-escort-trader-brief = A nervous independent trader won't fly to {$destination} ({$km} km) alone. Meet {$target} at the rendezvous near {$home} and stay with it until it docks. Nobody is known to be after it, so any ship will do.

wg-contract-cael-escort-freighter = Freighter escort to {$destination}
wg-contract-cael-escort-freighter-brief = {$target} is carrying Port Authority freight to {$destination}, {$km} km out, and a raider has been seen on that lane. Meet it at the rendezvous and see it safely there. It will wait for you. A light gunboat can handle this.

wg-contract-cael-escort-convoy = Convoy escort to {$destination}
wg-contract-cael-escort-convoy-brief = A heavy freighter bound for {$destination} has drawn a two-ship raid: one raider early and a gunship later. Bring a crew and something with real guns. The freighter must arrive.

wg-contract-mmc-escort-ore-hauler = Ore hauler escort to {$destination}
wg-contract-mmc-escort-ore-hauler-brief = An MMC ore hauler is taking a load to {$destination}, and the pirates know it. Meet {$target} near Hokkaido and keep it alive until it docks.

wg-contract-camelot-escort-trader = Freeport trader escort to {$destination}
wg-contract-camelot-escort-trader-brief = A Camelot trader is making the long run to {$destination} ({$km} km) with a raider on its tail. Meet it near the freeport and bring it in.

wg-contract-tsf-escort-supply = Corps supply convoy to {$destination}
wg-contract-tsf-escort-supply-brief = A Marine Corps supply freighter is bound for {$destination}, and two raiders are after it. The Corps would rather pay you than pull a patrol. Bring a crewed gunship.

## Faction boards

wg-contractor-tsf-requisitions = TSF Naval Requisitions
wg-contractor-tsf-requisitions-desc = Posts work for the UN fleet and its people, paid in thalers and UN military credits.
wg-contractor-ussp-commissariat = USSP Commissariat
wg-contractor-ussp-commissariat-desc = Posts the freeport's own needs for its citizens, at good rates.
wg-contractor-pdv-quartermaster = PDV Quartermaster
wg-contractor-pdv-quartermaster-desc = Wants prizes and stores brought to Helios and pays in thalers and data chits.

wg-contract-tsf-faction-patrol = Lane patrol near the Halcyon
wg-contract-tsf-faction-patrol-brief = Naval Requisitions wants {$target} cleared off a UN patrol lane about {$km} km from the Halcyon. UN personnel and civilians only. Paid in thalers and UN military credits.

wg-contract-tsf-faction-sweep = Pirate sweep for the Navy
wg-contract-tsf-faction-sweep-brief = Two raiders have been hitting UN traffic about {$km} km out. Destroy both. UN personnel and civilians only. Paid in thalers and UN military credits.

wg-contract-tsf-faction-materiel = War materiel for the Halcyon
wg-contract-tsf-faction-materiel-brief = The Corps needs {$goods}. Fill the manifest parcel and carry it aboard the Halcyon. UN personnel and civilians only. Paid in thalers and UN military credits. The Dynasty and the Commissariat will hear who supplied it.

wg-contract-tsf-faction-colony-run = Navy stores to the colony
wg-contract-tsf-faction-colony-run-brief = {$count} crates of Navy stores are waiting aboard the Halcyon for the Stellar Blessing colony. Collect them there and haul them over. UN personnel and civilians only. Paid in thalers and UN military credits.

wg-contract-tsf-faction-convoy = UN convoy escort
wg-contract-tsf-faction-convoy-brief = A UN freighter is bound for {$destination}, and a raider is waiting for it. Meet it near the Halcyon and see it safely there. UN personnel and civilians only. Paid in thalers and UN military credits.

wg-contract-tsf-faction-recorder = Lost patrol recorder
wg-contract-tsf-faction-recorder-brief = A UN patrol craft went down about {$km} km from the Halcyon. Bring its flight recorder back before the Dynasty finds it. UN personnel and civilians only. Paid in thalers and UN military credits.

wg-contract-ussp-faction-rations = Rations for the freeport
wg-contract-ussp-faction-rations-brief = The Commissariat needs {$goods} for the freeport's canteens. Fill the manifest parcel and carry it aboard Camelot. For USSP citizens only.

wg-contract-ussp-faction-reactor = Reactor fuel for the freeport
wg-contract-ussp-faction-reactor-brief = Camelot's reactors run on what its citizens bring, and they need {$goods}. Fill the manifest parcel and carry it aboard Camelot. For USSP citizens only. The UN won't like it.

wg-contract-ussp-faction-defence = Defend the freeport lanes
wg-contract-ussp-faction-defence-brief = Two raiders are preying on ships making for Camelot, about {$km} km out. Destroy both. The Commissariat pays its own well. For USSP citizens only.

wg-contract-ussp-faction-smugglers = Smuggler undercutting the freeport
wg-contract-ussp-faction-smugglers-brief = {$target} is undercutting the freeport's traders. Destroy the ship. For USSP citizens only.

wg-contract-ussp-faction-convoy = Freeport convoy escort
wg-contract-ussp-faction-convoy-brief = A freeport freighter is making the long run to {$destination} ({$km} km), and a raider is waiting for it. Meet it near Camelot and bring it through. For USSP citizens only.

wg-contract-pdv-faction-prize = Prize near Helios
wg-contract-pdv-faction-prize-brief = {$target} is sitting about {$km} km from Helios with a hold worth taking. Take the ship. Dynasty crews only. Paid in thalers and data chits.

wg-contract-pdv-faction-rivals = Rival raiders on Dynasty ground
wg-contract-pdv-faction-rivals-brief = Two raiders who answer to nobody are hunting near Helios, about {$km} km out. Show them whose ground it is. Dynasty crews only. Paid in thalers and data chits.

wg-contract-pdv-faction-armoury = Stores for the Helios armoury
wg-contract-pdv-faction-armoury-brief = The Quartermaster wants {$goods}. Fill the manifest parcel and carry it aboard Helios. Dynasty crews only. Paid in thalers and data chits. The UN fleet will remember who armed the Vanguard.

wg-contract-pdv-faction-salvage = Plunder recovery
wg-contract-pdv-faction-salvage-brief = A freighter's wreck is drifting about {$km} km from Helios. Its cargo manifest says where the rest of the convoy went. Bring it to Helios. Dynasty crews only. Paid in thalers and data chits.

## Crew work: quotas too big for one shuttle, priced for a crew.

wg-contract-mmc-bulk-ore = Bulk ore run for Hokkaido
wg-contract-mmc-bulk-ore-brief = MMC is short of feedstock for a full smelter shift and wants {$goods}. That is too much for one miner. Bring a crew, fill the manifest parcel from the board and carry it aboard Hokkaido.
wg-contract-mmc-deep-core = Deep core haul
wg-contract-mmc-deep-core-brief = A forward contract MMC can't fill from its own claims: {$goods}. It needs a crew of two working rock together. Fill the manifest parcel and carry it aboard Hokkaido.
wg-contract-mmc-strip-claim = Strip a claim for MMC
wg-contract-mmc-strip-claim-brief = MMC has bought out a claim and wants it stripped bare before the lease runs out: {$goods}. It is work for a full mining crew. Fill the manifest parcel and carry it aboard Hokkaido.
wg-contract-sb-foundation = Foundation pour for the colony
wg-contract-sb-foundation-brief = The Colony Board is laying a new habitat deck and needs {$goods} all at once. Buy, print or refine them as a crew, then fill the manifest parcel and carry it aboard the Stellar Blessing.
wg-contract-sb-colony-ore = Colony ore drive
wg-contract-sb-colony-ore-brief = The colony's fabricators run on raw ore, and they have nearly run out. As a crew, fill the manifest parcel with {$goods} and carry it aboard the Stellar Blessing.
wg-contract-tsf-faction-ore = Fleet ore requisition
wg-contract-tsf-faction-ore-brief = Naval Requisitions needs {$goods} for the fleet's yards. Fill the manifest parcel and carry it aboard the Halcyon. Crew work, for UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-ussp-faction-ore = Commissariat ore quota
wg-contract-ussp-faction-ore-brief = The Commissariat sets the quota, and the Freeport Guard meets it. This one calls for {$goods}. Fill the manifest parcel and carry it aboard Camelot. Crew work, for USSP citizens only.

## Science: anomaly surveys.

wg-contract-lab-survey = Anomaly survey
wg-contract-lab-survey-brief = Survey drones picked up {$count ->
        [one] an anomaly
       *[other] {$count} anomalies
    } aboard a derelict about {$km} km from the Lab. Fly out and scan {$count ->
        [one] it
       *[other] each one
    } with an anomaly scanner before {$count ->
        [one] it collapses
       *[other] any of them collapse
    }. Scanners are in the contractor tool loadout and on any protolathe.
wg-contract-lab-infested-hulk = Infested hulk survey
wg-contract-lab-infested-hulk-brief = A hulk about {$km} km from the Lab has gone over to flesh, and {$count} anomalies are feeding whatever crawls around in there. Bring a crew, cut through the infestation and scan every anomaly aboard before one goes critical.
wg-contract-lab-xeno-nest = Xeno nest survey
wg-contract-lab-xeno-nest-brief = The Directorate has found a xeno nest grown around {$count} anomalies, about {$km} km from the Lab. It wants readings from every one of them, and the nest will not make that easy. Bring an armed crew of three or more.
wg-contract-lab-live-egg = Live xeno egg
wg-contract-lab-live-egg-brief = The Directorate wants a live xenonid egg from Aerumna's hive. Print a stasis case at an autolathe and seal a dormant egg inside. Keep its cell charged all the way to the Lab, because if the power fails, the egg hatches.
wg-contract-sev-signal-survey = Signal source survey
wg-contract-sev-signal-survey-brief = Sevastopol's arrays are picking up interference from a derelict about {$km} km out. Scan the {$count ->
        [one] anomaly
       *[other] {$count} anomalies
    } aboard with an anomaly scanner, so the archive can filter it out. Carp have been seen around it.
wg-contract-tsf-faction-anomaly = Anomalous contact
wg-contract-tsf-faction-anomaly-brief = A patrol logged {$count} anomalies and hostile life aboard a derelict about {$km} km from the Halcyon. Naval Intelligence wants every one scanned before they destabilise. Crew work, for UN personnel and civilians only. Paid in thalers and UN military credits.

## Tows: bring a derelict hull in.

wg-contract-cael-clear-lane = Clear a derelict from the lanes
wg-contract-cael-clear-lane-brief = A dead hull is drifting about {$km} km out from Central, right across an approach lane. The Port Authority wants it towed in whole, so it can be broken up. You must carry a coil of rope and a tether installer to sign this contract.
wg-contract-sb-scrap-hull = Scrap hull for the colony
wg-contract-sb-scrap-hull-brief = The colony's recyclers can turn a wreck into hull plating. Tow the derelict about {$km} km out from the Stellar Blessing back to the colony. Carp have been nesting in it. You must carry a coil of rope and a tether installer to sign this contract.
wg-contract-mmc-hauler-hull = Recover a lost ore hauler
wg-contract-mmc-hauler-hull-brief = One of MMC's haulers lost power about {$km} km from Hokkaido, and its crew got out. MMC wants the hull back for a refit. Tow it to Hokkaido intact. You must carry a coil of rope and a tether installer to sign this contract.
wg-contract-camelot-prize-hull = Prize hull for Camelot
wg-contract-camelot-prize-hull-brief = The Harbourmaster has a buyer for a hull drifting about {$km} km from Camelot, if someone can bring it in. Something has taken root aboard. Bring a crew, clear out whatever is aboard and tow the hull into the harbour. You must carry a coil of rope and a tether installer to sign this contract.

## Who each contractor works for, shown with every contract.

wg-contractor-cael-port-employer = the Caelestinus Central administration
wg-contractor-cael-marshals-employer = Caelestinus Central's law enforcement
wg-contractor-mmc-employer = the Mieyo Manufacturing Concern, a mining company
wg-contractor-sevastopol-employer = Sevastopol Data Storage, an independent data haven
wg-contractor-stellar-blessing-employer = the Stellar Blessing, a UN civilian colony
wg-contractor-halcyon-employer = the United Nations Trans-Solar Marine Corps
wg-contractor-camelot-employer = Freeport Camelot, a USSP port
wg-contractor-anomalous-lab-employer = the Anomalous Lab, an independent research station
wg-contractor-tsf-requisitions-employer = the United Nations Trans-Solar Navy (UN personnel and civilians only)
wg-contractor-ussp-commissariat-employer = the USSP (USSP citizens only)
wg-contractor-pdv-quartermaster-employer = the PDV, the Dynasty's Vanguard (Dynasty crews only)

## Second batch.

wg-contract-halcyon-pouch = Diplomatic pouch to Camelot
wg-contract-halcyon-pouch-brief = The Marine Corps has a sealed pouch for the Harbourmaster at Camelot, {$km} km away, and wants it carried by someone out of uniform. Deliver it unopened. The Commissariat watches who carries UN mail.
wg-contract-camelot-pouch = Diplomatic pouch to the Halcyon
wg-contract-camelot-pouch-brief = The Harbourmaster has a sealed pouch for the Halcyon, {$km} km away, and wants a neutral courier. Deliver it unopened. Naval Requisitions keeps a list of who runs errands for the freeport.
wg-contract-camelot-fuel-relay = Plasma relay from Hokkaido
wg-contract-camelot-fuel-relay-brief = Camelot's reactors are running lean. Collect {$count} crates of plasma canisters at {$origin} and haul them {$km} km to the freeport. They are heavy, so bring a ship with a hold.
wg-contract-sb-livestock = Livestock for the colony farms
wg-contract-sb-livestock-brief = The colony's farm decks are ready for animals. Collect {$count} livestock crates from the board and haul them to the Stellar Blessing, {$km} km away. Keep them warm and pressurised.
wg-contract-sb-seed-bank = Seed bank for the colony
wg-contract-sb-seed-bank-brief = The colony is building a seed bank and wants variety: {$goods}. Buy, grow or trade for them, then fill the manifest parcel and carry it aboard the Stellar Blessing.
wg-contract-sev-electronics = Circuit boards for Sevastopol
wg-contract-sev-electronics-brief = Sevastopol is expanding its archive and needs {$goods}. Print or salvage them, then fill the manifest parcel and carry it aboard Sevastopol.
wg-contract-halcyon-shipwright = Shipwright order for the Halcyon
wg-contract-halcyon-shipwright-brief = The Halcyon's yards are refitting patrol craft and need {$goods}. Fill the manifest parcel and carry it aboard the Halcyon.
wg-contract-halcyon-pirate-cull = Pirate cull
wg-contract-halcyon-pirate-cull-brief = A raider pack has spread itself thin over the lanes about {$km} km from the Halcyon: four light ships, each on its own. The Marine Corps pays for all four. Hunt them down one by one before they regroup.
wg-contract-cael-repossession = Repossession
wg-contract-cael-repossession-brief = A ship registered at Central left dock without settling its berthing fees or its loan. It was last seen about {$km} km out. The Port Authority wants {$target} disabled or destroyed before Camelot's fences can buy it.
wg-contract-marshals-smuggler-convoy = Smuggler convoy
wg-contract-marshals-smuggler-convoy-brief = Two smugglers are running cargo together about {$km} km from Central. A fast lead ship will try to slip away while an armed wing covers it. The Marshals want both stopped.
wg-contract-marshals-ace = Ace hunt
wg-contract-marshals-ace-brief = A veteran pilot in a fast light ship has been raiding traffic about {$km} km from Central, and runs from anything that can fight back. Catch {$target} and destroy it. Bring something quick.
wg-contract-mmc-motherlode = Motherlode order
wg-contract-mmc-motherlode-brief = MMC has signed a long contract and needs a mountain of ore: {$goods}. You have most of a shift to deliver it. Bring a crew, a big hold and plenty of drills, then carry the full manifest parcel aboard Hokkaido.
wg-contract-mmc-annual-quota = Quota due
wg-contract-mmc-annual-quota-brief = MMC's standing quota falls due this shift, and the company is short by {$goods}. It is the biggest job on the board, priced for a full mining crew working all shift. Carry the full manifest parcel aboard Hokkaido.
wg-contract-tsf-faction-ammo = Ammunition drive
wg-contract-tsf-faction-ammo-brief = Naval Requisitions is stocking the fleet's magazines and wants {$goods}. Fill the manifest parcel and carry it aboard the Halcyon. UN personnel and civilians only. Paid in thalers and UN military credits. The freeport and Helios won't thank you for it.
wg-contract-ussp-faction-ammo = Ammunition drive
wg-contract-ussp-faction-ammo-brief = The Commissariat is arming the Freeport Guard and wants {$goods}. Fill the manifest parcel and carry it aboard Camelot. For USSP citizens only. The UN keeps count of who arms the freeport.

wg-contract-goods-seeds = seed packets
wg-contract-goods-machine-boards = machine circuit boards
wg-contract-goods-computer-boards = computer circuit boards
wg-contract-goods-ammo = full magazines or ammo boxes

wg-contract-target-smuggler-convoy = Smuggler convoy {$designation}
wg-contract-target-ace = Ace {$designation}
wg-contract-target-repossession = Unpaid ship {$designation}
wg-contract-target-pirate-cull = Raider pack {$designation}

wg-contract-marshals-black-box = Black box from an infested hulk
wg-contract-marshals-black-box-brief = A shuttle that went missing near Central has turned up about {$km} km out, overrun by flesh. The Marshals want its flight recorder for the inquiry. Cut your way in, recover the recorder and bring it to the board at Central.
wg-contract-tsf-faction-hull = Warship hull for the Halcyon
wg-contract-tsf-faction-hull-brief = Naval Requisitions has found a wrecked warship hull about {$km} km from the Halcyon and wants it brought in for study. Crew work, for UN personnel and civilians only. You must carry a coil of rope and a tether installer to sign this contract. Paid in thalers and UN military credits.

## Contracts on the new objectives.

wg-contract-cael-mail-sweep = Mail sweep
wg-contract-cael-mail-sweep-brief = A sack of mail is bound for {$count} stations around the sector. Each parcel is addressed to its own station, so walk each one aboard where it belongs. The whole run is about {$km} km.
wg-contract-cael-lane-survey = Lane survey
wg-contract-cael-lane-survey-brief = The Port Authority is re-charting the approach lanes. Fly within range of {$count} survey points out from Central, and the readings log themselves. Any ship will do.
wg-contract-cael-beacon = Relight a nav beacon
wg-contract-cael-beacon-brief = A navigation beacon on a derelict about {$km} km from Central has gone dark. Weld it whole and fit a fresh power cell. Once it is broadcasting, the derelict jumps away on its own.
wg-contract-marshals-carp-nests = Carp nest clearing
wg-contract-marshals-carp-nests-brief = Carp are nesting in a wreck about {$km} km from Central, and the nests keep spawning more. Destroy every nest aboard. Expect company.
wg-contract-marshals-inspection = Customs inspection
wg-contract-marshals-inspection-brief = A ship flagged for smuggling has stopped dead about {$km} km from Central. Board it, find the crate with the doctored manifest and inspect it. Its crew will not welcome you.
wg-contract-marshals-lieutenant = Reaver lieutenant
wg-contract-marshals-lieutenant-brief = A Reaver lieutenant and their wingman are running raids about {$km} km from Central. Take them down. The Marshals expect the lieutenant's logs to point to whoever gives the orders.
wg-contract-marshals-warlord-chain = The lieutenant's warlord
wg-contract-marshals-warlord-chain-brief = The lieutenant's logs gave up their warlord's position, about {$km} km from Central. This offer is held for your crew alone, and it will not wait long. Bring a crewed warship.
wg-contract-lab-artifact = Live artifact recovery
wg-contract-lab-artifact-brief = A derelict about {$km} km from the Lab holds a live xenoarchaeology artifact. Recover it and bring it aboard the Lab. Every node you unlock on it before delivery adds to the pay.
wg-contract-lab-gravity-readings = Gravity readings
wg-contract-lab-gravity-readings-brief = The Directorate wants gravity readings from {$count} points in open space near the Lab. Fly within range of each, and the instruments do the rest.
wg-contract-lab-twin-survey = Twin derelict survey
wg-contract-lab-twin-survey-brief = Two derelicts drifting side by side about {$km} km from the Lab share {$count} anomalies between them. Scan every one before any of them collapse. Bring a crew.
wg-contract-sev-archive-pull = Archive pull
wg-contract-sev-archive-pull-brief = A derelict about {$km} km out still holds an intact archive. Stand by its terminal while it downloads, because the download only runs with someone beside it. Whatever lives aboard will come for you in waves.
wg-contract-sev-deep-archive = Deep archive recovery
wg-contract-sev-deep-archive-brief = A derelict about {$km} km out holds a long download, and the xenos nesting aboard will attack while it runs. Hold the terminal as a crew until the archive is copied.
wg-contract-sev-debris-charting = Debris charting
wg-contract-sev-debris-charting-brief = Sevastopol is charting debris fields for its maps. Fly within range of {$count} points out from the station to log each one.
wg-contract-sb-carp-nests = Carp nests near the colony
wg-contract-sb-carp-nests-brief = Carp keep coming at the colony's shuttles from a wreck about {$km} km out. Destroy every nest aboard it.
wg-contract-halcyon-beacon = Restore a patrol beacon
wg-contract-halcyon-beacon-brief = One of the Marine Corps' patrol beacons is down, on a derelict about {$km} km from the Halcyon. Weld it whole and fit a power cell. The derelict jumps away once the beacon is broadcasting.
wg-contract-halcyon-fleet-salvage = Fleet salvage operation
wg-contract-halcyon-fleet-salvage-brief = A battle wreck about {$km} km from the Halcyon needs a full salvage crew. Scan its {$count} anomalies, bring its flight recorder to the Halcyon and tow the hull home. You must carry a coil of rope and a tether installer to sign this contract.

## Fifth batch.

wg-contract-ussp-faction-mail = Citizens' mail to Camelot
wg-contract-ussp-faction-mail-brief = {$count} parcels for freeport citizens are waiting at {$origin}. Carry them by hand to Camelot, {$km} km away. For USSP citizens only.
wg-contract-ussp-faction-clinic = Clinic stock for the freeport
wg-contract-ussp-faction-clinic-brief = The freeport clinic is short of {$goods}. Fill the manifest parcel and carry it aboard Camelot. For USSP citizens only.
wg-contract-ussp-faction-approaches = Survey the freeport approaches
wg-contract-ussp-faction-approaches-brief = The Commissariat wants the approaches to Camelot charted. Fly within range of {$count} points out from the freeport, and the readings log themselves. For USSP citizens only.
wg-contract-ussp-faction-beacon = Freeport beacon repair
wg-contract-ussp-faction-beacon-brief = A beacon that guides ships into Camelot sits dark on a derelict about {$km} km out. Weld it whole and fit a power cell. For USSP citizens only.
wg-contract-ussp-faction-customs = Freeport customs inspection
wg-contract-ussp-faction-customs-brief = A ship that has been cheating the freeport's tariffs has stopped dead about {$km} km from Camelot. Board it, find the crate with the doctored manifest and inspect it. Its crew will resist. For USSP citizens only.
wg-contract-ussp-faction-scrap-tow = Scrap for the freeport
wg-contract-ussp-faction-scrap-tow-brief = The freeport's yards will strip anything that floats. Tow the derelict about {$km} km from Camelot into the harbour. You must carry a coil of rope and a tether installer to sign this contract. For USSP citizens only.
wg-contract-ussp-faction-records = Recover Commissariat records
wg-contract-ussp-faction-records-brief = A Commissariat courier was lost with its records about {$km} km out, and something has made a nest of the wreck. Hold its terminal until the records are copied. Crew work, for USSP citizens only.
wg-contract-ussp-faction-gunship = Reaver gunship on the freeport run
wg-contract-ussp-faction-gunship-brief = A Reaver gunship is preying on ships bound for Camelot, about {$km} km out. The Commissariat will pay a full crew to end it. Crew work, for USSP citizens only.
wg-contract-sev-backup-tapes = Backup tape run
wg-contract-sev-backup-tapes-brief = Sevastopol keeps off-site backups at {$count} stations around the sector. Each data case is addressed to its own station, so walk each one aboard where it belongs. The whole run is about {$km} km.
wg-contract-camelot-beacon = Harbour beacon repair
wg-contract-camelot-beacon-brief = The beacon that guides traders into Camelot has failed, on a derelict about {$km} km out. Weld it whole and fit a power cell before someone misses the harbour.
wg-contract-camelot-harbour-clearance = Harbour clearance
wg-contract-camelot-harbour-clearance-brief = A dead hull is drifting into the approach to Camelot, about {$km} km out. Tow it into the harbour for scrap. You must carry a coil of rope and a tether installer to sign this contract.
wg-contract-mmc-heavy-convoy = Heavy ore convoy escort to {$destination}
wg-contract-mmc-heavy-convoy-brief = A heavy MMC freighter is hauling a season's ore to {$destination}, {$km} km out, and the Reavers want it. Meet {$target} near Hokkaido and bring it through. Crew work. Bring guns.
wg-contract-mmc-outpost-core = Survey core from an abandoned outpost
wg-contract-mmc-outpost-core-brief = An abandoned MMC outpost about {$km} km from Hokkaido still holds its survey core. Stand by its terminal while the core is copied. The carp living there will attack.
wg-contract-sb-census-mail = Colony census mail
wg-contract-sb-census-mail-brief = The Colony Board is sending census returns to {$count} stations around the sector. Each parcel is addressed to its own station, so walk each one aboard where it belongs. The whole run is about {$km} km.
wg-contract-halcyon-lane-survey = Marine lane survey
wg-contract-halcyon-lane-survey-brief = The Marine Corps is re-charting its patrol lanes. Fly within range of {$count} points out from the Halcyon, and the readings log themselves. Any ship will do.

## PDV board: Dynasty raiding, plunder and smuggling.

wg-contract-pdv-faction-convoy-raid = Raid a UN convoy
wg-contract-pdv-faction-convoy-raid-brief = A UN transport and its escort are running cargo about {$km} km from Helios. Hit them both, and the lanes will know whose ground this is. Crew work, for Dynasty crews only. Paid in thalers and data chits. The UN will not forget it.
wg-contract-pdv-faction-patrol-hunt = Break a UN patrol
wg-contract-pdv-faction-patrol-hunt-brief = A UN patrol pair has been prowling about {$km} km from Helios. Send them home in pieces. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-warship-hunt = Sink a UN warship
wg-contract-pdv-faction-warship-hunt-brief = A UN warship and two gunboats are holding station about {$km} km from Helios. The Quartermaster wants it gone, and will pay a full crew to see to it. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-hunter-killer = Hunt the hunter
wg-contract-pdv-faction-hunter-killer-brief = A mercenary bounty hunter has been taking Dynasty heads for the Marshals. The hunter was last seen about {$km} km from Helios. Return the favour. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-hostage = Take UN hostages
wg-contract-pdv-faction-hostage-brief = A UN patrol is flying about {$km} km from Helios. Disable it, and the Quartermaster will find out what its crew are worth to the Halcyon. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-ransom = Collect the ransom
wg-contract-pdv-faction-ransom-brief = The Halcyon has agreed to pay for its people. Collect the strongbox at {$origin} and bring it to Helios, {$km} km away, before anyone changes their mind. Held for your crew alone. Paid in thalers and data chits.
wg-contract-pdv-faction-plunder-tow = Plunder haul
wg-contract-pdv-faction-plunder-tow-brief = A crippled hauler is drifting about {$km} km from Helios with its hold still full. Tow the whole thing in. You must carry a coil of rope and a tether installer to sign this contract. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-contraband = Contraband run from Camelot
wg-contract-pdv-faction-contraband-brief = A Camelot fence has {$count} crates waiting at {$origin} with the wrong labels on them. Haul them {$km} km to Helios without the Commissariat looking inside. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-strongbox = Strongbox from Central
wg-contract-pdv-faction-strongbox-brief = A sealed strongbox is waiting at {$origin} for whoever knows to ask for it. Bring it to Helios, {$km} km away, and don't let the Marshals see you carry it. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-black-market = Black market stock
wg-contract-pdv-faction-black-market-brief = The Helios market is running low. The Quartermaster wants {$goods}. Fill the manifest parcel and carry it aboard Helios. Dynasty crews only. Paid in thalers and data chits. The UN keeps count of who arms the Dynasty.
wg-contract-pdv-faction-picket = Picket the approaches
wg-contract-pdv-faction-picket-brief = Fly the picket: pass within range of {$count} points around Helios, so the Quartermaster knows the approaches are clear. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-wreck-strip = Strip a UN wreck
wg-contract-pdv-faction-wreck-strip-brief = A UN wreck about {$km} km from Helios still holds its nav data. Stand by its terminal while you copy it. Something aboard will attack. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-fleet-plunder = Fleet plunder
wg-contract-pdv-faction-fleet-plunder-brief = A battle wreck about {$km} km from Helios is ripe for picking. Scan its {$count} anomalies for the Quartermaster's buyers, bring its cargo manifest to Helios and tow the hull home. You must carry a coil of rope and a tether installer to sign this contract. A full crew's work. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-levy = Dynasty levy
wg-contract-pdv-faction-levy-brief = The Helios forges are owed their levy of {$goods}. Fill the manifest parcel and carry it aboard Helios. Crew work, for Dynasty crews only. Paid in thalers and data chits.

## TSF board: counter-piracy, lane security and fleet logistics.

wg-contract-tsf-faction-convoy-escort = UN convoy escort
wg-contract-tsf-faction-convoy-escort-brief = A UN transport is leaving the Halcyon for {$destination}, {$km} km away, and Naval Intelligence says Dynasty gunboats are waiting for it. Meet it at the rendezvous and bring it through. Crew work, for UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-dynasty-hunt = Hunt a Dynasty patrol
wg-contract-tsf-faction-dynasty-hunt-brief = A Dynasty patrol pair is prowling the lanes about {$km} km from the Halcyon. Take them down. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-warship-hunt = Sink a Dynasty warship
wg-contract-tsf-faction-warship-hunt-brief = A Dynasty warship and its two gunboats are holding station about {$km} km from the Halcyon. Naval Requisitions will pay a full crew to sink it. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-rescue = Rescue the captured crew
wg-contract-tsf-faction-rescue-brief = A Dynasty patrol about {$km} km from the Halcyon took one of our crews. Stop that patrol and recover what it knows about where our people are held. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-rescue-beacon = Recover the crew's locator
wg-contract-tsf-faction-rescue-beacon-brief = The patrol's logs point to a hulk about {$km} km out, where the Dynasty dumped our crew's locator. Recover it and bring it to the Halcyon. Expect guards. Held for your crew alone. Paid in thalers and UN military credits.
wg-contract-tsf-faction-confiscate = Confiscate a Dynasty prize
wg-contract-tsf-faction-confiscate-brief = A Dynasty prize hull has been abandoned about {$km} km from the Halcyon. Tow it in to be impounded. You must carry a coil of rope and a tether installer to sign this contract. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-blockade = Customs blockade
wg-contract-tsf-faction-blockade-brief = A ship flagged for running contraband past UN customs to the freeport has stopped dead about {$km} km from the Halcyon. Board it and inspect the suspect crate. Its crew will resist. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-beacons = Lane beacon repair
wg-contract-tsf-faction-beacons-brief = A UN lane beacon on a derelict about {$km} km from the Halcyon has gone dark. Weld it whole and fit a power cell. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-signal-sweep = Signal sweep
wg-contract-tsf-faction-signal-sweep-brief = Someone has been jamming the patrol lanes. Fly within range of {$count} points out from the Halcyon and log what is broadcasting there. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-classified = Recover classified data
wg-contract-tsf-faction-classified-brief = A downed UN craft about {$km} km out still holds classified data. Hold its terminal until the download completes. Others are after it too. Crew work, for UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-prisoner = Prisoner transfer
wg-contract-tsf-faction-prisoner-brief = The Marshals are handing a Dynasty prisoner over to the UN. Collect the custody papers at {$origin} and bring them to the Halcyon, {$km} km away. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-gunnery = Gunnery stores
wg-contract-tsf-faction-gunnery-brief = The Halcyon's gun decks want {$goods} for armour and shells. Fill the manifest parcel and carry it aboard the Halcyon. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-fleet-recovery = Fleet recovery operation
wg-contract-tsf-faction-fleet-recovery-brief = A UN battle wreck about {$km} km from the Halcyon has to come home. Scan its {$count} anomalies, bring its flight recorder to the Halcyon and tow the hull in. You must carry a coil of rope and a tether installer to sign this contract. A full crew's work. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-marine-survey = Marine Corps anomaly survey
wg-contract-tsf-faction-marine-survey-brief = The Marine Corps wants readings from {$count ->
        [one] an anomaly
       *[other] {$count} anomalies
    } aboard a derelict about {$km} km from the Halcyon before it is cleared. Scan {$count ->
        [one] it
       *[other] every one
    } with an anomaly scanner. UN personnel and civilians only. Paid in thalers and UN military credits.

wg-contract-target-tsf-patrol = UN patrol {$designation}
wg-contract-target-tsf-convoy = UN convoy {$designation}
wg-contract-target-tsf-heavy = UN warship {$designation}
wg-contract-target-pdv-patrol = Dynasty patrol {$designation}
wg-contract-target-pdv-heavy = Dynasty warship {$designation}
wg-contract-target-merc-hunter = Bounty hunter {$designation}
wg-contract-escort-federation = UN transport {$designation}

## Stellar Blessing Settlers' Council: the colony's own board.

wg-contractor-colony-council = Stellar Blessing Settlers' Council
wg-contractor-colony-council-desc = The colonists' own council, which posts what the settlement needs and pays what it can.
wg-contractor-colony-council-employer = the Stellar Blessing's settlers (UN civilians only)

wg-contract-colony-seed-drive = Seed drive for the colony farms
wg-contract-colony-seed-drive-brief = The farm decks need variety before the next planting: {$goods}. Fill the manifest parcel and carry it aboard the Stellar Blessing. For UN civilians only.
wg-contract-colony-rations = Water and rations for new arrivals
wg-contract-colony-rations-brief = A new group of settlers arrives this shift, and the stores are thin. Bring {$goods} in the manifest parcel and carry it aboard the Stellar Blessing. For UN civilians only.
wg-contract-colony-medical = Colony clinic stock
wg-contract-colony-medical-brief = The colony clinic is short of {$goods}. Fill the manifest parcel and carry it aboard the Stellar Blessing. For UN civilians only.
wg-contract-colony-greenhouse = Greenhouse build
wg-contract-colony-greenhouse-brief = The council is raising a new greenhouse and needs {$goods}. Fill the manifest parcel and carry it aboard the Stellar Blessing. For UN civilians only.
wg-contract-colony-prefabs = Prefab housing from Central
wg-contract-colony-prefabs-brief = {$count} crates of prefab housing are waiting at {$origin} for the colony. Haul them {$km} km to the Stellar Blessing. You will need a hold. For UN civilians only.
wg-contract-colony-letters = Letters home
wg-contract-colony-letters-brief = The settlers have letters for {$count} stations around the sector, each addressed to its own. Walk each one aboard where it belongs. The whole run is about {$km} km. The council can't pay much, but it will owe you a favour. For UN civilians only.
wg-contract-colony-settler-escort = Settler shuttle escort to {$destination}
wg-contract-colony-settler-escort-brief = A shuttle of settlers is leaving for {$destination}, {$km} km away, and a raider has been seen on the lane. Meet {$target} near the colony and see it safely there. For UN civilians only.
wg-contract-colony-carp-nests = Clear the colony's approaches
wg-contract-colony-carp-nests-brief = Carp keep coming at the colony's shuttles from a wreck about {$km} km out. Destroy every nest aboard it. For UN civilians only.
wg-contract-colony-raiders = Raiders off the colony
wg-contract-colony-raiders-brief = Two Reaver raiders are picking off colony traffic about {$km} km from the Stellar Blessing. The council has pooled what it can to see them gone. For UN civilians only.
wg-contract-colony-scrap-tow = Scrap hull for the recyclers
wg-contract-colony-scrap-tow-brief = The colony's recyclers want a hull to break down. Tow the derelict about {$km} km from the Stellar Blessing back to the colony. You must carry a coil of rope and a tether installer to sign this contract. For UN civilians only.
wg-contract-colony-habitat-survey = Survey a new habitat site
wg-contract-colony-habitat-survey-brief = The council is choosing where to anchor the next habitat module. Fly within range of {$count} candidate points out from the colony, and the readings log themselves. The council can't pay much, but it will owe you a favour. For UN civilians only.
wg-contract-colony-beacon = Colony beacon repair
wg-contract-colony-beacon-brief = The beacon that guides settler shuttles home has failed, on a derelict about {$km} km out. Weld it whole and fit a power cell. For UN civilians only.

## ASF field research: the Lantern Post's board.

wg-contractor-asf-research = ASF Field Research Office
wg-contractor-asf-research-desc = The Lantern Post's researchers, who pay in thalers and reward grants for anything worth studying.
wg-contractor-asf-research-employer = the Astraeus Star Federation (ASF members only)

wg-contract-asf-anomaly-survey = Field anomaly survey
wg-contract-asf-anomaly-survey-brief = The Lantern Post's sensors flagged {$count ->
        [one] an anomaly
       *[other] {$count} anomalies
    } aboard a derelict about {$km} km out. Scan {$count ->
        [one] it
       *[other] every one
    } with an anomaly scanner before {$count ->
        [one] it collapses
       *[other] any of them collapse
    }. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-gravimetry = Gravimetric readings
wg-contract-asf-gravimetry-brief = The Field Research Office is mapping the sector's gravity. Fly within range of {$count} points out from the Lantern Post, and the readings log themselves. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-lenses = Lens stock for the labs
wg-contract-asf-lenses-brief = The Lantern's labs are grinding new laser optics and need {$goods}. Fill the manifest parcel and carry it aboard the Lantern Post. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-artifact = Live artifact for study
wg-contract-asf-artifact-brief = A derelict about {$km} km from the Lantern Post holds a live xenoarchaeology artifact. Recover it and bring it aboard the Lantern. Every node you unlock on it first adds to the pay. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-infested-hulk = Infested hulk study
wg-contract-asf-infested-hulk-brief = A hulk about {$km} km out has gone over to flesh around {$count} anomalies. The researchers want every one scanned before one goes critical. Crew work, for ASF members only. Paid in thalers and reward grants.
wg-contract-asf-probe-data = Recover a lost probe's data
wg-contract-asf-probe-data-brief = An ASF survey probe went silent aboard a derelict about {$km} km out. Stand by its terminal while its data is copied. The carp aboard will attack. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-research-beacon = Research beacon repair
wg-contract-asf-research-beacon-brief = A research beacon on a derelict about {$km} km from the Lantern Post has gone dark. Weld it whole and fit a power cell. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-exotic-samples = Exotic ore samples
wg-contract-asf-exotic-samples-brief = The labs want {$goods} for materials research. Mine it, fill the manifest parcel and carry it aboard the Lantern Post. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-vessel-escort = Research vessel escort to {$destination}
wg-contract-asf-vessel-escort-brief = An ASF research vessel is carrying samples to {$destination}, {$km} km away, and a raider is on the lane. Meet {$target} near the Lantern Post and see it safely there. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-cores = Anomaly cores for study
wg-contract-asf-cores-brief = The Field Research Office wants {$goods}, of any kind, as long as they are intact. Fill the manifest parcel and carry it aboard the Lantern Post. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-twin-survey = Twin derelict study
wg-contract-asf-twin-survey-brief = Two derelicts drifting side by side about {$km} km out share {$count} anomalies between them. Scan every one before any of them collapse. Crew work, for ASF members only. Paid in thalers and reward grants.
wg-contract-asf-field-station = Recover a lost field station
wg-contract-asf-field-station-brief = An ASF field station was lost about {$km} km from the Lantern Post. Scan its {$count} anomalies, bring its data core to the Lantern Post and tow the hull home. You must carry a coil of rope and a tether installer to sign this contract. Crew work, for ASF members only. Paid in thalers and reward grants.
wg-contract-asf-xeno-study = Xeno nest study
wg-contract-asf-xeno-study-brief = A xeno nest has grown around {$count} anomalies about {$km} km out. The researchers want readings from every one, and the nest will not make that easy. Bring an armed crew of three or more. For ASF members only. Paid in thalers and reward grants.

## Batch 6: buoy runs and pickets.

wg-contract-cael-nav-buoys = Navigation buoys
wg-contract-cael-nav-buoys-brief = The Port Authority is re-marking the approach lanes. Collect {$count} relay buoys at the board and set each adrift at its marked point, up to {$km} km out from {$home}. Throw each one out of an airlock or carry it out on a spacewalk. A buoy left aboard a ship doesn't count.
wg-contract-marshals-picket = Lane picket
wg-contract-marshals-picket-brief = Claim jumpers have been working a lane about {$km} km from {$home}. Sit on the marked point for six minutes, or drive off whoever comes for you.
wg-contract-marshals-hold-line = Hold the line
wg-contract-marshals-hold-line-brief = A Reaver raiding party is expected through a choke point about {$km} km from {$home}. Hold the marked point for eight minutes, or destroy the raiders. Bring a crew of two or more.
wg-contract-mmc-claim-guard = Claim guard
wg-contract-mmc-claim-guard-brief = MMC surveyors staked a rich field about {$km} km from {$home}, and claim jumpers are circling. Hold the marked point for six minutes while the survey ship finishes, or see the jumpers off.
wg-contract-sev-relay-chain = Relay chain
wg-contract-sev-relay-chain-brief = Sevastopol's comms keep dropping out past the station's horizon. Collect {$count} relay buoys at the board and set each adrift at its marked point, up to {$km} km out. A buoy left aboard a ship doesn't count.
wg-contract-halcyon-sensor-line = Sensor line
wg-contract-halcyon-sensor-line-brief = Halcyon traffic control wants more eyes on its approaches. Collect {$count} sensor buoys at the board and set each adrift at its marked point, up to {$km} km out from {$home}. A buoy left aboard a ship doesn't count.
wg-contract-lab-probe-line = Gravimetric probes
wg-contract-lab-probe-line-brief = The Lab is mapping the gravity field around its anomalies. Collect {$count} gravimetric probes at the board and set each adrift at its marked point, up to {$km} km out. A probe left aboard a ship doesn't count.
wg-contract-camelot-picket = Freeport picket
wg-contract-camelot-picket-brief = The freeport's harbour watch wants a lane covered about {$km} km from {$home} while a convoy forms up. Hold the marked point for six minutes, or drive off whoever comes for you.
wg-contract-sb-comm-relays = Colony comm relays
wg-contract-sb-comm-relays-brief = Settlers out on the far claims can't reach the Stellar Blessing. Collect {$count} relay buoys at the board and set each adrift at its marked point, up to {$km} km out. A buoy left aboard a ship doesn't count.
wg-contract-colony-watch = Colony watch
wg-contract-colony-watch-brief = Raiders have been seen near the settlers' supply lane, about {$km} km from {$home}. Keep watch at the marked point for six minutes, or drive them off. For UN civilians only.
wg-contract-asf-probe-line = Probe line
wg-contract-asf-probe-line-brief = The Field Research Office is laying a gravimetric survey line. Collect {$count} probes at the board and set each adrift at its marked point, up to {$km} km out from {$home}. A probe left aboard a ship doesn't count. For ASF members only. Paid in thalers and reward grants.
wg-contract-tsf-faction-screen = Picket screen
wg-contract-tsf-faction-screen-brief = Naval Requisitions needs a picket on a lane about {$km} km from the Halcyon, and a Dynasty patrol is expected to test it. Hold the marked point for seven minutes, or destroy the patrol. UN personnel and civilians only. Paid in thalers and UN military credits. Helios will take it personally.
wg-contract-tsf-faction-sensor-net = Sensor net
wg-contract-tsf-faction-sensor-net-brief = Naval Requisitions is seeding the Helios approaches with passive sensors. Collect {$count} sensor buoys at the board and set each adrift at its marked point, up to {$km} km out. A buoy left aboard a ship doesn't count. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-pdv-faction-holdout = Holdout
wg-contract-pdv-faction-holdout-brief = The Quartermaster wants a lane held about {$km} km from Helios while a run gets through, and a UN patrol will come looking. Hold the marked point for seven minutes, or destroy the patrol. Dynasty crews only. Paid in thalers and data chits. The UN will remember it.
wg-contract-ussp-faction-screen = Freeport screen
wg-contract-ussp-faction-screen-brief = The Commissariat wants a lane screened about {$km} km from {$home} while a Guard convoy moves. Hold the marked point for seven minutes, or drive off whoever comes for you. For USSP citizens only.

## Batch 6: rescues.

wg-contract-marshals-rescue = Survivor rescue
wg-contract-marshals-rescue-brief = A crippled hull about {$km} km from {$home} still has survivors aboard, sealed in stasis bags. Carry every one of them back to {$destination}, because losing one fails the job. Carp found the wreck first. Bring a crew of two or more.
wg-contract-colony-lost-settlers = Lost settlers
wg-contract-colony-lost-settlers-brief = A settler transport went dark about {$km} km out, and its passengers lie aboard in stasis bags. Bring every one of them home to {$destination}. Bring a crew of two or more. For UN civilians only.

## Batch 7: planetside work and the outpost chain.

wg-contractor-colonial-development = Colonial Development Office
wg-contractor-colonial-development-desc = The office at Central that licenses new outposts on the sector's worlds and pays crews to raise them.
wg-contractor-colonial-development-employer = Caelestinus Colonial Development Office

wg-contract-cael-planet-relay = Ground relay repair
wg-contract-cael-planet-relay-brief = A Port Authority relay at a site on one of the worlds has gone silent. Land, weld it whole and fit a fresh power cell. Expect the local wildlife. Bring a crew of two or more.
wg-contract-cael-planet-produce = Off-world produce
wg-contract-cael-planet-produce-brief = Central's kitchens and chemists want what only the worlds grow: {$goods}. Harvest it planetside, fill the manifest parcel and carry it aboard {$destination}.
wg-contract-marshals-planet-dens = Den clearance
wg-contract-marshals-planet-dens-brief = The wildlife around a site on one of the worlds has been attacking landing parties. Collapse every den there. The creatures guarding them will make it a fight.
wg-contract-marshals-planet-purge = Infestation purge
wg-contract-marshals-planet-purge-brief = A site on one of the worlds is overrun, and something big leads the pack. Collapse every den and put the rest down. Bring a crew of three or more and heavy weapons.
wg-contract-marshals-hive-purge = Hive purge
wg-contract-objective-hive = Destroy the hive's core (threat {$worth})
wg-contract-marshals-hive-purge-brief = A wild xenonid hive is growing in the caverns under Aerumna. Find the resin spire over its cavern mouth, go down and destroy the core. The Marshals pay more for an older hive, and its core leaves more behind for you to keep. They pay more again for every xeno in it that thinks for itself. Bring a crew of three or more, flamers and heavy weapons.
wg-contract-marshals-hive-bounty = Infestation bounty
wg-contract-objective-hive-bounty = Destroy the infested hive's core (threat {$worth})
wg-contract-marshals-hive-bounty-brief = A xenonid hive has grown clever. The Marshals count several thinking xenos in it, and perhaps a queen. They pay by what is living in it now, and the price is fixed when you sign. Destroy its core. Bring at least four people, armour and fire, and expect them to come for you first.
wg-contract-mmc-planet-rig = Survey rig repair
wg-contract-mmc-planet-rig-brief = An MMC prospecting rig at a site on one of the worlds was knocked out by the wildlife. Weld it whole and fit a power cell, so the survey can go on.
wg-contract-mmc-planet-claim = Claim clearance
wg-contract-mmc-planet-claim-brief = MMC wants to stake a ground claim, but the site is a nest. Collapse every den there, and the miners will do the rest.
wg-contract-sev-planet-archive = Ground archive pull
wg-contract-sev-planet-archive-brief = Sevastopol wants the records off a terminal at a site on one of the worlds. Stay by it while it downloads. The wildlife won't like the noise.
wg-contract-sb-planet-homesteaders = Stranded homesteaders
wg-contract-sb-planet-homesteaders-brief = A homesteading party went down on one of the worlds, and its survivors lie at the site in stasis bags. Bring every one of them back to {$destination}, because losing one fails the job. Bring a crew of two or more.
wg-contract-halcyon-planet-recorder = Downed patrol craft
wg-contract-halcyon-planet-recorder-brief = A Halcyon patrol craft came down on one of the worlds. Recover its flight recorder from the site and bring it to {$destination}.
wg-contract-camelot-planet-cache = Smuggler's cache
wg-contract-camelot-planet-cache-brief = The harbour watch traced a smuggler's cache to a site on one of the worlds. Find the marked crate and inspect it against its manifest. Whoever stashed it may still be nearby, and so may the wildlife.
wg-contract-lab-planet-survey = Ground anomaly survey
wg-contract-lab-planet-survey-brief = Anomalies have surfaced at a site on one of the worlds. Scan {$count} of them with an anomaly scanner before they collapse.
wg-contract-lab-planet-sample = Field sample
wg-contract-lab-planet-sample-brief = The Lab left a sample case at a field site on one of the worlds. Recover it and bring it to {$destination}.
wg-contract-tsf-faction-planet-dens = Landing zone sweep
wg-contract-tsf-faction-planet-dens-brief = Naval Requisitions wants a site on one of the worlds cleared for a UN landing zone. Collapse every den there and deal with what guards them. Bring a crew of two or more. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-planet-core = Lost survey core
wg-contract-tsf-faction-planet-core-brief = A UN survey team left its data core at a site on one of the worlds. Recover it and bring it to {$destination}. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-ussp-faction-planet-claim = Stake a claim
wg-contract-ussp-faction-planet-claim-brief = The Commissariat is marking new ground for the Union. Collect {$count} beacon kits at the board and set each down on a site on one of the worlds, where it unfolds by itself. For USSP citizens only.
wg-contract-ussp-faction-planet-survey = Site survey
wg-contract-ussp-faction-planet-survey-brief = Before the builders come, the Commissariat wants the ground read. Scan {$count} anomalies at a site on one of the worlds. For USSP citizens only.
wg-contract-pdv-faction-planet-cache = Dead drop
wg-contract-pdv-faction-planet-cache-brief = The Quartermaster has a dead drop at a site on one of the worlds, and wants it checked before anyone else finds it. Find the marked crate and inspect it. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-planet-download = Ground intelligence
wg-contract-pdv-faction-planet-download-brief = A terminal at a site on one of the worlds holds UN traffic logs. Stay by it while it downloads, against everything the site throws at you. Bring a crew of two or more. Dynasty crews only. Paid in thalers and data chits.
wg-contract-colony-planet-homestead = Homestead power
wg-contract-colony-planet-homestead-brief = Settlers are moving onto a site on one of the worlds and need power before they land. Collect {$count} kits at the board and set each down on the site, where it unfolds by itself. For UN civilians only.
wg-contract-colony-planet-dens = Homestead clearance
wg-contract-colony-planet-dens-brief = The ground the settlers picked is crawling with wildlife. Collapse every den at the site before they move in. For UN civilians only.
wg-contract-asf-planet-survey = Planetary anomaly survey
wg-contract-asf-planet-survey-brief = The Field Research Office wants readings from anomalies at a site on one of the worlds. Scan {$count} of them before they collapse. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-planet-field-data = Field station data
wg-contract-asf-planet-field-data-brief = An abandoned ASF field station still holds its data. Stay by its terminal while it downloads. The wildlife has moved in. For ASF members only. Paid in thalers and reward grants.

wg-contract-outpost-claim = Outpost I: stake the claim
wg-contract-outpost-claim-brief = The first of six stages in building an outpost on one of the worlds. The whole build takes about two hours, and each stage is paid. Collect two beacon kits at the board and set them down on the site, where they unfold by themselves. Each finished stage puts the next on the board for your crew. Bring a crew of two or more.
wg-contract-ussp-outpost-claim-brief = The first of six stages in building an outpost on one of the worlds. The whole build takes about two hours, and each stage is paid. Collect two beacon kits at the board and set them down on the site, where they unfold by themselves. Each finished stage puts the next on the board for your crew. Bring a crew of two or more. For USSP citizens only.
wg-contract-outpost-clearance = Outpost II: clear the ground
wg-contract-outpost-clearance-brief = The claim is staked. Now for the ground: collapse every den on the outpost site and clear out what guards them.
wg-contract-outpost-power = Outpost III: power
wg-contract-outpost-power-brief = The site is clear. Collect {$count} kits at the board, a generator and solar panels, and set each down on the outpost site.
wg-contract-outpost-fab = Outpost IV: fabrication
wg-contract-outpost-fab-brief = The outpost has power. Collect {$count} kits at the board, a colony fab, an ore processor and an air miner, and set each down on the site.
wg-contract-outpost-hold = Outpost V: hold the outpost
wg-contract-outpost-hold-brief = The fab core is printing the outpost's first parts, and the noise is drawing in everything for kilometres around. Stay by the core until it finishes.
wg-contract-outpost-commission = Outpost VI: commission
wg-contract-outpost-commission-brief = The outpost stands. Commission it with its first stock of materials: {$goods}. Fill the manifest parcel and set it down beside the outpost's beacon or fab core, or on a cargo depot on the same world. It is the biggest payout of the build.

## The Viper Group's board.

wg-contractor-viper-group = Viper Group
wg-contractor-viper-group-desc = A mercenary company out of Camelot. It carries out raids, prize-taking, relic hunts and extractions to the letter, and none of it traces back to the client.
wg-contractor-viper-group-employer = The Viper Group, Camelot branch office

wg-contract-vg-convoy-raid = Convoy raid
wg-contract-vg-convoy-raid-brief = A client wants {$target} hit about {$km} km from {$home}. The client is not named. Bring a crew of two or more. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-dynasty-raid = Dynasty raid
wg-contract-vg-dynasty-raid-brief = A client wants {$target} gone, about {$km} km from {$home}. The job is deniable, as always. Bring a crew of two or more. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-rival-cull = Rival cull
wg-contract-vg-rival-cull-brief = {$target} has been taking contracts that should have been ours. They are about {$km} km from {$home}. Put a stop to it. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-fangs = Show your fangs
wg-contract-vg-fangs-brief = Command wants proof that the Vipers' fangs are still sharp. Destroy {$target}, about {$km} km from {$home}. Bring a crew of three or more. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-protection = Protection money
wg-contract-vg-protection-brief = A trader paid for a quiet lane. Hold it about {$km} km from {$home} for six minutes, or drive off whoever tests it. Vipers only. Paid in thalers and a ship component crate.
wg-contract-vg-prize-hull = Prize hull
wg-contract-vg-prize-hull-brief = A hull worth taking is drifting about {$km} km out. Clear what is aboard and tow it to {$destination} for the yards. Bring a crew of two or more. You must carry a coil of rope and a tether installer to sign this contract. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-relic-hunt = Relic hunt
wg-contract-vg-relic-hunt-brief = A hulk from the Corporate War, about {$km} km out, still holds strongboxes the black market will pay for. Bring every one to {$destination}. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-data-heist = Data heist
wg-contract-vg-data-heist-brief = A client wants what is on a terminal aboard a derelict about {$km} km out. Stay by it while it downloads. The client was not the only one who knew. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-arms = Arms for the Vipers
wg-contract-vg-arms-brief = The armoury is running low and needs {$goods}. Fill the manifest parcel and carry it aboard {$destination}. Vipers only. Paid in thalers and a ship component crate.
wg-contract-vg-extraction = Extraction
wg-contract-vg-extraction-brief = A client lies in a stasis bag at a site on one of the worlds, and the wildlife found them first. Get them to {$destination} in one piece. Bring a crew of two or more. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-planet-raid = Ground clearance
wg-contract-vg-planet-raid-brief = A client wants a site on one of the worlds cleared, and asks no questions about how. Collapse every den and put down what guards them. Bring a crew of two or more. Vipers only. Paid in thalers and ship component crates.
wg-contract-vg-cache-run = Cache run
wg-contract-vg-cache-run-brief = Someone stashed a crate at a site on one of the worlds, and a client wants to know what is in it before its owner does. Find it and inspect it. Vipers only. Paid in thalers and a ship component crate.

## Faction board variety: buoy nets, planetside recoveries, tows and repairs.

wg-contract-tsf-faction-listening-posts = Listening posts
wg-contract-tsf-faction-listening-posts-brief = Naval Requisitions wants listening buoys seeded around the Halcyon's approaches. Take the buoys from the board and set each one adrift at its mark. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-planet-recorder = Downed recorder
wg-contract-tsf-faction-planet-recorder-brief = A survey craft went down at a site on one of the worlds, and its flight recorder is still out there. Recover it and bring it to {$destination}. Expect wildlife. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-tsf-faction-scrap-tow = Hull clearance
wg-contract-tsf-faction-scrap-tow-brief = A drifting hull is fouling a patrol lane. Tow it in to {$destination}. You must carry a coil of rope and a tether installer to sign this contract. UN personnel and civilians only. Paid in thalers and UN military credits.
wg-contract-ussp-faction-sensor-net = Sensor net
wg-contract-ussp-faction-sensor-net-brief = The Commissariat wants sensor buoys laid around Camelot's approaches. Take them from the board and set each one adrift at its mark. For USSP citizens only.
wg-contract-ussp-faction-planet-records = Lost records
wg-contract-ussp-faction-planet-records-brief = A data core from a failed colony survey lies at a site on one of the worlds. Recover it and bring it to {$destination}. Expect wildlife. For USSP citizens only.
wg-contract-ussp-faction-mail-run = Commissariat post
wg-contract-ussp-faction-mail-run-brief = The Commissariat has letters for {$count} stations around the sector, each addressed to its own. Walk each one aboard where it belongs. The whole run is about {$km} km. For USSP citizens only.
wg-contract-pdv-faction-listening-posts = Ears on the lanes
wg-contract-pdv-faction-listening-posts-brief = The Quartermaster wants listening buoys seeded where the convoys run. Take them from the board and set each one adrift at its mark. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-planet-stash = Buried stash
wg-contract-pdv-faction-planet-stash-brief = Someone hid a data core at a site on one of the worlds, and the Quartermaster wants it first. Dig it out and bring it to {$destination}. Expect wildlife. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-scrap-tow = Scrap haul
wg-contract-pdv-faction-scrap-tow-brief = A drifting hull is worth more in the Helios yards than out there. Tow it in to {$destination}. You must carry a coil of rope and a tether installer to sign this contract. Dynasty crews only. Paid in thalers and data chits.
wg-contract-pdv-faction-beacon = Dark beacon
wg-contract-pdv-faction-beacon-brief = A Dynasty nav beacon on a wreck has gone dark. Weld it whole and give it a power cell. Carp have moved in. Dynasty crews only. Paid in thalers and data chits.
wg-contract-colony-sensor-buoys = Weather buoys
wg-contract-colony-sensor-buoys-brief = The council wants weather buoys set out to warn of storms on the shipping lanes. Take them from the board and set each one adrift at its mark. For UN civilians only.
wg-contract-colony-planet-recorder = Lost lander
wg-contract-colony-planet-recorder-brief = A settler lander came down hard at a site on one of the worlds. Recover its flight recorder and bring it to {$destination}, so the families know what happened. Expect wildlife. For UN civilians only.
wg-contract-colony-lane-watch = Lane watch
wg-contract-colony-lane-watch-brief = Raiders have been seen where the settler shuttles run. Hold the marked spot for six minutes and see off anyone who comes. For UN civilians only.
wg-contract-colony-route-survey = Route survey
wg-contract-colony-route-survey-brief = The council is charting safer routes for its shuttles. Fly past each marked point to log it. For UN civilians only.
wg-contract-asf-field-sweep = Field sweep
wg-contract-asf-field-sweep-brief = The Lantern Post wants readings from points around its station. Fly past each mark to log it. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-relay-repair = Relay repair
wg-contract-asf-relay-repair-brief = An ASF relay beacon on a wreck has failed. Weld it whole and give it a power cell. Carp have moved in. For ASF members only. Paid in thalers and reward grants.
wg-contract-asf-planet-recorder = Probe recovery
wg-contract-asf-planet-recorder-brief = An ASF probe's data core came down at a site on one of the worlds. Recover it and bring it to {$destination}. Expect wildlife. For ASF members only. Paid in thalers and reward grants.
wg-contract-vg-listening-posts = Quiet ears
wg-contract-vg-listening-posts-brief = A client wants to hear who passes where. Take the buoys from the board and set each one adrift at its mark. Vipers only. Paid in thalers and a ship component crate.
wg-contract-vg-scrap-tow = Hull lift
wg-contract-vg-scrap-tow-brief = A drifting hull has an owner who won't miss it. Tow it in to {$destination}. You must carry a coil of rope and a tether installer to sign this contract. Vipers only. Paid in thalers and a ship component crate.
wg-contract-vg-planet-stash = Dead drop
wg-contract-vg-planet-stash-brief = A data core was left at a site on one of the worlds for someone who never came. Collect it and bring it to {$destination}. Expect wildlife. Vipers only. Paid in thalers and a ship component crate.

wg-contract-ecology-verda = Jungle flora from Verda
wg-contract-ecology-verda-brief = The council's growers want to see which of Verda's wild plants will take in colony soil, and they need {$goods}. Pick them wild on Verda and pack them into the manifest parcel. A cargo depot or outpost there will take it, or bring it to {$destination}. For UN civilians only.
wg-contract-ecology-merak = Desert stock from Merak
wg-contract-ecology-merak-brief = Colonial Development is costing a desert farm on Merak and needs what already grows there: {$goods}. Pick them wild on Merak and pack them into the manifest parcel. A cargo depot or outpost there will take it, or bring it to {$destination}.
wg-contract-ecology-fervidus = Heat-proof flora from Fervidus
wg-contract-ecology-fervidus-brief = The Lab is studying how Fervidus's plants survive the heat, and it needs {$goods}. Pick them wild on Fervidus and pack them into the manifest parcel. A cargo depot or outpost there will take it, or bring it to {$destination}. Mind the plasma spitters.
wg-contract-ecology-thrascias = Cold-hardy flora from Thrascias
wg-contract-ecology-thrascias-brief = Colonial Development wants winter crops for the outer colonies, and Thrascias grows them wild: {$goods}. Pick them on Thrascias and pack them into the manifest parcel. A cargo depot or outpost there will take it, or bring it to {$destination}.
wg-contract-ecology-aerumna = Luminous flora from Aerumna
wg-contract-ecology-aerumna-brief = The Lab wants fresh samples of Aerumna's glowing plants: {$goods}. Pick them wild on Aerumna and pack them into the manifest parcel. A cargo depot or outpost there will take it, or bring it to {$destination}. Don't breathe near the mind-fog caps.

wg-contract-recon-road = Frontier recon: the road
wg-contract-recon-road-brief = Colonial Development wants a quick look down a stretch of road before it sends settlers. Reach each point in turn, on foot or at the wheel. It is short, and the next leg picks up where you finish.
wg-contract-recon-den = Frontier recon: the den
wg-contract-recon-den-brief = Something was nesting near where your sweep ended. Clear its dens off the site before the settlers come through.
wg-contract-recon-black-box = Frontier recon: the black box
wg-contract-recon-black-box-brief = With the den cleared, a survey drone's flight recorder has turned up on the same site. Recover it and bring it to {$destination}, or to a cargo depot on the world.
wg-contract-deep-survey = Deep survey
wg-contract-deep-survey-brief = The Lab's instruments picked up anomalies on a world's surface, and something underneath it. Survey the surface first. The second leg goes down into the cavern below.
wg-contract-deep-survey-core = Deep survey: the core
wg-contract-deep-survey-core-brief = The surface readings point beneath the world. Go down through its cavern gate, recover the core from the chamber and bring it to {$destination}, or to a cargo depot on the world.
