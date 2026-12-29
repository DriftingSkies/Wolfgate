# Strange places

Steps 14 and 16 of [Plan](Plan.md). Places, and a few things that aren't in any one place.

**Decided:** the Long Road, the Field of Candles and the Mirror Dock came first; the Wrong Station, the Convoy and the
Cartographer after them. All are built.

Each is one system and one idea, and each is one of [the laws](Laws.md) taken as far as it goes. None has a sign, and
none is explained by anyone.

| | Law | Where | When it is built |
|---|---|---|---|
| [The Long Road](#the-long-road) | Whoever runs begins again | One of the six roads | First |
| [The Field of Candles](#the-field-of-candles) | A place kept | A field | First |
| [The Mirror Dock](#the-mirror-dock) | A place kept, for ships | A field | First |
| [The wells](#the-wells) | Done again on the far side | Every field has one | With the land, step 4 |
| [The One Room](#the-one-room) | Whoever runs begins again | Behind the doors of the villages | With the first three |
| [One more than you came with](#one-more-than-you-came-with) | A place kept | Beside you | With the pilgrims, step 6 |
| [The exchange](#the-exchange) | A place kept | At your ship | With the dead who come back, step 8 |
| [The kept walk](#the-kept-walk) | Done again | The roads, from the second rising | With the first three |
| [The measured ship](#the-measured-ship) | Nothing by itself | The landing fields, the north wall | With the first three |
| [The Wrong Station](#the-wrong-station) | A place kept | One of the villages | Last |
| [The Convoy](#the-convoy) | Whoever runs begins again | Round the world, outside the chapels | Last |
| [The Cartographer](#the-cartographer) | Nothing by itself | Where a lane meets a road | Last |

The six from the wells down are proposed. [Plan](Plan.md#what-earns-its-place) has the order to cut them in. If there is
room for three, they are the wells, one more than you came with, and the exchange.

## The Long Road

A stretch that repeats for anyone who runs, whichever way they run. Walk, and it ends. The Cells keep it: with the
turnkey stopped it is a road ([Laws](Laws.md#8-nothing-happens-by-itself)).

- **You don't see it, you notice it.** A cart with a wheel off. A stone that says R. Tamm. A lamp, and a lamp on the
  other side. A cart with a wheel off. The part that comes again is 22 tiles long and a screen is 21 across, so no two
  carts are ever in sight together. Somebody who walks through goes past the cart three times and may think there were
  three. Somebody who runs goes past it every five seconds until they stop.
- **Run from someone here and you are running at them.** Beadles walk, and nothing puts them back. Each time round takes
  you five seconds, and in five seconds they come on by 12 tiles. So a runner who is 20 tiles clear of them is 8 clear
  after one turn, and after the next the staves are in front, in a pool of white light, walking the way you were going.
  Keep running and they turn round. Walk, and they stay as far behind as they were.
- **Then stop.** They are looking for you the way you went, and you are at their backs. Stand still and they walk on up
  the road after somebody who isn't there. It is the surest way on this world to lose a squad, and whoever finds it will
  tell people.
- **The pilgrims go round.** At the first lamp the files turn off through a gap in the hedge, follow a path their feet
  have worn across the field, and come back to the road at the last. It is seven tiles longer. Nobody says why. A crew
  that keeps behind them never finds out there was anything there.
- **The stroke counts as walking.** Whoever stands still on it in there is let through, whatever they did before.
- **With your eyes shut** there are people on it, running, in the clothes they landed in, and none of them gets any
  further. You walk past them. One looks across and smiles at you, out of breath.
- Prints, blood and dropped things don't repeat. Someone who drops a coin works it out.
- After 6 turns, one line in small text: "The same name on the same stone." After 20, "Walk."

**The build.**

- **Where:** 66 tiles of one of the six roads, radius 84 to 150, between the chapel and the church. The planner draws it
  straight, along a whole number of tiles each way: `V`, the pair of whole numbers nearest to 22 tiles on that road's
  bearing, (11, 19) for 60 degrees. The stretch is three times `V`. The first third is planned and the other two are
  copied from it, tiles, variants, kerbs, stones, names and all: `cell(p + V) = cell(p)`. Two lamps to a third, at the
  distance they stand everywhere.
- **How:** `WGLongRoadSystem`, on the site. A sweep of the visitors inside it every 0.1 s, not a `MoveEvent` for each
  step. One who is sprinting and goes over the far end of the middle third, by either end, is put back by exactly `V`:
  `_transform.SetLocalPosition(mob, pos - V)`. Everything within 12 tiles of them, which is the corner of a screen, is
  then the same as it was. That is why there are three thirds.
- **What a squad does about it** is what any squad does that has lost somebody ([News](News.md)): it goes on to where it
  saw them last, which is ahead of it, says "It went on. So do we," and walks for 60 s. Running is heard at 10 tiles,
  and walking at none.
- **Nobody is put down on top of anybody.** If someone is within 3 tiles of where they would come out, they run on and
  are put back as soon as there is room. There are 9 tiles to spare for that. After those it lets them go.
- **The third's two ends have to meet.** The blotches of ash and grass and the plates of the kerb all run over from the
  last tile into the first. A straight edge across the ground is seen at once.
- **It can't be seen:** the client smooths moves of under 2 tiles only (`MaxInterpolationDistance`), so this one takes
  the camera with it. What comes into view arrives in the same state as the move. Keep things that are entities few in
  there, since only so many can be new to a client in one tick; the stones are the client's own.
- **Whatever is drawn by its place in the world has to agree too.** The ash and the wind take their place less a whole
  number of `V` while you are in there. The stones go up by the clock of the middle third.
- **People in sight give it away,** which is the other reason why pilgrims go round. The way round lies 14 tiles out,
  past the corner of a screen, with a hedge between. No line of [the timetable](People.md#the-timetable) goes in, and
  the files take the three seconds off their time in the pews.
- Whoever they pull goes along. Another visitor beside them sees them go. That is fine.
- The world's people, the Choir and the returned never loop. Vehicles do. A player who runs after you begins again as
  well.

## The Field of Candles

One candle for each person who has set foot on the world. **Decided:** limited to them.

- **It is one round of light in a dark field,** 21 across: a bare tree, and rings of candles in the ash about it, the
  first to come nearest the tree. 15, 23, 31, 39 and 47 to a ring, 155 in all. When that is full, the oldest whose owner
  has left the round makes room.
- **Every flame leans toward its owner,** wherever they are. There is no wind in the field. Most lie over toward the
  church, a few the other way, and one straight down over the edge of its own wax, at somebody due south. When a crew is
  running, you can watch it from here.
- So it finds anyone, for either side. A crew that has lost somebody comes here first. So does whoever is hunting them.
- On the stroke they all stand up straight.
- **With your eyes shut** somebody stands by every candle with their eyes on the flame, minding it. Those by the unlit
  ones are waiting.
- Examine: the owner's character name.
- **Snuffing one** (1 s): 30 Drift to the owner wherever they are, as now. New limits: an owner can be hit once in 10
  minutes, a snuffer can snuff one in 2 minutes, and it is 40 suspicion with every pilgrim near.
- **Taking your own:** you can pick up your own candle and take it home. Then nobody can snuff it. In a holder it burns
  while you live, goes out when you die, and lights again if you're revived: worth having on a ship.
- Taking somebody else's: also possible. That is a hold over them, and a gift.
- A Choir member's candle is violet. Anybody can read who has joined.
- **Some were set out before you came.** One in ten is unlit, and has a name under it already: somebody alive in the
  sector this round who hasn't been here. Examine: "{ $name }. Not yet."
- They stay lit after you go home, and lean toward you from the far end of the sector.

**The build.** Grown from `WGCathedralLivingCandle` and `TendCandles`: the world's `SetFoot` set replaces "all living
players", and places come from a list the planner makes. A flame is a layer of its own, turned about the wick. The
server works the leanings out every 5 s, rounded to 16 ways, and sends one only if it has changed. For somebody off the
world that is the bearing from the world to them.

## The Mirror Dock

Your own ship, already landed here and long rotted.

- **You don't know her from outside.** From the field a ship is ten tiles of wall with rust on it. The path ends at an
  airlock, and the airlock is open. It is the third door along that you know, and the locker you always walk into, and
  the turn to the left. Then somebody reads the plate.
- **When:** a visiting crew's ship lands on the world for the first time. `VesselComponent.VesselId` on the grid gives
  the hull.
- **What:** in the Mirror Dock's field, a concrete apron 60 by 60 with one berth, the vessel's own base file
  (`ShuttlePath`) is loaded and wrecked by `WGPlanetPoiSystem.WreckAdrift(ship, theme, breach)`, then merged as a site.
  It is built out of sight: only while no visitor is within 40 tiles. The latest ship to land is the one that is there;
  it doesn't change while someone is looking.
- **She lies with the airlock to the path,** in whichever quarter turn brings the outer door nearest to it, and what
  wrecks her keeps off that door and the way from it to the bridge. A crew has to be able to walk their own way in.
- Not the crew's real ship: the shipyard's file, so no cargo, no copies of what they own. Strip as Ruining an existing
  map does: walls, glass, furniture, signs, wrecked machines, nothing that works.
- **Named after them.** The hull's name with "Lost" gone wrong on it. In the pilot's chair, a body in a suit with no
  face. Its log, one paper: the crew's real names (from the ship's log, [Rooms](Rooms.md)) and a date with no year. The
  last entry is chosen from 12 in `strange.ftl`, by how their visit is going: hunted, unhurt, someone dead.
- **With your eyes shut** she is new. The lamps are on and there are people aboard, going about: those who landed in
  her, in the clothes they have on now, four of them at most. Each goes on with what they are doing until the one they
  are comes in at the door.
- One thing in it works: the locker by the airlock holds something they will need, and it is always the same: a
  first-aid kit and one flare.
- Hulls over 60 by 60, or with no vessel ID: a dinghy with their ship's name painted on.
- **There is a cup of tea on the console, and it is hot.** It is hot whenever anyone looks.
- The shipwright keeps it. With the Slipway's keeper stopped, or the Slipway broken, the apron is bare.

## The wells

Six wells, one in each field, in three pairs straight across the world from each other. Three stand in the middle of the
villages, and each of those has a lone one at the opposite point (`-p`).

**On the stroke, whatever is down a well is down the other one instead.**

- Drop something down: it is in the well (`EntityStorage`, no lid). At the next bell it is in the far one, and anything
  that was there is in yours. Look in: "It's a long way down. There's a light at the bottom." While the world is shut
  there is no light.
- Climb in: 3 s, by the verb. You can climb out again until the bell. After the bell you climb out somewhere else. 20
  Drift.
- While you're in there you see it as it is sung whether you like it or not, at arm's length: a round of gold sky, and
  someone leaning over the edge with a hand out.
- **What it is for:** across the world in half a breath, past everything. A body or a relic sent on ahead. A way out of
  a chase, if you reach it just before the bell. The Choir know them all, and wait at the other end.
- What was dropped by somebody else long ago comes up now and then: one of twelve small things, once a rise.
- `WGWellSystem`: at 68 s swap the contents of each pair. Where the song doesn't carry at either end, nothing changes
  over. The lid shut (3 s, a verb, needs nothing): nothing goes in or out at that end, and whoever is inside knocks. At
  the next stroke it can be pushed open from the inside. Two people and 30 things fit in one.

## The One Room

Every village has some doors that won't open, and five that do. They all open into the same room. (Behind the others
are beds, for [those who fell asleep](People.md#whoever-falls-asleep-is-put-to-bed).)

You go in at a door in a village in the east. It is warm. There is a long table, laid, and doors all round the walls,
each with a coat on a hook beside it. You can go out by any of them.

- **Where:** a real place, 19 by 7 inside its walls ([Floors](Floors.md#the-torn-chapel-and-the-one-room)), on the
  crypts' map under nothing in particular, laid by the planner with rock round it. Fifteen doors in its walls, one to
  each of five cottages in each of three villages. Where one of those is missing because
  [the Wrong Station](#the-wrong-station) stands instead, its five doors lead out to that. None lead in from there: its
  doors are to its own rooms.
- **The doors are hatches like any other.** `WGOneRoomSystem` looks ten times a second who has gone through one and puts
  them down at its other side, with whatever they carry and pull. Both doors fall shut behind them after 3 s. Whoever
  runs **on the way out** is put at the door they came in by instead: run through this room and you are back where you
  started.
- **Which door is which:** the coat beside it is a coat somebody left in that village. The one you came in by is still
  swinging. As it is sung, the doors have lamps over them, and the lamps are in the colours of the three villages'
  ribbons.
- **The table** is laid for those in the room and one more: cups are counted as the breath turns and set while nobody is
  looking at the table. The extra one has the name on it of the place kept for whoever came in last. Bread, always warm.
  It is good for you: it feeds and it mends 5 a slice, and it is 3 Drift.
- **Nobody is hunted in here.** Beadles don't come in while the table is laid. Pilgrims do, and sit, and pass things.
  Draw a weapon and the table isn't laid: they all stand up and go, by all the doors, and the next through them are
  beadles.
- Every full breath in a seat is 10 Drift. The chair at the head is nobody's, and everyone looks at you if you take it.
- **With the turnkey stopped or the Cells broken** each door opens on the cottage it belongs to: a bed, a stove, a
  window. So the cottages are real rooms too. Whoever is in the One Room then comes out by the door they went in at.
- The Choir use it all the time. It is why one of them can always be in the next village before you.

## One more than you came with

Somebody walks with every visitor from the third breath until they leave: whoever's place it is that was kept for them
([Laws](Laws.md#4-there-is-always-a-place-kept)). They are never seen. They are company, and do no harm at all.

| Sign | When | How |
|---|---|---|
| **A second line of prints** beside yours, half a step behind, that stops when you stop | From the third breath. Always | Client only. The prints in ash are `WGSnowPrintsSystem`'s, given ground that takes them without snow; one more walker is laid 0.8 to the left. Bare feet |
| **One more voice** | Three of a crew have spoken on the crew channel in half a minute, and then a fourth does: "{ $name }: Here." Once in 10 minutes for a crew | `SendRadioMessage` with a nameless body of that name as the speaker, the last member to speak as the radio, on `WGCrew`. The channel asks only whether the radio is a member's |
| **One more on the crew monitor** | From the fifth breath, for a crew that has one | A reading for them by name: alive, unhurt, in the middle of you all. `WGSensorGhostSystem` sends one like it for the Remade |
| **A door held** a moment too long | By any pilgrim you go through a door behind | |
| **The prints stop** at your airlock, facing in | When you leave | |

- It is the same one for each visitor all through. Two visitors have two, and a crew of four leaves eight lines of
  prints.
- **If your own name is on the Wall,** the prints beside yours are your own: your shoes, your size.
- Somebody who has lost the crew can follow the wrong line of prints home, since it is only ever beside one of theirs.
- The Font stops it. So does taking the place.

## The exchange

When a visitor takes the place that was kept for them, by sitting in it or by answering the thirteenth call
([Voices](Voices.md#call-and-answer)), and says yes to the song, somebody else doesn't have to be there any more.

At the next bell a person gets up from the grave with that name on it. Their eyes are open. They are in the clothes they
came in, holding their shoes. They walk, slowly, by the shortest road, to the nearest ship of the crew who lost someone,
and they stand by its airlock. If that is on the far side of her they go round. With somebody to follow they go as fast
as anyone. Finding themselves aboard already, they ask from where they stand.

> I think somebody's taken my place. Is there room?

- They are an NPC with that name, and dissenters' rules hold for them ([People](People.md#dissenters)): they follow,
  they walk, they can be hidden. Every beadle who sees them wants them back.
- Taken home alive: 40,000 to the crew, and at the end of the round, by the count of the pews: "{ $name } came home."
  **The name is off the Wall for good.** Somebody lost that character, some other night.
- Left behind, or caught: they go back to the road. The Wall keeps them.
- They wait at the airlock however long nobody comes. 100 s after they got up they are put there, if they still aren't
  and nobody can see it done.
- If the place was your own, nobody gets up. There was nobody else it could be.
- It is what a crew has to bring back when they come back one short, and it isn't who they went for.
- They go by `WGLongWalkSystem`: a way over the plan, by the roads where there are any, 8 tiles at a time, because the
  pathfinder gives up after some 30. Whoever is taken back is sent home by it too.
- `WGExchangeSystem` on the join. The Wall's table (`WolfgateCathedralNames`) gets a `CameHome` date. It hasn't been
  merged yet, so the migration can be remade with it.

## The kept walk

From the second rising on, one procession doesn't go by the roads. It walks the way one of you walked last time.

They set out from an empty field and go straight across country to a wall, stand behind it for as long as you stood, and
go on. They wait outside a chapel. They all look left. If you died, they come to the place, and one of them lies down on
it while the rest stand round, and then they help each other up and go on to the church.

- **Whose:** of all who set foot there last time, the longest walk with an end worth keeping: a death first, then a
  chapel broken or turned, then a relic taken, then the longest.
- **How:** `WGKeptWalkSystem` notes each visitor's place every 3 s, and what they did there, 600 points at most. The
  walk is eight lines of [the timetable](People.md#the-timetable) with those points for their way, walked once. They
  were walked, so they can be. Where they stood for over 10 s, the procession kneels.
- Eight pilgrims. They set out on the third breath of the rising, once, and carry candles.
- **Words are kept too,** at the places they were said, by the rules of law 6.
- It gives away where a crew hid, where the loose panel is, and which door they used. The Choir know that. So do crews
  who follow the walk of the last ones who got out.
- At round end the longest kept walk is named in the summary.

## The measured ship

- **Marks.** A ship that stands on the world through three bells with nobody aboard gets a visit. Two masons walk round
  it, knocking on the plates, and chalk a number on each that would cut well (decals on the outer tiles; they wash off).
  Asked: "Only measuring." Somebody aboard, or in the airlock, and they nod and go past.
- **The stone.** In the church's north wall there is a course not finished. Each ship that lands gets a block in it with
  her name cut and no date.
- **A ship left behind** when the world sinks with nobody of hers alive aboard belongs to the Slipway like any other
  lost one ([Chapels](Chapels.md#slipway)). Next time her stone has its date, and the kerb by the nearest road has her
  name on it.
- Nothing is taken off a hull while the world is up. The threat is that they are so polite about it.

## The Wrong Station

A village built like Caelestinus Central by people who remember it badly.

- **It is one of the four village maps,** of which three stand in any one world. The hall lies across the way in: rows
  of cabin seats set out before a well, with the evacuation sign over it. Lines on the floor lead to the rooms round it:
  a bridge with dead consoles and candles set out in the dark for stars, a bar, a shop, a cargo office, quarters, and
  the shuttle on its pad, which is a cart with an engine bell. The signs are real ones.
- **Seven of them play the crew.** The captain turns to whoever comes within 5 tiles and salutes, once a minute to each,
  and never speaks. The cargo clerk sells nothing, hands over a receipt for it, and stamps any paper put before them.
  The barkeeper gives everybody one empty cup, whatever they asked for. Reception has you take a seat. Two are waiting
  to be called.
- **They say what was really said aboard a station this round,** the last 80 lines, one every 12 to 30 seconds from
  whichever of them is near. Nothing whispered and nothing on the radio. With nothing to go on they have eight lines of
  their own.
- **They are the same with your eyes shut.** They are the only ones on this world who are.
- The cryogenics sign hangs beside a cupboard with a pillow in it and a note: "Back in ten minutes."
- **The shop has one relic,** one that lies nowhere else that round, and it costs something with your name on it: your
  own ID card. The shopkeeper puts it on, and is called by your name from then on.
- **Whoever has sold their name** isn't known by it. Nothing they do is held against them for [the portraits](Faces.md),
  and a portrait of them is of nobody. It lasts until they have the card on them again. Taking the relic without paying
  is a theft like any other.
- `WGWrongStationSystem`. The marks they stand at are in the map (`Player`, by number, and `Goods`). Whoever has died is
  replaced when the world has gone under.

## The Convoy

Five dead hulls in a line that go on when nobody looks.

- **Their way is planned:** once round the world, outside the chapels, between seven and nine tenths of the way to the
  edge. It keeps clear of buildings, fields and the Long Road, and crosses the other roads in one go. Nothing grows on
  it, and there are two furrows in it all the way round. Whoever finds those can follow them either way.
- **Every 20 s they go one place on,** if nobody on the ground has any of them, or where it would come to, within 16
  tiles, and no other ship stands in the way. It takes them about 90 minutes to come round.
- They set out by the Slipway and pass it again each time round. They don't go in, and keep off the landing fields where
  there is any way round that does.
- **Somebody aboard is taken along,** and told so by a creak and one line: "The deck shifts a little, and is still
  again." There is a page at each helm.
- They are the shipyard's own files, wrecked like the ship at the Mirror Dock: separate grids, five and no more, since
  every grid is sent to every client. They have a static body and can't be flown off.
- `WGConvoySystem`, and `WGCathedralPlanner.Convoy.cs` for the way.

## The Cartographer

Kneels on the verge where a lane meets a road, eyes open, with a map in their lap, and sells the way to things. Priced
in Drift, taken at once.

| | Drift | On the paper |
|---|---|---|
| Somewhere calm | 40 | A Rest in the Coda that you haven't been told of, the nearest to the rift first |
| Where this comes up next | 60 | The place in the sector, which is then where it rises unless the Choir choose another |
| Something they keep | 30 | A relic that nobody has taken yet, and which chapel, or the church |
| Out of here | All you can hold | How far the torn chapel is from there, and which way |

- They ask "Where are you going?" of whoever comes within 5 tiles, once a minute, and say nothing else unasked.
- Whoever couldn't hold it is told to come back with less in them. The Choir pay nothing: there is nothing in their
  heads that isn't hers.
- Hurt them, and there is nothing on the map any more.
- They sit at another crossroads each time the world has been under. `WGCartographerSystem`, and a dialogue
  (`WGCartographerDialogue`).

## Tests

- `CathedralWellTest`: what is down each of a pair changes places on the bell, a person too; a shut lid stops it.
- `CathedralOneRoomTest`: in at one door and out at another; a runner comes out where they went in; the table has a cup
  more than the room has people; with the Cells broken each door opens on its own cottage, and nobody is left inside.
- `CathedralCompanyTest`: three on the crew channel are answered once, and not again for 10 minutes; the Font stops it.
- `CathedralExchangeTest`: a yes in the kept seat brings one person up; not when the name was their own; home alive
  marks the name on the Wall.
- `CathedralKeptWalkTest`: a recorded path with a stop and a death is walked, with the stop and the fall.
- `WGLongRoadTest` (unit for the rule, integration for one mob): a runner makes no way in 60 s, inward or out; a walker
  passes in 27 s and whatever strokes fall in it; somebody 8 tiles behind a runner who doesn't run is 14 in front after;
  a squad left in front walks on if the runner stands still, and turns round if they don't. On 300 plans, everything
  within 13 tiles of the middle third is the same at `p` and `p + V`, and no line of the timetable comes within 13 of
  the road there.
- `CathedralCandleTest`: one for each first arrival, none for anyone else; a flame points at its owner within 12
  degrees, on the world and off it; the owner's cooldown; a candle taken home follows its owner's life;
  `CathedralSystemsTest`'s candle case moves here.
- `CathedralWrongStationTest`: all seven at their marks, a relic for one's own name and nobody else's, one cup, a stamp,
  a salute, and what was said aboard a station comes back.
- `CathedralConvoyTest`: they go on unseen, stand while somebody is near, and take along whoever is aboard. The
  planner's tests hold their way clear on 40 seeds.
- `CathedralCartographerTest`: each paper for its price, nothing for somebody who is full, and nothing once hurt.
- The Mirror Dock is in `CathedralStrangeTest`: three hulls in the normal suite, who is aboard to shut eyes, and
  `EveryHullLies`, which lays down each ship the yards sell (explicit, slow).

On a real client, run the Long Road and look for the seam.
