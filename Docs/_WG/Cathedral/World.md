# The world

Ground, sky, weather, light, sound and levels. Step 1 of [Plan](Plan.md).

## What it is

A dead country under low cloud, always at dusk. Grey grass, ash, black trees with nothing on them, and roads lit by
lamps someone still tends. From orbit it is bone-pale and wine-dark under low cloud, with one steeple at the pole and
six lit roads ([Orbit](Orbit.md)).

It looks like a place that has been left. It is the reverse: it is kept, every hour, by people who all do the same thing
at the same time, and what is strange about it follows from that ([Laws](Laws.md)). There is a second country in the
same place, for those who shut their eyes ([Sight](Sight.md)). How both are drawn is in [Look](Look.md).

**Decided:** pilgrim world, one great church, graveyards, dead villages, roads and chapels.

It is built like Vallum (`Resources/Prototypes/_WG/TrenchWar/world.yml`). Copy that file and change what this document
says.

## Prototypes

In `Resources/Prototypes/_WG/Cathedral/world.yml`:

| Type | ID | Values |
|---|---|---|
| `planetPalette` | `WGPaletteCathedral` | ash `#3C343C`, wine `#542A32`, bone `#B8AC99`, air `#9987A8` |
| `planetaryAtmosphereType` | `WGAtmosphereCathedral` | colour `#6E6780`, thickness 0.12, cloudCoverage 0.8, cloudDensity 0.9 |
| `planetType` | `WGPlanetCathedral` | name by the lore's name for it (see Open), shader `WGCathedralWorld`, `earthMass: 1.9`, `customData` float `reach: 2.4` |
| `starSystem` | `WGSystemCathedral` | star `WGStarPale`, one planet at distance 6500, angle 5.6, so the light falls from the upper left |
| `wgPocket` | `WGPocketCathedral` | **`weight: 0`**, so no Rest ever rolls it; `riftDistance: 3500`; `song: cathedral-far` (one low voice, [Sound](Sound.md)); no `orbit` |
| `wgPlanetSurface` | `WGSurfaceCathedral` | below |
| `planet` | `WGCathedralSurface` | biome `WGBiomeCathedral`, mapLight `#7c7288`, breathable air at 281 K |
| `biomeTemplate` | `WGBiomeCathedral` | below |
| `wgPlanetWeather` | `WGPlanetWeatherCathedral` | perpetual, ash fall light and medium, `initialHour: 18`, `dayTemperatureSwing: 0` |
| `wgPlanetAmbience` | `WGPlanetAmbienceCathedral` | no loop: the wind keeps the breath ([Sound](Sound.md#the-build)). One-shots every 60 to 120 s: a cart, a door, a hull's creak |
| `wgCavern` | `WGCavernCathedral` | surface `WGSurfaceCathedral`, level `WGCavernCathedralLevel` |
| `planet`, `biomeTemplate` | `WGCavernCathedralLevel`, `WGCavernBiomeCathedral` | the crypts |

The surface:

```yaml
- type: wgPlanetSurface
  id: WGSurfaceCathedral
  planetType: WGPlanetCathedral
  ground: WGCathedralSurface
  radius: 320
  airLayers: 2
  cloudLayer: true
  orbitRange: 2000
  buildAtRoundStart: false
  sanctioned: false              # the console asks before entering, and says why
  entryWarning: wg-cathedral-world-entry
  boundaryTile: null             # no rim: the world has no edge (below)
  groundComponents:
  - type: CEZLevelRoof
  - type: CEZGroundLayer
  - type: WGCathedralGrid        # the old rites find their fittings by this
  - type: WGCathedralLand        # the planner (Land)
  - type: WGChoirHome
  airComponents:   [ MapLight, Gravity, WGChoirHome ]
  cloudComponents: [ WGChoirHome ]
  orbitComponents: [ MapLight, WGChoirHome ]
```

`WGChoirHome` exists (Lattice module) and does two things already: nobody who answers the song on such a map turns
Remade, and a member who dies there rises whole. The crypts get it when they are built, since a surface has no list for
lower layers: subscribe `WGPlanetNetworkBuiltEvent` and add it to each of `Lower`.

The registry keeps one surface to a planet type, so nothing else may use `WGPlanetCathedral`. The test surface
(`WGSurfaceCathedralTest`) needs a planet type of its own.

## Ground

The planner ([Land](Land.md)) lays marker tiles first; the biome grows what stands on them, last in the list with
`threshold: -1`, as Vallum's earthworks do. In order:

1. `WGFloorCathedralAsh` everywhere.
2. `WGFloorCathedralGrass` in wide blots (OpenSimplex2, frequency 0.03, threshold 0.1).
3. `WGFloorCathedralMarsh` only where the planner puts it. The marsh is a place, not noise.
4. Dead trees, thicker near the edge. A biome has no idea where the edge is, so the planner lays `WGFloorCathedralWood`
   in the outer 60 tiles and the trees grow on that.
5. Loose stones, thorns, old candles, buttons: `allowedTiles: [Ash, Grass]`, thresholds 0.9 and up.
6. LostWorlds records on `WGFloorCathedralCottage`, threshold 0.93. New scraps, ID prefix `WGLostWorldsScrapCathedral`.
7. What each planner tile grows: walls on `WGFloorCathedralWall`, headstones on `WGFloorCathedralGrave`, lamps on
   `WGFloorCathedralLamp`, hedges, pews, kerbs.

Every tile here answers `WGTerrainOpenTilesEvent` (add them all when `Tiles` holds the ash), or indoors the ground would
count as a room with no air of its own. `WGTrenchWorldSystem.OnTerrainOpenTiles` is the one to copy. Ground cover needs
nothing from us: it has no list of tiles, and its footprints are in snow only.

## Light

- `mapLight` is constant, and the weather's clock must not lift it. The hour is `initialHour * 60 + elapsed * 1440 /
  daySeconds`, so `initialHour: 18` with `daySeconds: 100000000` holds the dusk for any round. No new field is needed.
- Road lamps are the light that matters: `WGCathedralLamp`, radius 7, energy 1.2, `#d8a86a`, 11 tiles apart. Each is
  `Lit` or not ([People](People.md), the lamplighter). Two lamps' light just meets between them. With one out there is a
  dark gap of eight.
- **Light from below,** `#ffe0b8`, comes and goes with the breath: wells, stairs, open graves
  ([Laws](Laws.md#1-it-breathes)). Under the alarm it is red, as from space.
- **Why it is always dusk.** The church is at the pole. The sun goes round behind the cloud, low, once in six breaths,
  and never comes up. The steeple's shadow goes round with it: [the hand](Laws.md#the-hand).
- **All other shadows point at the church.** No sun casts them. `SunShadowComponent` is on the ground with its cycle
  off, and each client turns it.
- The map's colour is one of two: `#7c7288` as it is, `#c8a070` as it is sung, by each client's own eyes
  ([Sight](Sight.md#the-build)).

## No edge

Every other world stops at a wall of rock. This one hasn't got one. Past the last trees the ash thickens until you can
see four tiles, and if you go straight on it thins again, and there are trees, and a lamp, and it is the road on the far
side. You have been walking toward the church since you turned your back on it.

- **How:** `WGNoEdgeSystem` sweeps `Visitors` every 0.25 s. One further out than 312 is moved to `-p`, scaled to 309,
  with whoever they pull. Facing and walking are left alone: going out at one side is coming in at the other. The
  barrier the bounds module puts round every world stands at 320 when `BoundaryTile` is null, so nobody ever reaches it.
  Set it so.
- **What hides it:** from 300 out the ash closes in. A client-side dark edge, from 16 tiles down to 4, by distance from
  the centre. Both ends of the step look the same because at 4 tiles there is nothing to see but ash.
- Ships in the air are turned back as on any world. A ship can't land past 300.
- **The processions go over it,** once in each round they make ([People](People.md#the-procession)). Their own system
  carries each of them across as they come to it, so a file is for a while half here and half on the other side. So does
  whoever else walks right round ([People](People.md#the-timetable)). Nobody stands about there. Hounds that chase
  someone through lose them, and sit down, and look at the place.
- Nobody can be stranded in the outskirts, and nobody can wait outside. Every way leads to the church.

## The crypts

One lower level, cut like Vallum's Saps: `WGCavernCathedral` with a biome that starts from `WGCavernBiomeAsclepiu`. The
planner owns its passages and lays them on `WGPlanetNetworkBuiltEvent`, whose `Lower` holds the level's map.
`WGPlanetPreloadStartingEvent` is raised for the ground only, never for a level under it.

- Its own mouths come up only in graveyards: `mouths.groundTiles: [WGFloorCathedralYard]`.
- Seven more ways down are placed by the planner: one in each chapel and one in the church. They use the cavern's stairs
  prototype directly.

## Sound

Its own document: [Sound](Sound.md). One song, in time with the breath and at the same bar for everyone, sung by more or
fewer voices from place to place. The table of places is there. What this step needs is the wind out and in.

**Radio.** There is no transceiver, so headsets are dead here, as on any such world. What works is the crew channel
(`WGCrew`) and handhelds (`WGPlanetCommsSystem.ExemptChannels`). The Organ Loft spoils both while it plays
([Chapels](Chapels.md#organ-loft)).

## From orbit

Its own document: [Orbit](Orbit.md). Until step 3 the plain rocky planet shader stands in for it.

## Numbers

| What | Value | Why |
|---|---|---|
| Radius | 320 | Merak's. 71 s edge to church at a sprint (4.5 tiles/s), 128 s at a walk (2.5): a breath, or not quite two |
| Preload | Yes | The planner needs it, and nothing may pop in on a road |
| Gravity, air | Normal, breathable | People should be able to walk in with nothing |
| Temperature | 281 K | Cold, not deadly |

## Edge cases

- **Forming takes minutes.** A world of this size is the slowest thing in the module. It must be asked for early: when a
  Choir ship first enters the pocket, or when the first warning of a rise goes out, whichever comes first
  ([Rising](Rising.md)). A ship that reaches orbit first sees the usual forming bar.
- **`wg.planet_networks` off:** no world, no rift, no rise. `World` is null and every system returns early.
- **Ships land anywhere open.** That is wanted. Trees and graves are crushed as on any world.
- **Setting down over a building is refused already.** `WgHoldsOffObstacles` keeps the hull hovering and tells its pilot
  "landing blocked" while a wall, window or door is under it (`WGLandingSurveySystem.IsBlockingObstacle`).
- **A crash is not refused.** It breaks everything solid and anchored within 1 m of the hull, built walls too, and
  again at every bite of the skid (`WgClearLandingObstacles`), and crushes whatever else is under her (`Smimsh`). For a
  village, a wall or a chapel that is right: a ship through the roof gets through every part of a chapel it touches at
  once. They still go one to a stroke, and somebody still has to see it ([Chapels](Chapels.md#breaking)).
- **The church has to stand.** Its walls, windows, piers, great doors and stairs carry `FTLSmashImmune`, and so does
  what nothing would put back inside it: the altar, the pulpit, the chart table, the Toll's bier, the Wall of Names, the
  calls and answers in the porch, the Reliquary's cases, the Keystone and the Lantern. Pews, benches and whoever sits on
  them have no such luck. A ship that slides into a wall is turned back by it (`WgPloughThroughWalls`); one that falls
  across it lies across it. It also spares warheads and signal beacons under a crash, on every world.

## Tests

- `CathedralWorldTest.Builds`: the network builds, ground preloads, every layer and the crypts carry `WGChoirHome`, the
  ground carries `WGCathedralGrid`, a human stands and breathes for 60 s.
- `CathedralWorldTest.PocketIsNeverRolled`: `WGPocketCathedral` has weight 0.
- `CathedralWorldTest.ACrashSparesTheChurch`: a hull crashed on the west wall leaves it standing; one crashed on a
  village wall doesn't.
- `CathedralWorldTest.NoEdge`: a mob walked straight out at five bearings comes in opposite, still facing the way it was
  going, with the one it pulls; a hull can't be landed past 300.
- The existing per-world checks (surface has a weather, ambience and cavern) pick it up; run `Planets` and `Caverns`
  fixtures.

## Open

- **Its name on charts.** The church is the Cathedral. The world needs a name a pilot would read off a radar.
