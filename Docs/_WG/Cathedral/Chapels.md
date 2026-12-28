# The six chapels

Step 9 of [Plan](Plan.md). Where they stand is in [Land](Land.md), what stands where in them in
[Floors](Floors.md#the-chapels), who mends them in [People](People.md).

**Decided:** six chapels, six powers. A chapel can be broken, or turned.

## What players meet

You have been on the world for a while, and the wind has been going out and coming in. There is a chapel beside the road
with its door open. Inside, two people stand at either end of a bellows as long as a dinghy, with their eyes shut, and
push it down, and let it up.

You take one of them by the arm. The next time the wind drops, all over the world, it doesn't get up again.

## Three ways about it

Each chapel gives the Choir a power, and keeps one of [the laws](Laws.md#8-nothing-happens-by-itself). There are three
things to be done about that, for three kinds of crew:

| | How | How loud | How long |
|---|---|---|---|
| **Stop its keeper** | Take hold of them for 5 s, or worse ([People](People.md#the-keepers)) | Silent | Until [the hand](Laws.md#the-hand) next lies over it and another comes: one breath to six. The law and the power both stop |
| **Break it** | Its parts, one to a stroke, for three to six of them | The whole world hears | Until the masons mend it, 45 minutes of work under |
| **Turn it** | The Sultan's hymn and a hand on the altar | Silent, slow | This rise and the next. It works for the visitors |

The three go together. While one crew sits the ringer down, another can break the Cells and no bell will ring for it.

What stops, stops on the next stroke. What comes back comes back on one.

## The state

```csharp
[RegisterComponent] public sealed partial class WGCathedralChapelComponent : Component   // on the chapel's altar
{
    public WGChapelKind Kind;
    public WGChapelState State;       // Stands, Broken, Turned
    public EntityUid? Keeper;         // whoever is at the work now (People, the keepers)
    public float Mended;              // 0 to 1 while Broken and under
    public List<EntityUid> Parts;     // what has to be broken
}
```

`WGCathedralChapelSystem.Has(WGChapelKind)` is the one question everything else asks: true while it Stands and somebody
is at the work. `Turned(kind)` for the other half. The laws ask `Kept(kind)`: the same as `Has`, as it was at the last
stroke. All three read the gate. `WGCathedralChapelEvent` on every change of state and as each part goes; a keeper
coming or going raises nothing, and isn't shown from space.

Every ship can read all six from space: red stands, gold is turned, dark is broken ([Orbit](Orbit.md)).

**Opposite chapels.** Law 6 takes a noise straight across the world, and the roads are 60 degrees apart, so each
chapel's echo falls at the one opposite. A crew that shoots up the Kennel is heard, a breath later, at whatever stands
across from it. The planner puts the Belfry across from the Cells ([Land](Land.md)).

## Breaking

A chapel hangs on its parts: chains, gates, pipes ([below](#the-six)). Anybody can get through one of them in half a
minute, with a saw or a gun or a charge. Then it holds.

**A part gives on the stroke, one at each, once somebody has looked at it for two of the four seconds.** The chain has
been cut right through and the bell goes on hanging from it. "It's through. It hasn't fallen." Then the end of the
breath comes round, everything on the world stands still, you look at the chain, and it goes.

- **If nobody looks, it is whole again.** A crew that cuts all three chains and is outside with its hands full when the
  bell strikes comes back to three sound chains. "You were sure you had cut this."
- **Looking is facing it:** a visitor on their feet with their eyes open, the part on their screen (within 3 tiles in
  Lamps Out), nothing between, and it in the quarter in front of them. Clicking on a thing, pointing at it or aiming at
  it turns you to it, as anywhere. Shut eyes don't count: as it is sung nothing has been done to it. Nor do a member's.
- **So those four seconds are the fight.** Nobody can shoot at you in them. Somebody has to have their eyes on the
  chain, and there are two [statues](People.md#the-watchers) at the door behind them that walk unless somebody has their
  eyes on those. One person alone can look for two seconds and turn round for the other two.
- **More hands don't make it quicker.** One goes at a stroke, however many are through. What has gone stays gone, and
  another crew can come and finish it.
- **The bell needn't ring.** With the ringer sat on the floor, or somebody else on the rope, parts give at the same
  second in silence, and you have to know when. Nobody stands still for it either.
- **There are 25 parts and a rising is 25 breaths.** Three to six to a chapel, which is three and a half to seven
  minutes in one place that everybody has heard about. No one crew takes all six in a rising, unless anchors have
  fallen.
- To stop it the Choir needn't win. They need nobody looking, for one stroke. A flash at the right second is worth a
  squad.

**It is felt all over the world as each one goes:** a chain, and the bell hangs crooked and every stroke after that is a
little flatter. A pipe, and the wind is a fifth less. A bolt, and three of the cells stand open. A gate, and two hounds
are out. A bier, and the light under the stones is a sixth lower. A cradle, and a third of a ship comes down. From orbit
its red lamp burns lower with each ([Orbit](Orbit.md#what-it-tells)).

When the last part is gone the state is Broken, at once, and it is loud: noise 30 in the garrison's count, 100 suspicion
on everyone seen near, and the sound carries over the whole world.

```csharp
[RegisterComponent] public sealed partial class WGChapelPartComponent : Component
{
    public WGPartState State;        // Whole, Through, Gone
    [DataField] public float Strength;   // damage that gets through it. Tools and fire set Through themselves
}
```

- A part takes damage and has no `Destructible`: at `Strength` it is Through, with a popup and a sprite of its own.
- From 68 to 72 s of each breath, by the clock and not by the bell, `WGCathedralChapelSystem` asks four times a second
  which of the parts that are Through have eyes on them ([Laws](Laws.md#what-nobody-saw)), and adds it up. The first to
  come to two seconds is Gone. At 72 s the rest that were looked at at all stay Through, and those that weren't are
  Whole again, damage and all.

**Mending** takes the masons 45 minutes of work under ([People](People.md)), six masons on one chapel, and twice that
for two. The one broken first is mended first. As work goes on the chapel stands in scaffolding, and when it is done the
parts are made again. If the world rises before then, it rises broken with the work part done. A chapel that only lost
some of its parts has them back as soon as the world is under.

## Turning

For the crew that came with a hymn instead of a charge. Quiet, slow, and worth more.

- A hymn source of the Sultan's within 18 m of the altar ([Procession](Procession.md)) and a hand on the altar for 45 s,
  in three stretches of 15, so an interruption loses at most one.
- No noise. Pilgrims in the chapel kneel for it. The best time is as [the hand](Laws.md#the-hand) leaves: the squad goes
  with it and is out for two breaths, and 45 s fit into the first of them.
- The altar's candles go from violet to gold, and so do the two lamps at the door, for the road to see.
- **It works for the visitors** for the rest of this rise and the next. Then it is the Choir's again. Meanwhile it keeps
  no law, no more than a broken one does.
- The Choir take it back sooner: a member's hand on the altar for 45 s, or a mason's while under, once nothing is
  broken.

A turned chapel can be broken by the Choir's own hand too. That is their choice to make.

## The six

### Belfry

| | |
|---|---|
| Stands | The bell can raise the alarm for the whole world ([News](News.md)) |
| Keeps | The stroke. Without it nobody stops, the statues are only statues, and the song stops short of its last note each time and begins again |
| Keeper | The ringer, up one ladder. Hands on the rope, counting |
| Parts | **3:** the chains the bell hangs from, up two ladders. 8 s with wirecutters or a saw, or 60 damage |
| Broken | The bell falls through two floors. Everyone on the world hears it, once, in the middle of the breath. No alarm, no stroke |
| Turned | The bell calms. Rung by hand, once in a turn of the hand: all pilgrims stop and kneel for 60 s, all suspicion under 70 goes to 0, and beadles not in a fight stand still. Everyone on the roads is a minute late from then on ([People](People.md#the-timetable)) |

`WGCathedralBell` keeps its verb: anyone can ring it. A visitor who rings the standing bell raises the alarm **where
they are**. Used well, that is a decoy.

**Take the rope yourself.** With the ringer sitting on the floor, a visitor can hold it. Nothing happens on the 68th
second unless they pull, and if they pull at some other time the whole world stops then instead, for four seconds, once
in a breath. It is the best seat on the planet for as long as the crew below can hold the door.

### Kennel

| | |
|---|---|
| Stands | Two packs on the roads, more in the pens. Trails of blood are followed |
| Keeps | The names. Without it no pilgrim calls you by the place kept for you, beadles have no right answer to ask for, and the hounds don't know their own |
| Keeper | The houndmaster, going along the pens |
| Parts | **4:** the pen gates, 150 damage each |
| Broken | The hounds scatter, two to a gate. 8 loose ones, no master, no trails. Beadles don't challenge: they let you by or they don't, on what they see. The line that was kept for you is only a piece of road, and pilgrims walk through it |
| Turned | Also turned by feeding: 8 pieces of raw meat handed to the pens (`MobOfferEvent`, `MobTame`). Two hounds follow whoever fed them last and lead to the nearest prisoner, then to the nearest visitor who is down |

On a table in the room to the left of the door is a box of collars. If the crew has lost an animal in the Coda this
round, its collar is in the box, and the hound is in the third pen.

### Slipway

A long hall with a ship in it, in three pieces: bow, middle and stern, each on a cradle of its own, with room to walk
between them. They were cut clean across. You can see her bunks from the side.

| | |
|---|---|
| Stands | One of the round's lost ships is put together here, a length to each turn of the hand, under or up. As the third is finished the cradles are empty, and she lies whole at [the steeple's moorings](Steeple.md#the-way-in-and-the-way-out). Three at most. While the world is up they fly out as raiders |
| Keeps | What was lost and is still in use: [the Mirror Dock](Strange.md#the-mirror-dock), and every third road lamp, which still runs off a ship's cell |
| Keeper | The shipwright, taking the name off a ship's bell |
| Parts | **3:** the cradles, 400 damage each, at either end. Blasts work. The length on it comes down with it, and is to do again. None of those after it goes up before it has |
| Broken | No more ships. Those already out stay out. Every third lamp on every road goes dark |
| Turned | The next ship to be finished is the visitors': she is at the moorings, unlocked, and flies for whoever has the helm |

- **Nobody sees her go up.** There is no door in the hall that she would fit through, and she is far bigger at the
  moorings than her three lengths were in the hall. The shipwright, asked, says "She's at the top," and starts on the
  next bell.
- **A crew can see how far it has got.** One that comes in as the middle is finished has seven minutes to think about
  it.
- Which ships: the Chapel of Ships' record of the lost ([Rooms](Rooms.md)), newest first, by `VesselId`, of any size.
  With none lost: Metis or Mudskipper, as the siege uses.
- **The lengths are fittings,** one small ship of 20 tiles by 11 in 82 pieces, which serves for every ship. The ship
  herself is loaded once, from the shipyard's file, and put at a free arm by `ShuttleSystem.TryFTLDock`, as the old
  station's berths did. With no arm free, or a visitor on the top deck, she waits, and so do the cradles.
- Raiders are an encounter, `WGEncounterCathedralRaider`, copied from `WGEncounterNecroticFleet`, `start: Manual`,
  profile `WGCrewProfileChoir`. `WGEncounterSystem.TrySpawn` picks hulls from the prototype's `vessels`; give it one
  optional argument, a hull by ship key, for this.
- They keep their old name with the paint gone: "The Mudlark" is still on the radar.
- One flown out by visitors can't be sold. The shipyard asks for a deed, and only a `WGSalvageClaim` gives an
  encounter's ship one, so give none. To be sure, its altar carries `ShipyardSellCondition { blockSale: true, reason:
  ... }`, which the console looks for among the grid's direct children. A drydock won't break her up either
  (`WGDrydockUnbreakable`).
- A lost ship that somebody has found and boarded is no longer lost, and one with anybody still aboard isn't taken.

### Organ Loft

| | |
|---|---|
| Stands | 0.12 Drift a second for every visitor under the open sky or in the church, up to 45. The crew channel and handhelds, the only radio that works here, carry noise |
| Keeps | The wind, and what is done again: echoes, the wells, the kept walk's words |
| Keeper | Two blowers, one at each end of the bellows. Stopping one is enough: the bellows go down and stay down |
| Parts | **5:** the Throat (`WGCathedralThroat`, exists) and the four great pipes, 150 damage each |
| Broken | None of it. Ash falls straight down. The church's own hymn goes on: it has pipes of its own |
| Turned | Drift falls by 0.5 a second for visitors on the world, and it is the Choir's radio that is noise |

- **While it plays nothing fades.** `WGDriftMindSystem.Add` counts a head as fed even when it is over the cap, so 45 is
  a floor as much as a ceiling: what a visitor spends beyond it ([Sight](Sight.md#what-drift-costs-all-in-one-place)) is
  gone until the bellows stop. That makes the Loft worth a visit in itself.
- **Why so little.** 45 is reached in about 6 minutes and is under the 50 where the sung world starts to show
  ([Sight](Sight.md)). So a visit in which nobody does anything clever ends with everyone uneasy and nobody lost. What
  takes people further is what they choose to do.
- Drift: `_driftMind.Add(mob, 0.12f, Unmooring, cap: 45f)` once a second over `Visitors`. It must be every second:
  `WGDriftMindSystem` ticks once a second and fades by 0.4 any head that nothing fed since its last tick, so feeding
  every 2 s would lose 0.4 in between.
- Noise: nothing garbles radio yet, not even the Lattice, whose `GarbleAt` is for signals and readouts.
  `RadioReceiveAttemptEvent` can only refuse a message. `RadioSystem.SendRadioMessage` raises
  `RadioTransformMessageEvent` on the radio before it sends, by reference, and takes the words back from it. Raise that
  one broadcast as well (one argument, marked `WOLFGATE(Cathedral)`), and have `WGCathedralChapelSystem` subscribe
  broadcast: if `args.RadioSource` is on the world, `args.Message = WGLatticeMath.Garble(args.Message, 0.3f, seed)`.
  That is plain text; `WGFragmentText`'s scramble is markup, which radio escapes. The two present subscribers are
  directed, so neither clashes.
- **Trap:** `SendRadioMessage` adds the words to `_messages` before the transform and removes them after it, by the
  changed text. A garbled message would leave its original in the set, and nobody could send that line again all round.
  Nobody changes the words today. Keep the first text in a local and remove that one, in the same marked edit.

### Charnel House

| | |
|---|---|
| Stands | Whoever dies on the world and lies through a whole breath, where they fell or on a bier, rises Remade on the stroke. Once: what is put down again stays down |
| Keeps | The stones, and the light under them. Without it they lie in the ground, and it is dark all through the breath |
| Keeper | The washer. Hands first, then the face, then the eyes |
| Parts | **6:** the biers. They burn: any fire on one for 10 s |
| Broken | The dead stay dead, and where they fell |
| Turned | The dead are kept: bodies on the biers don't rot, never rise, and when the world sinks they are left at Lantern Post |

- Players' bodies: the Lattice's rule holds, nobody is turned against their will. A player's body rises as an NPC only
  if the player has left it for good or taken the offer to return ([Returned](Returned.md)). Otherwise it is carried and
  laid out, never turned.
- Bodies carried there also fill pews ([Pews](Pews.md)).

### Cells

| | |
|---|---|
| Stands | 12 cells. Prisoners taken by raiders and beadles are held and offered the song |
| Keeps | Every way that comes back on itself: [the Long Road](Strange.md#the-long-road), [the One Room](Strange.md#the-one-room), the steeple's stair |
| Keeper | The turnkey, trying every door in turn |
| Parts | **4:** the long bolts. Each runs through the doors of three cells in a row. 250 damage, or 10 s of work with a crowbar. Three cells open with each |
| Broken | Every cell opens. No one can be held |
| Turned | They hold the Choir. A member locked in a cell doesn't rise if they die there, and can't answer the pulpit |

- **Taking prisoners:** beadles don't finish off someone who is down. Two carry them (`Carry`) to a cell, take what is
  in their hands, back and belt to one of two chests inside the gatehouse, and treat the bleeding. A tank they are
  breathing from is left them. The gate is shut and never locked: only the cells are.
- **A prisoner** gets `WGChoirSystem.Offer(session, mob)` as they are locked in, and again each time the hand lies over
  the Cells. They can see it coming, through the bars. It is public and ignores the caps and Drift. They can say no each
  time. On this world a yes only means joining.
- **Every cell can be got out of alone:** a loose bar (60 s of work, silent, once per cell), or the drain in the end
  cell to the crypts. Nobody has to sit and wait for a rescue. A bar that has been set fast again after that takes 2
  minutes.
- In turned Cells nobody but the Choir can be locked in.
- The third time it comes round without a yes, which is 15 to 21 minutes, they are let go in the nearest village, in a
  pilgrim's robe and without their gear. The Choir have no use for them. **This keeps a prisoner from losing their
  round.**
- NPC prisoners (from raids and contracts) join after 10 minutes and fill a pew.
- **As it is sung there are no bars.** A prisoner who shuts their eyes sees a guest room with the door open, a made bed
  and a jug of water, and can't walk out of it. One who has 60 Drift can.

## One thing in each

Each has one thing in it that nobody mentions, and each is something else as it is sung ([Sight](Sight.md)), on the same
footing, tile for tile.

| | There, for whoever looks | As it is sung | As it is sung, once it is broken |
|---|---|---|---|
| Belfry | The rope isn't tied to the bell. It goes up past it and out by a hole in the roof, and it is taut | A kite string, going up out of a walled field between four trees in blossom. The kite is white and as big as a barn door. It hangs out over the road, and whoever goes by with shut eyes goes under it. On the stroke it hangs still | There is no kite. Everyone in the field is looking up |
| Kennel | A lead hangs over every bed by its loop, at the height of a hand | A yard with 16 beds and 15 dogs, all of them pleased. They look past you at the door. Each is waiting for somebody | The gates are open and the dogs have been fetched, all but one |
| Slipway | A ship in three lengths. At the moorings she is bigger than she was in the hall | The day of the launch. She is whole, and the gaps between the lengths are her decks. There are flags on her, and a bottle hangs ready at the bow | She has gone. Everyone is still waving |
| Organ Loft | The air behind the bellows is warm, and damp | A garden, and a see-saw as long as the bellows, with two people on it where the blowers stand. They wave. Neither of them has ever got off | One has got off and is sitting on the grass. The other is still on it, down at the low end, waiting |
| Charnel House | The last bier is always made up, with the sheet turned down | A bath-house, with clean towels. People are sitting up on the benches having their hair dried | The benches are empty. The towels are folded, and wet |
| Cells | Every door has a bolt on the inside as well | A guest house with no guests. The doors are open and all twelve beds are made | The doors are shut |

- **The rope pulls.** Whoever takes hold of it is told so, once: "It pulls." When the bell falls the rope runs up
  through the roof and doesn't come back, and the masons hang another. Nobody on the world will say what is on the other
  end of it.
- **The bolt works.** Shoot it from the inside and the turnkey tries the door, finds it shut and goes on, and so does
  anyone who is searching. It is the best place to hide on the world, and it is a cell. Each time the hand comes over
  somebody asks through the door, kindly, whether you are ready.
- **The last column is what the Choir see of a raid.** To a crew it is chains and noise. To a member it is that, and
  they are never told what it means. When the Cells are opened, what a member sees is every door in the guest house
  shut.

## Which matters most

There is no order, but there is a first question: which law is in your way? A crew that can't stand still for the bell
goes to the Belfry. One that is lost on the Long Road wants the Cells. One whose words keep coming back wants the
blowers.

There is one garrison. A crew that takes the six one after another meets all of it each time, and runs out of breaths.
Six crews at once meet a sixth of it each, and have all six down within ten minutes of getting there, and that is the
best evening this world can give. What each kind of crew should come to is in
[People](People.md#what-a-fight-should-come-to).

## All six

With every chapel broken or turned at once, on the next stroke **it is only a place.** The breath stops on the ground.
Shadows fall away from the lamps. Those with shut eyes see the dark. The Choir, players too, see it as it is, some of
them for the first time, and so does every pilgrim on it: they stand in the road with their eyes open and don't know
where to go.

- [The timetable](People.md#the-timetable) stops where it is, and those in it stand there. Nobody is in the close.
- Pilgrims stop work, stop telling, and will follow anyone who asks (`MobCommand.Follow`), 12 at most to a crew, who may
  take them home for 2,000 each ([Procession](Procession.md) has the same rule).
- Beadles fight on. The Precentor too.
- One popup for everyone there: "It has stopped." An announcement to the sector, plain: "The world has gone quiet."
- It lasts until any chapel is taken back or the world sinks. **It finishes nothing (Decided).** Under, the masons open
  their eyes, look at what there is to do, shut them, and start.

## Tests

- `CathedralChapelTest`, a case for each kind: stands gives the power, broken takes it away, turned gives the other,
  mended gives it back after 45 mason-minutes (fast-forward the counter).
- `OneToAStroke`: three chains cut in one breath go at three strokes; with nobody in the tower at the stroke all that
  were cut are whole; with the only visitor there down, facing away, or their eyes shut, or a member looking, the same;
  what is gone stays gone; with the ringer stopped it still goes at 68 s. The parts of the six come to 25.
- `PrisonersCanSayNo`: a held player declines three times and is let go as the hand comes round the third time.
- `ACellHoldsTheChoir`: a member who dies in a turned Cells stays down until let out.
- `TurningIsQuiet`: no noise is added.
- `BoltedIn`: a squad that searches the Cells passes a visitor behind their own bolt, and finds one who isn't.
- `AKeeperStopped`: the power and the law are off from the next stroke, back with the next keeper; the state never
  changed.
- `AllSix`: broken and turned mixed, it goes quiet; one taken back and it breathes.
