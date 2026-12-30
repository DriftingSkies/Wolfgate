# Cathedral: how it is built

The frame every other document here hangs on: names, folders, who owns what, the order of work and the shared tests.
[DESIGN.md](DESIGN.md) says what the world is for. **Decided** marks what the project lead has settled; all else is a
proposal. **Check first** marks a hook nobody has tried yet.

## Names

| Thing | Name in code |
|---|---|
| The world as a whole | `WGCathedralWorldComponent`, on the gate |
| The gate | An invisible entity on the sector map where the rift stands. It holds the world's state for the round |
| The pocket | The map behind the rift, a `WGPocketComponent` map of kind `WGPocketCathedral` |
| The pocket body | The planet in the pocket. Always there |
| The sector body | The planet on the sector map. There only while the world is up |
| The ground | The world's ground map, which is also a grid. Holds `WGCathedralGridComponent` |
| The crypts | The one lower layer, a cavern level |
| The church | The building at the centre, a set of rooms by name |
| Under, Tolling, Up, Sinking | The four phases (`WGCathedralPhase`) |

"The world" always means the ground, the air layers, the orbit layer and the crypts together.

## Folders

All in the `Cathedral` module, one sub-folder and namespace to a document:

| Folder under `Content.Server/_WG/Cathedral` | Document |
|---|---|
| `World` | [World](World.md), [Orbit](Orbit.md), [Rift](Rift.md), [Rising](Rising.md) |
| `Laws` | [Laws](Laws.md), [Sound](Sound.md), [What you bring](Brought.md) |
| `Sight` | [Sight](Sight.md), [Look](Look.md) |
| `Land` | [Land](Land.md), [Church](Church.md), [Crypts](Crypts.md) |
| `Steeple` | [Steeple](Steeple.md). All plans: [Floors](Floors.md) |
| `Rooms` | [Rooms](Rooms.md) |
| `People` | [People](People.md), [News](News.md), [Faces](Faces.md) |
| `Chapels` | [Chapels](Chapels.md) |
| `Pews` | [Pews](Pews.md) |
| `Feasts` | [Feasts](Feasts.md) |
| `Choir` | [Choir](Choir.md) |
| `Returned` | [Returned](Returned.md) |
| `Procession` | [Procession](Procession.md) |
| `Strange` | [Strange places](Strange.md) |
| `Relics` | [Relics](Relics.md) |
| `Memory` | [Memory](Memory.md) |

[Voices](Voices.md) holds the words for all of them, and [Visit](Visit.md) is what the whole should feel like: read it
again after every step, and walk it.

Contracts for the world live in the Contracts module ([Contracts](Contracts.md)). `WGCathedralSystem` and its partials
stay where they are and keep the rites that already work.

## What already carries over

`WGCathedralSystem` finds its fittings by `Transform.GridUid`. A planet's ground map is a grid, so with
`WGCathedralGrid` in the surface's `groundComponents` the Toll, the doors, the hymn, the bell, the watchers, the Wall,
the ossuary, the lectern and the confessional work on the ground as written. What has to change:

| Code | Why | Change |
|---|---|---|
| `UpdateKeystone`, `onCathedral` | A Keystone carried down to the crypts is on another map and would count as taken | Ask `OnWorld(stone)` instead of comparing grids |
| `UpdateKeystone`, `Unstrung` | Looks for the Lattice field on the altar's own map | Look on `SectorOf(altar)` |
| `UpdateVigil`, `MournAnchor` | Same | Same |
| `CathedralOn(map)` | Looks for a cathedral on a sector map | Return the world whose gate is on that map |
| `PlayersInBand(4)` in the bell | The world isn't in a band | Everyone on the world, plus the Coda as now |
| `TendCandles` | Gives candles to all living players | Only to those who have set foot ([Strange places](Strange.md)) |
| `Silence` | Raises every congregant at once | Goes through the garrison's budget ([People](People.md)) |
| `WGLatticeHaven` | Spared the station from the dark after Tacet | Not put on the world. The church is no refuge |
| `UpdateBerths` | Drags dead ships to the station's docks | Removed. The Slipway replaces it ([Chapels](Chapels.md)) |

