# The land

Roads, chapels, villages, graveyards and the passages under them. Step 4 of [Plan](Plan.md).

## What players meet

They land in a field at the edge of dead woods. At the first lamp stand several hundred pairs of shoes. A lit road leads
in, graves on both sides, and a chapel stands beside it two thirds of the way out. Past the chapel the road runs on
between more graves until the ground opens and the church is there, with nothing to hide behind for seventy tiles.

If they stand still for a minute, the graves open, light comes up, and the headstones lift out of the ground one after
another and go. A little later they come back.

**Decided:** graveyards, dead villages, roads and chapels round one great church.

## The planner

`WGCathedralPlanner.Plan(int seed, int radius)` in `Content.Server/_WG/Cathedral/Land`. Pure and static, like
`WGTrenchPlanner`: no entities, no prototypes, the same plan from the same seed. All positions are tiles from the
world's centre. It returns:

```csharp
public sealed class WGCathedralPlan
{
    public Dictionary<Vector2i, WGCathedralCell> Cells;      // what tile to lay where, on the ground
    public Dictionary<Vector2i, WGCathedralCell> Crypts;     // the same for the level below
    public WGCathedralRoad[] Roads;                          // 6: Bearing, Centreline (tiles, edge to church), Lamps
    public WGCathedralChapelSite[] Chapels;                  // 6: Kind, Road, Centre, Quarter (0: never turned), Door
    public List<WGCathedralSite> Sites;                      // Kind (Village, Yard, Marsh, strange ones), Bounds, Seed
    public List<Box2i> Landings;                             // open fields for ships
    public List<Vector2i> WaysDown;                          // ground tiles with a stair, same tile on the crypts
    public Box2i Church;                                     // the church's footprint, door to the south
}
```

`WGCathedralCell`: Road, RoadEdge, Lamp, Grave, OpenGrave, Yard, YardWall, YardGate, Cottage, CottageWall, Hedge, Wood,
Marsh, Bridge, Field, Close, SungDoor, Passage, PassageCell, OneRoom. Each maps to one marker tile; the biome grows what
stands on it ([World](World.md)).

### Order of planning

Later steps never overwrite earlier ones unless it says so.

