# The church

The building at the centre. Step 5 of [Plan](Plan.md). What each room does is in [Rooms](Rooms.md), and every tile of it
in [Floors](Floors.md#the-church).

## What players meet

A black church a hundred tiles long, lit from inside. Great doors that don't open to strangers. Behind them a nave full
of benches, people sitting in some of them with their eyes shut, and at the far end an altar with the Keystone on it.

After a while they see what it is made of. The ribs of the roof are a keel's frames, upside down. The windows are
canopies. The benches have holes where the belts were.

**Decided:** one great church. It is no refuge after Tacet, and nothing about it finishes the Cathedral for good.

## The map

`Resources/Maps/_WG/Cathedral/church.yml` and `church_1.yml` to `church_4.yml`, a file for each storey. The chapels'
maps lie beside them: `belfry`, `kennel`, `slipway`, `organloft`, `charnelhouse` and `cells`, each with its roof as `_1`
(the Belfry has two floors and then a roof), and `torn`, which has none. How they are drawn is in [Mapping](Mapping.md).
What the scrapped church taught, and cost most:

- **No room without a reason to enter it.** Half the old rooms did nothing. Every room below has a use in Rooms.md.
- **Groups, not scatter.** Each corner says what happened there.
- **The seated must not look like a pattern.** At least six sprites, mixed poses, gaps.

### What it is made of

Ships ([Look](Look.md#the-one-idea)). Hull plate for walls, course on course, with a name here and there; canopy glass;
handrail for the altar rail; the Precentor stands on a pilot's dais. **The lowest course isn't.** It is black stone, cut
square by somebody else, and the masons start on the second. In the north wall, on the outside, is the course they
haven't finished ([Strange](Strange.md#the-measured-ship)).

Only MetaData, Transform, MapGrid, Roof and DecalGrid on the grid. Unlisted grid components make the merge skip the
site. No decals on lattice or on the plating corners under diagonal walls: one of those stops the whole merge.

### Rooms

Footprint 61 wide by 97 long, door south. North is up. [Floors](Floors.md#the-church) has it tile by tile; this is how
the rooms lie.

```
             +-----------------------+
             |     Chapter House     |          23 x 15
        +----+-----------+-----------+----+
        | Vestry | High altar | Reliquary |     15 x 13 | 23 x 13 | 15 x 13
   +----+--------+            +-----------+----+
   |  Chapel of  |   Choir    |  Font and     |  transepts 17 x 19 each side
   |  Ships      | (Precentor)|  crypt stair  |
   +----+--------+------------+-----------+----+
        | Confes-|            | Cloister  |
        | sionals|    Nave    | Wall of   |     nave 19 x 34, middle aisle 3,
        | Scrip- |  120 pews  | Names,    |     side aisle 3 on either side
        | torium |            | garth     |
        +--------+----+  +----+-----------+
                 |  Porch  |                    15 x 9, the Toll
                 +---++++--+
```

- **Pews:** two blocks of 12 rows, 6 seats to a row. Five of them count, 120 in all, each a `WGCathedralPew`
  ([Pews](Pews.md)). **The sixth, on the aisle, is always empty** and has a name on it: 24 places kept.
- **Pigeonholes** along the porch's west side, 24 of them, one for each visitor's [lost
  things](Rooms.md#what-you-dropped).
- **The porch wall** has the twelve calls cut into it to the left of the doors, over the pigeonholes, and the twelve
  answers to the right, over the slate, not in the same order ([Voices](Voices.md#call-and-answer)). Examine them to
  read them: `WGCathedralCallWall` and `WGCathedralAnswerWall`.
- **Doors:** the Toll's doors porch to nave, the great doors beside them (inside only). Both shut by themselves once
  nobody has stood in them for four seconds, unless the Toll is paid or the Vigil is over
  (`WGCathedralSystem.ShutDoors`). One side door from the cloister to the close, locked, breakable. One from the Vestry
  to the close, unlocked: the servants' way in. The crypt stair.
- **The crypt stair** goes down to a round room under the crossing, where the six passages meet
  ([Crypts](Crypts.md#the-one-that-is-recording)). Its floor is the same black stone as the lowest course of the walls,
  and it has been burned.
- **The steeple** stands over the choir on four piers ([Steeple](Steeple.md)). The north-east one has a small door in
  it, not locked, and a stair. The choir's floor is open to the well above it. Its deck on the first air layer has a
  door onto the ridge of the nave's roof.
- **Sight:** nothing stands between the south door and the altar, but a screen shows seven tiles of the way at a time.
  The altar is walked to, not seen ([Floors](Floors.md#the-church)). The piers between the bays give cover along the
  aisles.
- **Light:** the windows light the close for 8 tiles, and the front rows of [those who stand there](Land.md#the-close).
  Inside, the road's own lamps and the candles.

### Walls

- The church's outer walls and columns can't be damaged: a wall prototype with no `Destructible` and full explosion
  resistance. Otherwise the first crew with a breaching charge makes the Toll, the Way and the crypts pointless.
- Windows are 4 tiles up in story terms: drawn on the wall, not openings.
- Inner walls, furniture and the two side doors break as anything does, loudly.

## Placing it

The centre is known, so it doesn't go through the POI tables. In `WGCathedralLandSystem`, after the tiles are laid:

1. Load the map to a staging map, then merge it into the ground at the plan's `Church` box. `WGPlanetPoiSystem` does
   exactly this for cities, a level a tick (`Content.Server/_WG/PlanetCities/WGPlanetPoiSystem.Cities.cs`,
   `LoadCityLevelAsync`, `BuildCityAsync`) and for sites (`.Loading.cs`, `.MergeSlices.cs`). Add one public method in a
   partial there: `Task<bool> WgStampAsync(EntityUid ground, ResPath path, Vector2i origin, int quarter)`, using the
   same steps, so there is one merge in the codebase.
2. Pin its tiles, so the biome grows nothing in it.
3. The same for each chapel. Neither the church nor a chapel is turned: they are drawn the right way up.
4. The Belfry's two floors go over it on the two air layers, onto the same grids as the steeple's hold and mess
   ([Steeple](Steeple.md#the-build)): each layer has one grid, `CanSplit` is off, and islands on it don't mind. The rope
   comes in through the roof of the upper one, and the bell goes down through both when its chains are cut.

Because the merge puts everything on the ground's grid, `WGCathedralGrid` on the ground is enough for every old rite.
The fused grid is why `WgStampAsync` must be used and not `TryLoadOperationSite`, which leaves a separate grid.

A cavern mouth claims one spot in each 96-tile cell before sites are placed, so a footprint of 61 by 97 always holds
one. The planner runs before the mouths, so pin the box as the plan is made: a mouth never takes a pinned tile
(`WGCavernMouthSystem.Claims.cs`, `Block.Pinned`).

## What moves in with it

| Old fitting | Where | Change |
|---|---|---|
| Toll bier and doors | Porch | None |
| Great doors | Porch | None |
| Singing pipes, the Throat | Round the choir | The Organ Loft chapel now holds the Throat. The church keeps 8 pipes |
| Congregants | Pews | Filled by [Pews](Pews.md), no longer mapped |
| Wall of Names | Cloister | None |
| Lectern, ossuary | Scriptorium, crypt stair | The ossuary's skulls become helmets: one on a shelf for each of the round's dead, visor to the wall. Same component, new sprite ([Look](Look.md#never)) |
| Confessional | West aisle | Skip whispered lines |
| Reliquary cases | Reliquary | Locked ([Rooms](Rooms.md)) |
| Altar and Keystone | High altar | [Plan](Plan.md), what must change |
| Watchers | Columns, crypt stair, the door onto the roof, chapel doors | Walk on the stroke ([People](People.md#the-watchers)). The Vigil still wakes some for good |
| Great bell | The Belfry chapel | Rung by its ringer, or by hand |

`HymnSounds` asks for any pipe on the grid, and the grid is now the whole ground. That still works: the hymn stops when
the last pipe is broken, wherever it is.

## The hymn inside

The old loop is replaced by a `WGSongSource` at the choir: the world's one song with every voice in it, at the same bar
as outside ([Sound](Sound.md#in-time)). Its `Silent` is set when the Throat and all the pipes are gone. While it plays,
seated congregants sleep. Each visitor hears that one voice is missing, and it seems to be missing from an empty seat.
For 16 seconds of every breath it is that voice's turn, and every sleeper in the nave turns their head to that visitor
and waits ([Sound](Sound.md#in-the-nave-they-look-at-you)).

## Tests

- `CathedralWorldTest.TheShardStands`: one altar, one bier, eight pipes, 120 seats and 24 that are kept, four great
  doors and the Toll's three, all of it on the ground's own grid and under a roof, and stairs that lead somewhere.
- `CathedralMapTest`: the maps fit their boxes, every room is reached from outside with the doors open, and nothing
  stands on the way of those who walk there.
- `CathedralSystemsTest`, `CathedralKeystoneTest` and `CathedralVigilTest`: the rites, on `CathedralTestGround`.
- Render the map after every change and look at what the eye goes to first.