## The shared API

`WGCathedralWorldSystem` is the only place that knows how the pieces fit. Everything else asks it.

```csharp
/// The round's cathedral world, or null in a round with no Lattice.
public Entity<WGCathedralWorldComponent>? World { get; }

/// Whether something is anywhere on the world: ground, air, orbit or crypts, or aboard a grid there.
public bool OnWorld(EntityUid uid);

/// The sector map a map belongs to: itself, or the gate's for the pocket and every layer of the world.
public EntityUid? SectorOf(EntityUid map);

/// Where on the sector map someone counts as being: on the world while up, at its body; while under, at the gate.
public Vector2? SectorPosition(EntityUid uid);

/// Players on the world, refreshed once a second. Read this; never query actors yourself.
public IReadOnlyList<(ICommonSession Session, EntityUid Mob)> Visitors { get; }
```

Whether the laws hold somewhere is `WGCathedralQuietSystem.IsQuiet`: they don't in the marsh, by a lit icon, by a
working relay anchor or aboard a steadied hull.

Five more that everything leans on, each in one place:

| | What it answers | Document |
|---|---|---|
| `WGCathedralBreath` (shared, static) | Where in the breath the world is, whether it is the stroke, and where the hand lies | [Laws](Laws.md#the-build) |
| `WGCathedralTimetable.Where(line, now)` (shared, static) | Where anyone who walks the roads is, now or at any time | [People](People.md#the-timetable) |
| `WGStanding` (shared, static) | Which tiles of the close are taken, and by which name | [Land](Land.md#the-close) |
| `WGCathedralSight.Of(mob)` (shared) | Whether somebody sees it as it is or as it is sung, 0 to 1 | [Sight](Sight.md#the-build) |
| `WGCathedralChapelSystem.Kept(kind)` | Whether a law is being kept, as of the last stroke | [Chapels](Chapels.md#the-state) |

`Visitors` leaves out ghosts, Choir members and returned pilgrims; each has its own list (`ChoirHere`, `ReturnedHere`).

**State**, on the gate:

```csharp
Phase, NextChange (TimeSpan), Rises (int)
Pocket, PocketBody, SectorBody?, Network?, Ground?, Crypts?
Plan (WGCathedralPlan, see Land), Feast?, Announced
SetFoot: HashSet<NetUserId>        // everyone who has stood on the ground this round
```

Every system raises and listens to these broadcast events rather than reading each other's state:

| Event | When |
|---|---|
| `WGCathedralBuiltEvent(World)` | The ground has formed and the plan's tiles are laid. People and fittings are placed here |
| `WGCathedralPhaseEvent(World, Old, New)` | Each change of phase |
| `WGCathedralArrivedEvent(World, Session, Mob, FirstTime)` | A player sets foot on the ground |
| `WGCathedralChapelEvent(World, Chapel, State)` | A chapel is broken, turned or mended, or has lost a part |
| `WGCathedralPewsEvent(World, Filled, Total)` | The count of filled pews changes |

## What a player can see

**21 tiles across and 15 down,** so ten to either side of them and seven up and down (`CCVars.ViewportWidth`,
`ViewportUIController.ViewportHeight`; some have set it to 15 across). The server sends 12 and a half each way. On the
ground nobody ever sees further, and nothing in these documents may ask them to. Every distance here is to be held
against it.

- **What is further off is heard, or it is light.** A lantern's light comes onto a screen before whoever carries it.
  Whatever is heard [shakes the ash](Sound.md#the-ash-jumps) at that edge of the screen, so it is seen as well.
- **What has to be taken in at one look** lies within seven tiles of where you stand, so that it holds whichever way a
  map has been turned.
- **What everyone has to know is told by something that stands near everyone:** the wedge in each lamp's light for [the
  hand](Laws.md#the-hand), the clocks for the time left, the bell for the breath.
- **Nothing with eyes looks further than a player does.** Beadles and statues 10 tiles, pilgrims 7.
- **What is long is long in time.** The nave is seven tiles of nave, for half a minute.
- One place is let off, the end of the church's roof ([Steeple](Steeple.md#the-decks)), and one night, [Lamps
  Out](Feasts.md).

## Where it stands

| Step | State |
|---|---|
| 1 to 7 | Built: the world, its rift, rising and sinking, the land, the church and steeple, the people, the news |
| 8 | Built: the dead who come back, falling in, taking a post, the exchange |
| 9 | Built: the six chapels with their powers and keepers, breaking and turning, the Kennel's hounds, prisoners in the Cells, raiders from the Slipway, the Chandler |
| 10 | Built: the pews, the kept seats, the Precentor and the close |
| 11 | Built: leading beadles, the pulpit with "Call In" and "Search", the prayer, the Vestry, the Chapter House |
| 12 | Built: seven feasts and how each looks as it is sung, music |
| 13 | Built: the icon, the hymn, followers, bringing them home |
| 14 | Built: the Long Road, the Field of Candles, the Mirror Dock, the wells, the One Room, the kept walk, the measured ship, the torn chapel, the Chapel of Ships, the shelves that talk and the boxes that can be taken, ten scenes by the roads |
| 15 | Built: relics, faces, memory between rounds, the work that is posted, the letter that follows somebody home |
| 16 | Built: the Wrong Station, the Convoy, the Cartographer |

**The laws.** All eight are built, with the hand, the clocks, white light, one pulse, one line at a time, the word, dice
that count, one thing a breath for each visitor, being put to bed, the dream, your own music, the open book, and "You
had stopped walking" afterwards.

What differs from the documents:

- **[Laws](Laws.md):** a watcher is one of the knights and gargoyles that stand about anyway, not a new statue. A blast
  is noise again at each of the next bells, not once.
- **[Chapels](Chapels.md):** one beadle carries somebody to a cell, not two. Sitting the turnkey down is the quiet way
  to get people out, since nobody tries the doors then. The turnkey locks in whoever hides in a cell without shooting
  the bolt. The Slipway starts with two lengths up, and its raiders take the living only. What keeps the ship that
  visitors are given from being sold is a candle stand aboard her. The Kennel has 18 beds and 16 names. Hounds that have
  been fed open doors, and lead to prisoners before anybody else. A lost animal's collar is in the basket on the table
  there, and its name is over one of the beds. One of the spare beds is made up for an animal that a visitor brings,
  with that animal's name.
- **[Relics](Relics.md):** the Hand works by pointing with it held. The Page isn't in the Scriptorium but among those
  the Reliquary draws from.
- **[Faces](Faces.md):** the portrait in the frame is the same for everyone, and the face is in the window that opens. A
  portrait hangs by the door of each chapel and one in the porch of the Toll.
- **[Memory](Memory.md):** a turned chapel begins with its gold candle, and with nobody who hums. Ships are kept by
  name, for their stones. `memory clear` forgets everything, and `box clear <name>` takes out a line that was kept.
- **[Crypts](Crypts.md):** a box is taken at once, without the 2 s. There is one for every player who joined the Choir
  this round, wherever that was, laid within a second. Nobody is down there yet to hear a visitor, so the quarter as far
  has nothing to count for. A shut eye doesn't see a box, but hears one that is played. Two of the dissenters don't know
  yet where a pilgrim's box stands.
- **[Contracts](Contracts.md):** dissenters all hide in the crypts. Somebody is sent for the body of a visitor who died
  there, and not for one from a pew.
- **[World](World.md):** `wgcathedral goto` takes a place's name, or two numbers from the middle of the church. A number
  after the name is which one: `goto Village 2`, or `goto Convoy 3` for the ground beside the third hull. `feast` sets a
  feast at once.
- **[People](People.md):** the Precentor runs on a clock of its own, not on a Numob pattern, and leaves only a robe and
  a baton.
- **[Pews](Pews.md):** those the Sultan's hymn wakes get up one by one, over 24 seconds. Whoever sits there, walks the
  roads, stands in the close or minds a candle is one of the same 48 people ([Who they are](Pews.md#who-they-are)). On
  the road only their looks are their species': the body under the robe is a human one, without accents or abilities.
- **[Returned](Returned.md):** a returned player has no mark over them that others can see, whatever their account has.
  They lead a file by verb, as the Choir does, and not by two minutes at its head.
- **[Sight](Sight.md#marks):** the eight signs a visitor can scratch are an arrow, a hand, a barred way, danger, a
  skull, a question, a paw and a box. Each visitor has 16 at most, and anybody can scrape one off. Nobody is thanked for
  that.
- **[Choir](Choir.md):** beadles are led by their own verbs: "Come with me", "All of you", "Wait here", "Go back". One
  member leads 6, or 12 while nobody else of the Choir is on the world. The sermon goes out as announcements.
- **[Rooms](Rooms.md):** the chart in the Chapter House has a window of its own. Two members have to agree on a plan
  within a minute, or one if they are alone. A visitor can tear the chart up in 4 seconds. The pigeonholes give you what
  is yours by hand and what is others' by verb.
- **[Feasts](Feasts.md):** on Open Graves the stones along the roads are gone. Those in a yard stand, since people hide
  behind them, and the grave lies open and lit at the foot of each.
- **[Procession](Procession.md):** pilgrims who hear the hymn stop and listen before they decide. It keeps a dead member
  of the Choir down anywhere, for as long as it is played near them.
- **[Strange](Strange.md):** a candle is snuffed by hand and taken by verb. One that was taken and lost stands in its
  place again. The Mirror Dock's walls and deck don't turn as it is sung, only her lamps and who is aboard, and a hull
  with no file of its own is a Bucket. A lid on a well with somebody under it comes off at the next bell. The kept walk
  follows the very way that somebody went, less any round they made while they waited, goes round whatever stands in it
  that wasn't there, and ends where the visitor flew or fell instead of walking. A member's own walk isn't kept.
- **[Brought](Brought.md):** two players of music near each other are each heard by listeners of their own, not as one.

## Order of work

Each step leaves something to play and is one pull request at most. A step's document lists its own tests.

| Step | Build | Documents | Done when |
|---|---|---|---|
| 1 | The bare world and an admin command to build it. The breath's clock, the wind and the ash, no edge | World, Laws (1), Sound (wind) | You can land on it, walk it and go down. The ash goes out and comes home. Walk out and you walk in |
| 2 | The rift, and the quiet round it | Rift, Choir (home) | A Choir pilot gets in, nobody else does, anyone gets out |
| 3 | Rising and sinking, and the look from orbit. Clocks | Rising, Orbit, Laws (the clocks) | It rises by itself, everyone sees it, it sinks with people on it |
| 4 | Roads, lanes, chapels and yards, empty. The crypts and their shelves. Stones, shadows, the hand, wells, the stroke's bell and light | Land, Crypts, Look, Laws (1, 2), Sound (the song) | Every chapel and the church can be reached on foot. **Stand on a road for three breaths and it is already strange** |
| 5 | The church and the old rites in it, and the steeple's decks | Church, Steeple, Rooms (Toll, pigeonholes, cloister, Font, Penitent's Way) | The old Cathedral tests pass on the ground |
| 6 | Pilgrims, the timetable and the processions. They stop on the stroke. Shut eyes, and those who stand in the close | People, Sight, Land (the close), Voices, Laws (2 to 5) | The roads are walked, and it costs under 2 ms a tick. Stand by a lamp for two turns and the same people pass. You shut your eyes and it is there |
| 7 | News: ears and eyes, the challenge, beadles, haste and violence. The light you brought. What is done again. Watchers | News, Brought (light, voice), People, Laws (6) | Running opens eyes and turns your torch white; walking doesn't. Shooting brings them, twice |
| 8 | The dead who come back, and the exchange | Returned, Strange | A ghost can return as either, and nobody can tell which pilgrim it is |
| 9 | Chapels and their keepers, and the Chandler | Chapels, People, Steeple, Laws (8) | All six break one part to a stroke, turn and are mended. Crews of five, one and then six of them, come out as [the table](People.md#what-a-fight-should-come-to) says. Sit a blower down and the wind stops. Sit the Chandler down and the clocks go forward |
| 10 | Pews, the seats that are kept, the heads that turn, and the Precentor | Pews, Sound (the nave), People | A prisoner brought in fills one; a rescue empties it. Stand in the nave for a breath and it turns to look at you. The Precentor's fight comes out as [its table](People.md#what-it-should-come-to) says, and can be ended by a hum |
| 11 | The Choir's tools | Choir, Rooms (Vestry, Chapter House) | Players lead the garrison and plan a rise |
| 12 | Feasts. Music | Feasts, Brought (music) | Each rise keeps one. A tune that ends on the bell lets you go |
| 13 | The Sultan's procession | Procession | One crew empties pews without a shot |
| 14 | The first three strange places, the One Room, the kept walk, the measured ship, the torn chapel, the Chapel of Ships, the boxes from the crypts | Strange, Rooms, Crypts, Laws (7) | |
| 15 | Faces, relics, contracts, memory between rounds, what follows people home | Faces, Relics, Contracts, Memory, Laws (afterwards) | |
| 16 | The last three strange places | Strange | |

**If time runs short,** steps 1 to 7 are a whole world by themselves: it rises, it breathes, people walk it with their
eyes shut, and it can be fought.

Steps 1 to 3 are the hard ones and carry the risk. Steps 9 to 16 can go in any order.

### What has to be made by hand

Everything that isn't code, in one place, by the step that needs it. Anything here can be started before its step, by
somebody else.

| Step | Maps | Drawn | Sounds | Written |
|---|---|---|---|---|
| 1 | None. The test ground is planned | 9 tiles ([World](World.md#ground)). Dead trees, dark as they are | Wind out and wind in, the hull's creak | The warning before landing |
| 3 | | | The bells on stations: the stroke, heard far off | [Notices](Voices.md#notices) |
| 4 | The hut in the marsh, 7 by 7 | Headstones, holes, kerbs, lamps and the mask for their light, wells, walls and doors of cottages, shelves of recorders, 12 set pieces | The stroke, stones, the shelves' murmur, the first setting of the office | [The forty on the shelves](Voices.md#on-the-shelves) |
| 5 | The church, 61 by 97. The steeple's four decks, 15, 15, 15 and 13 across | Fittings on their side, pews with their belts cut off, the altar, windows | | Plates, notices, one harbour |
| 6 | | Pilgrims. The second look of all that has one, about 40. The hollows. 24 people for the close | Bare feet in file, skylarks | [Calls and answers, the road, by name](Voices.md#call-and-answer) |
| 7 | | Beadles, hounds. Watchers walking | Stone walking, the alarm, a stave, a lantern set down | [Beadles, the runner](Voices.md#beadles) |
| 9 | Six chapels, 25 by 25. Two floors for the Belfry, 9 by 9 | Each keeper's work: bellows, rope, basins, pens, cells, cradle. The Chandler | The bell falling | [The keepers, the Chandler](Voices.md#the-keepers) |
| 10 | | Those in the pews: six poses, a head three ways. The Precentor, with its sleeves. Those who stand up | The other two settings. The close | |
| 14 to 16 | The torn chapel, 17 by 17. The apron of the Mirror Dock | Marks, coats and doors of the One Room | The well | [Papers](Voices.md#papers), last entries of a log |

- **The church is the dear one,** and the only map here that takes days. Draw it first in one plain wall and one plain
  floor, play step 5 on that, and dress it after. **Every map in the table is laid out already,** tile by tile, in
  [Floors](Floors.md).
- The villages, graveyards, vaults and crypt rooms are maps as well, three of each, and turn to face their road. How
  they are all drawn is in [Mapping](Mapping.md).
- The planner makes everything else on the ground: roads, passages, the One Room.
- Sounds are listed with lengths in [Sound](Sound.md#what-has-to-be-made), sprites with what to start from in
  [Look](Look.md#what-has-to-be-drawn).

### What earns its place

Everything proposed and not yet ruled on, by what it gives for what it costs. **Core** is what the rest leans on. The
others stand by themselves, and can be left out without touching anything else. If something has to go, go from the
bottom.

| | Proposal | Costs | Gives |
|---|---|---|---|
| Core | [The breath on the ground](Laws.md#1-it-breathes), stones and wind | Client only, no network. One prototype for the stones | The first minute on the world. Nothing else here works without a clock |
| Core | [The stroke](Laws.md#2-on-the-stroke-everyone-stands-still) | One system, one line in the steering | The one image people will describe to each other |
| Core | [The hand](Laws.md#the-hand) | One function, one overlay, and a mask on the lamps' lights | A visible clock in place of six hidden timers, cover in the close, the processions' timetable |
| Core | [Shut eyes](Sight.md) | The dearest: about 40 second sprites and an overlay for the ground | A second world in the same place. The crew has to split in two to see all of it |
| Core | [A place kept](Laws.md#4-there-is-always-a-place-kept), with the [challenge](News.md#the-challenge) | Text and a table of names | A way past a patrol that isn't a gun or a disguise |
| Core | [The ash jumps](Sound.md#the-ash-jumps) | One small overlay, one network event | Everything this world tells by sound can be played with the sound off. It also gives a direction in the noise of a fight |
| Core | [Keepers](People.md#the-keepers) | Seven people and one job | The quiet way to do anything about a chapel |
| Core | [Parts that give on the stroke](Chapels.md#breaking), and [squads that come in on the bell](People.md#the-garrison) | One state on each part, one wait in the sharing out | The fight. Without the first a chapel is gone in forty seconds and the whole world in ninety. Without the second, squads arrive one by one and are killed one by one |
| Core | [The Precentor's two hands](People.md#the-precentor) | The chapels' rule again, on a person | A fight of two minutes for any crew, and one that is decided by how many are in the pews. With damage alone it was 26 seconds |
| Core | [The timetable](People.md#the-timetable) | One pure function, one light mover | Roads with people on them at almost no cost. Without it a road is empty five sixths of the time, or the server walks 90 more brains. With it, the same faces at the same lamp every seven minutes |
| 1 | [Those who stand in the close](Land.md#the-close) | One count sent. A list of tiles, and figures drawn by the client | Every death on the server is a person standing there. The best use of shut eyes there is, and it fills up as the weeks go by |
| 2 | [The steeple, and the Chandler](Steeple.md) | Four small maps, stamped as Crocus's upper floors are. One walker | What everyone saw from space can be climbed. The time left is a person, and can be argued with |
| 3 | [The light you brought](Brought.md#your-light) | A colour set on each visitor's lamps, twice a second. No art | The one thing a crew needs to know, with no bar and no icon: amber, nobody minds you; white, somebody does. It shows the others which of them it was, and where the song doesn't reach |
| 4 | [A line of your own in the timetable](People.md#the-timetable), which nobody walks | Follows from the timetable. One figure drawn by the client | Built. The best way past everyone, and you have to find it. Shut your eyes and see who is walking it |
| 5 | [The shelves in the crypts, and the boxes](Crypts.md) | One wall, 40 lines of text drawn by the client, one item | Somewhere that is the opposite of everything above it. A crew can talk there. The only way to wake one of them by hand |
| 6 | [Calls and answers](Laws.md#5-there-is-a-part-where-you-join-in), [the heads in the nave](Sound.md#in-the-nave-they-look-at-you), and [the hum that ends the last verse](People.md#the-precentor) | Text. A head with three pictures, worked out by each client. Twelve seconds of music | The disguise that costs you something. The one moment in the church nobody will expect, and later the one thing that finishes it |
| 7 | [No edge, and processions that never turn](World.md#no-edge) | One sweep. Roads planned in pairs | The world stops being a disc. Nobody is stranded |
| 8 | [What is done here is done again](Laws.md#6-what-is-done-here-is-done-again) | A list with a clock | Decoys. Your own words from a stranger |
| 9 | [Your music](Brought.md#your-music) | One job, one marked line in the instruments' relay, a list with a clock | A way past a road that somebody has to be good at. It has to end on the bell |
| 10 | [Watchers on the stroke](People.md#the-watchers) | A small walker of its own | Danger in the only safe four seconds |
| 11 | [Wells](Strange.md#the-wells) | Two containers that swap | Six fast ways across, for both sides |
| 12 | [Pigeonholes](Rooms.md#what-you-dropped) | A list from the drop event | Lost gear comes back, and the roads stay clear |
| 13 | [One more than you came with](Strange.md#one-more-than-you-came-with) | Client prints, one radio line | The fright of the evening, for nearly nothing |
| 14 | [The exchange](Strange.md#the-exchange) | A dissenter with a name, a date in a table | A crew brings home the wrong person |
| 15 | [White light, one line at a time, one pulse, the word, dice that count, words said with you](Laws.md#what-follows-from-them), [the GPS with no minus sign, laughing, your dog's bed](Brought.md#everything-else), [the open book](Rooms.md#the-open-book), [one thing in each chapel](Chapels.md#one-thing-in-each), and [being put to bed](People.md#whoever-falls-asleep-is-put-to-bed) | A few lines of code each. The word is one condition in a system that is there | Small, and each can be the thing a player tells people about |
| 16 | [The One Room](Strange.md#the-one-room) | 15 linked doors, a room | Somewhere to sit down, and the Choir's way round |
| 17 | [The kept walk](Strange.md#the-kept-walk) | A list of places and a route | Only pays from the second rising on |
| 18 | [One dream](Laws.md#one-dream), [Afterwards](Laws.md#afterwards) | Text | It follows people home |
| 19 | [The measured ship](Strange.md#the-measured-ship) | Decals, two masons, a course of stone | Flavour for those who look |

## Performance budget

The live server often sits at 175 players, so the world gets a fixed allowance and tunes itself to it.

- Numob's own measure: 100 awake idle mobs cost 2.6 to 3.7 ms a tick, 100 in combat 4.7 to 7.0
  (`Docs/_WG/Numob/README.md`, Cost). The world may spend **2 ms**, so about **60 awake at once**, however many exist.
- Numob mobs far from every player sleep (`NumobSystem.IsFarFromPlayers`). The dormancy range on planets is 48 m. A
  sleeping one costs next to nothing, so the total can be higher than the awake figure: 150 with brains at most.
- **Those who walk the roads have no brain running and no path to find.** Where each of the 148 is follows from the
  clock ([The timetable](People.md#the-timetable)), and only those near somebody have a body: about 6 to a place, 21
  when a file goes by, so 100 with a dozen visitors spread over the world. What they cost is the mover's work for a
  walking mob. Measure it at step 6 before anything is built on it. If it is dear, draw the bodies in to 18 tiles.
- Their body is light: `WGPilgrim` has a human's limbs and only a brain and a heart, and nobody on the roads eats,
  drinks or breathes. That is about 18 entities instead of 25. Whoever might leave with somebody, a dissenter or a freed
  prisoner, has a whole one. A body that was put away and hasn't been wanted for 3 minutes is deleted.
- Nothing here runs every tick. Sweeps are on their own clocks of half a second or more, and each walks `Visitors` or a
  kept list, never every entity. `WGCathedralTurns.Next` gives each its own place in the second, so that they don't all
  fall on one tick.
- **What nobody is near is not there.** Rock with rock on every side is no entity until something opens it (`Caverns`).
  Walls, rails and furniture are put away when neither a player nor a hull is near, and laid again before anybody could
  see them (`Folding`). Weeds, thorns and reeds are drawn by each client, and the server has none (`Undergrowth`).
  `wgcathedral fold` shows how much is put away, and turns that off for the round.
- **On clients,** the breath's work is only for what is in view: about 40 stones, 20 shadows and 250 flakes. The two
  sights cost one overlay for the ground and a second layer on each thing that has one. Together 1 ms a frame at most.
  Measure it at step 4 and again at 6, on a road by a village.
- **The stroke** touches those who are awake, 60 at most, twice in a breath, and nobody else.
- The ground forms at most once a round, spread over ticks by `WGPlanetPreloadSystem`'s budget.

`CathedralLoadTest` (explicit, not in CI) builds the whole world and prints what a tick costs with nobody on it, with 12
visitors spread over it, with 60, and with 60 while the alarm rings, and the sixteen systems that cost most. On a
desktop machine in a Debug build, 2026-12-27: the Shard's own systems take 0.14, 0.4, 1.6 and 0.9 ms of a tick, and all
systems together 1.4, 3.4, 10.5 and 12 ms; the most of it is `PhysicsSystem`. With the alarm ringing 45 of its people
are awake. Run it again after any change to who is brought onto the ground.

## Tests

Folder `Content.IntegrationTests/Tests/_WG/Cathedral`; pure planning and rules in `Content.Tests/_WG/Cathedral`.

- `CathedralTestGround` lays a strip of floor that counts as the Shard's ground, for the rites. Its `NewRound` and
  `NewTurn` put a pair's clock and the systems' memory back, so a test doesn't start in the middle of somebody's breath.
- `CathedralWorldTest.Build` builds the small world most tests use: a fixed seed, a radius of 128, the whole church, two
  roads and a chapel on each. `CathedralFullWorldTest` holds what needs all six chapels.
- Anything that can be a pure function of a seed is one: the plan, the timetable, the placement of a rise, the breath,
  the song's levels, what somebody sees. Those are unit tests over many seeds.
- A world is thousands of entities. Its tests use `Dirty` pairs, never `Destructive`, and give them back with
  `CleanReturnAsync`.

## Text

One Fluent file per document under `Resources/Locale/en-US/_WG/Cathedral/` (`rising.ftl`, `people.ftl`, ...). Keys start
`wg-cathedral-<document>-`. Announcements, orders and dialogs are plain; pilgrims' lines carry the voice. The words are
in [Voices](Voices.md): copy them from there, and change them there first.

**Players are never told a law.** No tooltip, tip or loading line gives one away. The guidebook page says what the
notices say: that it rises, how long it stays, that it keeps whoever is on it, that it hears you before it sees you, and
where the way back is. The rest is for people to tell each other.

## Admin command

`wgcathedral` takes `status`, `gate`, `build`, `goto [place [number] | x y]`, `rise [x y]`, `sink [minutes]`, `feast [id
| none]`, `alarm [off]`, `memory [clear]`, `box clear <name>`, `book [clear]`, `wall remove <name>`, `walk` and `fold
[on | off]`. `status` prints the phase and its clock, the gate, the ground, the second of the breath, who is there, the
feast and the pews, and is the first thing to read when something looks wrong.