1. **The church and its close.** Footprint 61 by 97 at the centre, door south. Everything within 70 tiles is Close: bare
   plate and nothing taller than a kerb ([The close](#the-close)).
2. **Six roads, in three pairs.** Three are drawn, and the other three are those turned half round, tile for tile: the
   road across the church bends as this one does, the other way about. Walk off the end of one and you are on the end of
   its other ([World](World.md#no-edge)). Bearings 60 degrees apart from a seeded start, each pair moved by up to 5. A
   road is a polyline from radius 70 to 300, bent by one slow sine of up to 14 tiles. Five tiles wide, one of edge on
   each side. Where two columns differ, fill the cells between (the trench planner's lesson, or the road breaks). One
   road, never the Cells' own, is straight from radius 84 to 150: [the Long Road](Strange.md#the-long-road), in three
   thirds that are the same to the tile, with a footpath round it 14 tiles out on one side and hedges between. Nothing
   else is planned within 18 tiles of that stretch.
3. **The close ring.** A road of the same width at radius 66 joins all six and the church's south door.
4. **Chapels.** One to a road at radius 195 to 215, each exactly opposite another, its middle about 19 tiles to one
   side. Its door is always to the south, with a forecourt before it, and a path goes from there round the walls to the
   road. Footprint 25 by 25. Kinds are shuffled by the seed, but **the Belfry always stands across from the Cells.**
   What is done at one is heard a breath later at the other ([Chapels](Chapels.md#the-state)). Each stands in a yard of
   its own, 24 across from the middle, with straight rows of stones and a path round the walls, cut short by the road.
5. **The Round.** A footpath two tiles wide at radius about 205 that joins the six chapels, bridged where it crosses the
   marsh. It is what makes the Penitent's Way walkable: 1,290 tiles, about 8 and a half minutes at a walk.
6. **The six fields between the roads,** in this order, or the large things don't fit:
   - in every second field, three in all, a **village** of 5 to 9 cottages round a well, 44 across, radius 165 to 245.
     There are four maps for them, one of which is the [Wrong Station](Strange.md#the-wrong-station), and a world has
     three of the four.
     Opposite each lies a field without one;
   - in those, a **lone well** at the very point across from the village's, `-p` to the tile, on 9 by 9 of bare ground.
     It is placed in the same try as its village ([Strange](Strange.md#the-wells));
   - in the same three, one each: the **Mirror Dock** (60 by 60, radius 150 to 285), the **marsh** (a blot 60 across,
     radius 130 to 250) and the **Field of Candles** (40 across, radius 120 to 270) ([Strange](Strange.md));
   - the **torn chapel** ([Rooms](Rooms.md#the-torn-chapel)), radius 285 to 298, in a field beside the marsh's and not
     beside the Cells;
   - in every field a walled **graveyard** (30 by 24 to 40 by 30) at radius 110 to 160 and a **landing field** (40 by
     40) at 248 to 285.

   200 tries for each. At these sizes everything finds a place but a graveyard in one field of a hundred, and that field
   goes without.
7. **Lanes.** Two tiles wide, hedged on both sides, from every village, graveyard, the Mirror Dock and the Candles to
   the nearest road. Pilgrims come out of the villages by them. Two in three have a bend you can't see round.
8. **Woods** fill what is left beyond radius 260.
9. **Graves** line every road on both sides, 2 to 5 tiles off, in two straight rows with uneven spaces, and gaps of 6 to
   12 every so often. An even row reads as a fence. One in eight is **open:** a hole to stand in, with light in it when
   the world is.
10. **Lamps** alternate sides every 11 tiles along each centreline.
11. **Set pieces** ([Look](Look.md#set-pieces)): the shoes by the lamp nearest each landing field, on the side the crew
    comes from (where there is no room, by the next lamp towards the church), and a last heap at the end of every road;
    the other eleven dealt out, one of each, to roadsides, yards and villages, never two within 40 tiles.
12. **The Convoy's way** ([Strange](Strange.md#the-convoy)): once round the world outside the chapels, wide enough for
    a hull. Nothing grows on it (`Track`), and two furrows run along it (`Rut`).
12. **Sung doors** ([Sight](Sight.md#sung-doors)), twelve, in walls that have open ground on both sides. **Marks,**
    about forty, by their own rules ([Sight](Sight.md#marks)).
13. **The crypts** are planned last, from the finished ground. The One Room is laid there in rock no passage comes near.

### The crypts

- A passage 3 wide from under each chapel to under the church, with two or three doglegs. Never under the marsh.
- Every 35 to 45 tiles a cell of 7 by 5 opens off it. One on each passage is a dissenter's hiding place, behind a loose
  wall panel; the rest hold sarcophagi (`WGCathedralSarcophagus`, 1 in 4 wakes).
- Two of the six passages are joined by a cross passage, so there is one way round.
- **Two wall tiles in three along a passage are shelves,** and the shelves are full of ships' recorders, all talking.
  What that is, and what it does to being heard, is [Crypts](Crypts.md). One watcher stands in each passage, past the
  second dogleg.
- **The six meet in a round room 9 across, under the church's crossing,** and come into it along the rays of a burn on
  its floor. The stair up is off that room, under the east transept.
- Loose boxes: three standing places to a passage, never two within 20 tiles.
- Stairs: under each chapel, that one under the church, and the cavern's own mouths in graveyards.
- On the open breath, seen from the ground, light comes up the stairs. Seen from the crypts it comes down them.

### The close

Seventy tiles of open ground round the church, and nothing on it. Everyone who comes to it for the first time stops at
the edge. It looks like the one place on the world where there is nobody.

**Worn into the plate are pairs of hollows, the size of bare feet, heels together.** They are in rows, with uneven
spaces, and all of them point at the church. The deepest are by the great door. Out at the edge of them the last few
have hardly marked the ground. Nothing says what they are.

Pilgrims who cross the close don't go straight over it. They turn aside, and aside again, for nothing. (Once there are
more than 2,370 there is no way left between them, and from then on the pilgrims keep to the roads and the ring.)

**Shut your eyes, and all of them are standing there.** People, in rows, to every edge of what you can see, with their
backs to you, in the clothes they worked in, looking at the church. They make room as you come through, half a step, and
close up behind you. There is one for every name on the Wall ([Rooms](Rooms.md)), but for those who have a seat. There
are seats inside, plenty of them, with nobody in them. They are waiting to be asked in.

- **It grows,** from round to round, and is the only thing here that does. Each death in the sector that puts a name on
  the Wall puts one more pair of hollows at the edge of the crowd. A crew that comes back to the ship one short can find
  the pair that wasn't there when they landed.
- **How many.** The close is about 9,480 tiles, and at first one in four of them is a place, 2,370. The first name has
  the place nearest the great door, and each after it the next nearest that is left. When those are gone the spaces
  between them are filled in the same order. The first 300 places are taken from the start, by names off the pilgrims'
  list, or there would be nobody there in the week this is new.
- **Put the cursor on one and it has a name,** written over their head. "{ $name }. Waiting to be asked in." Someone
  who is on the Wall themselves finds their own hollows lit white, as the lamps to their grave are ([Sight](Sight.md)),
  and somebody in them who never turns round.
- **They are company, and they are a warning.** Nobody can hide among them: they have no bodies, and to open eyes you
  are alone on bare ground. But if anyone on the close has noticed you, those round you turn their heads to look at who
  it is, and have stopped smiling. When the alarm rings they have all turned round.
- When [the hand](Laws.md#the-hand) goes over them they lift their faces, row by row, all the way across.
- With open eyes and some Drift there are a few of them, one here, one there, each at its own point ([Sight](Sight.md)).
  That is worse than all of them.
- The Choir and the returned never see the close empty. To them it is a square full of people on a fine evening. **Once
  in each rising a member who stands in the porch or just before it may ask one of them in,** by saying the whole of
  their name. The great doors open. It fills a pew, like any other ([Pews](Pews.md#filling-and-emptying)), and for as
  long as they sit there those hollows are empty. Members will ask for their friends.
- With all six chapels gone there is nobody there, whoever looks. The hollows stay.
- Roads, the ring and 4 tiles before every door are kept clear. The church's windows light the nearest 8 tiles.
- Nothing to forage comes up here or anywhere else on the world, crypts included (`WGBarrenGround`).

**The build.** `WGStanding`, shared and pure: every tile of the close that may be a place, in order (one in four first,
by a hash of the tile, then by distance from the great door), worked out once. `WGStandingSystem` has the names by
place: the made-up ones, everybody who was lost before this round in the order they were, and this round's dead. It
sends how many there are and which places are empty, and each player the tile that is their own. Hollows and people are
drawn by `WGCathedralCloseOverlay`, only those in view, the depth of the hollows by how old they are. A name is asked
for when the cursor is on somebody, two a second at most, and the server gives it only to those who can see them.

### Somewhere to hide

The road is bare of stones for half of every breath, so what cover there is has to be known:

- **An open grave.** Climb in with an empty hand (1 s) or have somebody lay you in it, and you are below the ground, one
  to a grave. Eyes on the road don't see you, ears hear you, hounds find you. While the world is open and the Charnel
  House is kept you are lit from beneath, and anyone within 3 tiles sees you. Whoever is after you and saw you get in
  comes and pulls you out. Those who didn't look where they last saw you, and find nobody. Lie in one through a whole
  breath and it is 10 Drift, and there is a blanket over you. A locker does as well, where there is one.
- **The grave with your name on it** ([Laws](Laws.md#4-there-is-always-a-place-kept)): the same, and nobody looks into
  it, lit or not. It is 12 to 60 tiles from where you were when the place was given you. Its earth is fresh.
- **The gap in a procession** ([People](People.md#the-procession)).
- **The One Room** ([Strange](Strange.md#the-one-room)), if you can find a door that opens.
- **The marsh.** Nobody belongs to it. The song doesn't carry there: no stroke, no echoes, no names called, and eyes
  that are shut see nothing. Pilgrims go round it. There are leeches.
- **The hand** ([Laws](Laws.md#the-hand)), which comes round to every road and is the only cover there is in the close.
- **Hedges and walls** hold still whatever the breath does.

### The marsh

A blot of black water and reeds that wouldn't agree with the rest. It is the one place on the world where the wind blows
any way it likes, where shadows are thrown by lamps, and where two people may see two different things: ordinary Drift
works as it does anywhere in the Coda. After an hour on the roads it is a relief, and it ought to feel wrong to be
relieved.

- **Leeches.** Wade there and you get one about every half a minute, never more than 3 at once. It drinks 12 units of
  blood in a minute and lets go. Click on it to pull it off, which takes 1.5 s. They don't get through a hard suit.
- **A hut on posts**, 7 by 7, with water all round it: a bed, a cold stove, two cups and one stool. Nobody is in it.
- **A radio** on its table that gets static. Stay there and somebody comes through, a line every 40 s, or 3 s after you
  have said something. They have a hut in the marsh too, and ask where you are sitting. After seven lines there is only
  static until the world has been under. Carried anywhere else it gets nothing.
- The torn chapel lies in the next field, and the marks lead from the one to the other.

## Laying it

`WGCathedralLandSystem`, the same shape as `WGTrenchWorldSystem`:

- `SubscribeLocalEvent<WGPlanetPreloadStartingEvent>(..., before: [WGCavernMouthSystem, WGPlanetPoiSystem])`. If the
  ground has `WGCathedralLand`: plan, keep the plan on the gate, start `LayAsync`, and add the task to both `args.Holds`
  and `args.Claims`.
- `LayAsync` sets tiles 768 at a time with `await _preload.Breathe()` between, skips `_biome.WgIsPinned`, and picks
  variants with `_tile.PickVariant(def, seed)`. Report progress as `WGWorldFormingStage.Sites`.
- The crypts are laid on `WGPlanetNetworkBuiltEvent`, on the first map in `Lower`, with the same batches.
- When the ground has preloaded and the tiles are down, place what a biome can't: the church and chapels
  ([Church](Church.md)), gates, wells, stairs, strange places. Then raise `WGCathedralBuiltEvent`.

Walls, graves and lamps come from the biome on marker tiles, so they stream in and out with the ground and cost nothing
where nobody is. **What must keep its state can't be grown.** A lamp that is lit or out, a bier, a bell are real
entities placed on the built event.

Lamps: 6 roads by 21, plus the ring's 38: about 165 real entities with a light each. Lights out of sight cost nothing on
the client. Keep them real.

## Look

[Look](Look.md) has how it is drawn, and out of what. Three things are the planner's:

- **A village** is one story: six or seven cottages made of ships round a well, no two alike, every door toward the
  well. One or two of them are shut for good. They are real rooms, and which three there are is under
  [Mapping](Mapping.md#villages-graveyards-vaults-crypt-rooms).
- **A graveyard** has a wall on three sides with a break or two in it, a railing toward the road, one path to one
  figure, and three open graves.
- **Headstones** carry real names (`WGHeadstoneSystem`): the Wall's latest 200, read once when the world is built, and
  made-up ones after those. Whose a stone is comes from where it stands, so a stone holds nothing. **The 8 by each
  chapel nearest its road are blank,** and wait for this round's dead. They go to the road that runs toward where they
  fell, 48 at most, and the weld is still warm. A name that has come home has been ground off.

## Numbers

| What | Value |
|---|---|
| Road width, lamp spacing | 5, 11 |
| Close | 70 tiles of open ground, 2,370 places to stand, then up to 9,000 |
| Chapels | 195 to 215 out, 25 by 25 |
| Wells | 6, in pairs 330 to 490 tiles apart |
| Open graves | 1 in 8 by the roads, 3 to a yard: about 140 |
| Edge to chapel, chapel to church | about 100 and 135 tiles; 40 s and 54 s at a walk |
| Real entities placed | under 1,500 |

## Edge cases

- **A road or the Round runs through `-p`:** move the village, not the well, and try again. After 200 tries the
  village's well is a dry one and so is its pair.
- **Things that lift:** the stones by the roads are the client's ([Laws](Laws.md#the-build)). The headstones with this
  round's names are entities and don't lift. People will stand and read them.
- **A village cottage or yard cuts the Round:** plan the Round first and keep sites off it by 3 tiles.
- **Ships land on a road.** They may. The road is bare tile under them. Pilgrims path round; see `Block` in
  [People](People.md).
- **Tiles destroyed by blasts** leave the ground's natural tile. The plan stays as it was; masons put tiles back only in
  chapels and the church.
- **Radius other than 320:** every distance above is a share of the radius in code (`0.64f * radius`), so the test world
  of 96 plans too. Under 200 it plans two roads and two chapels.

## Tests

`WGCathedralPlannerTest` (unit, 300 seeds):

- The same seed gives the same plan. Compare counts and look keys up; `Is.EquivalentTo` on this many cells takes
  minutes.
- A flood fill from any landing field over open cells reaches every road, every chapel door and the church's south door.
- The Round reaches all six chapels without touching a road for more than a crossing.
- No site overlaps another, a road or the close; every site is inside the radius.
- Every passage joins its chapel's stair to the round room, over crypt cells alone, and has 200 shelves or more.
- `Hand` over the plan's own bearings rests on each chapel's footprint.
- Every road and every chapel has its other at `-p`; the walk in by one road, round the ring, out by its other and over
  the edge is 725 to 740 tiles for every pair and seed.
- The Belfry and the Cells are always opposite; the torn chapel is never in a field beside the Cells.
- Every village's well has one at `-p`, and nothing else is there; villages are never in opposite fields.
- Every sung door has floor on both sides; the One Room touches no passage.
- The Long Road's thirds are the same, tile, stone and lamp, and its footpath joins the road at both ends.
- `WGStandingTest`: the order is the same every time and has no tile twice; none is on a road, the ring or before a
  door; the first is by the great door and the 2,370th by the ring; with up to 2,370 taken, a line of the timetable
  crosses the close without treading on one; with more, no line leaves the roads there.

`CathedralWorldTest.LandIsLaid` (integration): the tiles are down after preload, a stair at a chapel leads to the
crypts, a mob can path from a landing field to the south door.

Draw the plan as a picture for each change to the planner (a console dump to PNG in a test marked explicit), and look at
it.

## Open

- Should a fallen anchor's road look different, say with its lamps burning violet? It is cheap, and it shows how the
  Lattice stands. Proposed: yes.
