# Rising and sinking

How the world comes into the sector and goes back. Step 3 of [Plan](Plan.md), and the hardest one.

## What players meet

One bell, on every station at once, and the lights dip. A minute and a bit later another. The pets have all turned to
face the same wall. Somebody nobody knows asks a question on the common channel, in a pleasant voice, and waits, and
isn't answered. At the fourth bell there is a steeple hanging in the sector with nothing under it.

The world runs down from that like wax, and sets. Then it has a name on the radar, and anyone can enter its orbit. Half
an hour later the bells start again, and when they stop it is gone, with everyone who was still on it.

**Decided:**

- It rises now and then, as a Monolith fragment does, and goes back by itself.
- It never rises on a planet, or too close to the Lattice or a station.
- Whoever is on it when it sinks goes with it. The rift is their way home.
- It arrives steeple first and leaves the same way backwards, its steeple burns down as its time runs out, and its ring
  can be seen from anywhere in the sector while it is up ([Orbit](Orbit.md#what-it-tells)).

## The clock

| Phase | Lasts | What happens |
|---|---|---|
| Under | 60 min first, then 75 − 8 for each fallen primary anchor (27 at least) | The pocket only |
| Tolling | 4 breaths, 4 min 48 s | Warnings. The spot is picked. The ground is built if it wasn't |
| Up | 30 + 5 for each fallen primary anchor, and up to 10 more for full [pews](Pews.md#what-it-does) (70 at most) | The sector body is there |
| Sinking | The last 5 min of Up | Warnings. Everything still works |

A round lasts six hours. With every anchor standing the world rises at about 1:05, 3:00 and 4:50, and is up a quarter of
the time. If all six fall in the first two hours it rises four times and is up nearly two thirds of it.

`WGCathedralClock` is a pure static class: `NextRise(fallen, rises)`, `Stay(fallen, filled)`. The numbers live on
`WGCathedralPrototype`. The feast ([Feasts](Feasts.md)) is chosen at Tolling, never sooner, so the Chapter House can
still choose it ([Choir](Choir.md)).

- **Every change of phase falls on a stroke** ([Laws](Laws.md#the-build)): whatever the clock says, it waits for the
  next one. Thirty minutes is 25 breaths exactly.
- **Fallen primary anchors and filled pews** are counted when the phase starts, not live. An anchor that falls while it
  is up doesn't move the time everyone was told.
- **The time is kept by hand** from step 9 on. Somebody walks down the steeple putting out 48 candles, one at a time,
  and the world sinks at the last ([Steeple](Steeple.md#the-chandler)). They can be made late, by a quarter of an hour
  at most in a rising, and not once the five minutes have been announced. Nothing makes them early but the Keystone.
- **An early end:** a Keystone that raises an anchor while the world is up starts Sinking at once with 2 minutes on it.
- **Round end:** nothing rises once the round has left `InRound`, or within 20 minutes of a called shuttle.
- **After Tacet** it goes on as before. All six are down, so it is up an hour and gone 27 minutes.

## Where it rises

`WGCathedralPlacement.Pick(...)` is pure: it takes the lists and a seed, and returns a spot or null. The system gathers
the lists. Nothing in it touches an entity, so a unit test can try thousands of sectors.

A spot passes when it is:

| Rule | Value | From |
|---|---|---|
| Away from the sector's centre | 20 to 34 km | `WGLatticeSystem.GetCentres`. Anchors stand within 3 km of it. Drives work to 34 km |
| From any other world | 6 km | `WGPlanetRegistrySystem.GetPlanets()` on that map |
| From any station or point of interest | 5 km | `WGEncounterSchedulerSystem.IsClearSpace(map, point, 2000, 5000)`, which also knows grids, hidden stations and gravity wells |
| From any crewed ship | 2 km | The same call's grid clearance |
| From the gate, the Rests and the rifts | 5 km | `RestsOn(map)`; at 34 km out they never clash, so this only guards odd maps |

Which of the passing spots:

1. If the Chapter House chose one and it still passes, that one.
2. Else the one nearest the place with the most deaths. Deaths are clustered within 3 km; a relic loose on the sector
   map counts as 2 ([Relics](Relics.md)). `Death` in `WGCathedralSystem.Dead.cs` gains `Vector2? At`, filled from
   `SectorPosition(body)`. Deaths of Choir members don't count.
3. Else any.

Candidates are 48 bearings by 8 distances, turned by a seeded offset, sorted by the rule above and tested in order; the
first that passes wins. Testing costs a grid query, so do at most 16 a tick.

It is picked at Tolling and **tested again as it rises**. If it no longer passes, pick again. If none passes, skip this
rise: back to Under for 10 minutes. The rules are never relaxed.

**Stations that arrive mid-shift** must keep clear of it: `WGPoiArrivalSystem` picks its spots through the stations' own
clearance. Raise the distance check to include every `WGSectorPlanetComponent` on the map, which it should respect
anyway.

## The two bodies

The pocket body is made with the pocket and is never removed. The sector body is a second entity with the same planet
type, made at each rise.

### Rise

```
1. Ground built?  If not, keep Tolling (the bar shows on the gate's status) for up to 5 more minutes, then skip.
2. body = Spawn(Planet.PLANET_ENTITY, new MapCoordinates(spot, sector))
3. PlanetComponent, name, WgPinBody, _pvs.AddGlobalOverride(body)      as StarSystemMapSystem.SpawnEntities does
4. ApplySurface(body, WGSurfaceCathedral) -> WGSectorPlanetComponent
5. copy Network and OrbitMap from the pocket body's component; Dirty
6. orbit.Planet = body; network.Planet = body; Dirty both
7. extra planet on the sector's StarSystemMapComponent; Dirty
8. Phase = Up, raise WGCathedralPhaseEvent
```

`WgPinBody` is private in `Content.Server/_WG/Planets/StarSystemMapSystem.Wolfgate.cs`. Add there, in the same partial:

```csharp
/// Puts one more planet on a map mid-round, drawn and pinned as the system's own are.
public EntityUid WgAddPlanet(Entity<StarSystemMapComponent> map, ProtoId<PlanetTypePrototype> type, Vector2 at);
/// Takes it off again. The caller must have cleared the body's Network first.
public void WgRemovePlanet(Entity<StarSystemMapComponent> map, EntityUid body);
```

**Don't call `RegisterPlanet`** for the sector body. It would build the surface's network again. `ApplySurface` alone
gives the component and the registry's `GetPlanets()` finds it.

### Sink

```
1. orbit.Planet = pocketBody; network.Planet = pocketBody; Dirty both
2. sector body: Network = null; OrbitMap = null         <- BEFORE deleting
3. extra planet off the list; Dirty
4. WgRemovePlanet
5. Phase = Under, raise the event
```

Step 2 matters most of all. `WGPlanetRegistrySystem.OnSectorPlanetShutdown` deletes the network a body names, and with
it the whole world and everyone on it. `CathedralRisingTest.SinkingKeepsTheWorld` exists for this line.

### Leaving orbit while up

`TryLeaveOrbit` and the lift-off path send a ship to the body's map at the ship's own world position. The world's layers
are centred on the pocket body's place, so in the sector that is the wrong spot by tens of kilometres. Both files are
ours, and `WGPlanetNetworkComponent.Centre` already holds where the layers are centred:

```csharp
var at = shipPos - network.Centre + _transform.GetWorldPosition(body);
```

For every ordinary world `Centre` equals the body's position and nothing changes. Entering works without a change, since
the hop clamps into the world's circle (`FindSpot`, `InsideCircle`), but the ship arrives on the wrong bearing. Apply
the inverse offset in `TryEnterOrbit` before `_hop.TryStart`.

A ship halfway through a hop when the body changes: `WGPlanetHopComponent` holds the target map. If the target is the
sector and the world has just sunk, let it finish. It left in time.

### Drawing it on clients

Clients never see the body's planet data as an entity; they build `PlanetarySystem` from the star system's prototype.
`StarSystemMapComponent` is networked with one field. Add a second (Far Horizons code: Starlight licence, markers
needed):

```csharp
// WOLFGATE(Cathedral): planets added to the map mid-round
[ViewVariables, AutoNetworkedField] public List<WGExtraPlanet> WgExtraPlanets = new();
```

`WGExtraPlanet` is a `[Serializable, NetSerializable]` record of `ProtoId<PlanetTypePrototype> Type` and `Vector2
Position`, in `Content.Shared/_WG/Cathedral`. The shared and client build paths append one `new Planet(type, protoMan,
position)` for each **after** `BuildPlanetarySystem`, in one shared helper. `PlanetOverlay` rebuilds its shaders when
the list object changes, which a rebuild always gives it. Server-side `StarSystem.Planets` must get it too: radar range
rings, the contract areas and the scan reader use that list.

What reads the list and so needs nothing more: `ShuttleMapControl` and `ShuttleNavControl` (`.FarHorizons`), the map's
planet background, `WGPlanetScopeSprites`, planet signals, `WGPlanetScanReader`. Look at each once on a real client:
radar label, map disc, scope sprite.

**`WGPlanetApproachOverlay` does need a change.** It builds the system afresh from its prototype and takes the nearest
planet, so on the hop into this world it would show another one. The fix is in [Orbit](Orbit.md), with what the disc
shows, how it arrives and how it leaves.

## Warnings

`WGCathedralWarningSystem`, on `WGCathedralPhaseEvent`. It uses `WGFragmentText` for the corrupted lines, as fragments
do.

| When | What |
|---|---|
| Tolling starts | Announcement with range and bearing (`WGReaverCampaignSystem.Kilometres/Bearing`), never corrupted, and the feast's name and rule |
| Each stroke, four of them | One low bell on every station and crewed ship, and the lights dip for half a second. Nothing is shaken and nothing breaks. It is exactly as loud everywhere |
| At each stroke | Pets on stations turn a quarter of the way to its bearing, all together, and by the fourth they are facing it. Only the rotation is set. Nothing marks a pet, so take living mobs on a station's grid that can be petted (`InteractionPopupComponent`), aren't humanoid and have no player |
| Between strokes | **A call, and no answer.** A voice on the common channel says the first half of one of the twelve pairs ([Voices](Voices.md#call-and-answer)). If anyone answers it rightly on that channel before the next stroke, their candle is lit before they come ([Strange](Strange.md#the-field-of-candles)) and the first pilgrim they meet thanks them. Nobody is told either thing |
| It rises | Announcement. The Dies Irae for everyone within 20 km for two minutes |
| 5 minutes before it sinks | Announcement to the sector and a louder one on the world: how long, and that the rift is the way back after |
| The last stroke but one | On the world only, the bell doesn't stop: it is struck on every beat until the end |
| It sinks | Everyone on it: "The sky goes out." |

Planets without a working transceiver miss announcements (`WGPlanetCommsSystem.TryNarrow`). That is as for any other.
The world itself has no transceiver, so its own warnings are sent straight to `Visitors`.

The dip in the lights is the client's: the world drawn at 0.55 for half a second, eased both ways, under the interface.
No lamp is touched, so nothing about power has to know. With reduced motion on it is 0.8.

## What is taken along

Everything on the layers simply stays on them: they never move. Nothing has to be carried.

- **Ships in orbit** when it sinks are in the pocket's orbit now. They leave into the pocket, then by the rift.
- **Players over 100 km from home with a dead drive** need fuel and air. The pocket's rift leaves them in the deep Coda.
  The torn chapel is the way for those with no ship.
- **Docked to something outside** can't happen: orbit is another map.
- **Ships left with nobody of theirs aboard** go to the Slipway ([Strange](Strange.md#the-measured-ship)).
- **SSD:** they have been [put to bed](People.md#whoever-falls-asleep-is-put-to-bed), and are in it next time. Cryo is
  as anywhere.

## Edge cases

- **Cleanup:** grids on the layers are kept from the cleanup sweep as on any planet. The gate, both bodies:
  `CleanupImmune`.
- **Encounters, contracts and gravity wells** treat a sector body as a planet from the moment it has
  `WGSectorPlanetComponent`. Contracts must not pick it as a world for ordinary jobs: `sanctioned: false`, and leave
  `WGSurfaceCathedral` out of `WGContractSystem.Areas`' worlds by name.
- **Two sectors with a Lattice:** the world is one per round, on the first. Others get none.
- **Admin `rise x y`** ignores the clock and the feast's cooldown but not the placement rules, unless given `force`.

## Tests

- `WGCathedralClockTest`, `WGCathedralPlacementTest` (unit): 2,000 seeded sectors with 5 to 9 worlds and 10 to 30
  stations out to 27 km; every spot returned passes every rule, and a crowded sector returns null rather than a bad
  spot. Deaths pull it: the pick is the nearest passing candidate to the densest cluster.
- `CathedralRisingTest` (integration, `CathedralWorldFixture`):
  - `RisesAndSinks`: the body appears with the network's maps, `orbit.Planet` follows it, then all is as before.
  - `SinkingKeepsTheWorld`: a mob on the ground, a ship in orbit, one in the crypts; after sinking they are all still
    there and the network's maps exist.
  - `LeavesWhereItIs`: a ship leaving orbit while up comes out within the orbit range of the sector body; while under,
    by the pocket body.
  - `ClientsHearOfIt`: the client's `StarSystem.Planets` gains one and loses it.
  - `KeystoneSendsItBack`.
- On a real client: rise and sink with an observer watching the sky and the radar. Tests can't see overlays.

## Open

- Should ships in orbit when it sinks be allowed out into the sector for the first minute? Proposed: no. The warning is
  long.
