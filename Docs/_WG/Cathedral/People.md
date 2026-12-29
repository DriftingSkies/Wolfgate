# The people

Who lives on the world and what they do all day. Steps 6 and 7 of [Plan](Plan.md). What they notice and whom they tell
is in [News](News.md).

**Decided:** its people run it, on Numob. Stop the person and what they do stops. There is no gravedigger.

## Who

| Who | Body | Brain | How many |
|---|---|---|---|
| Pilgrims on the road | `WGMobPilgrim`, any species, robe and hood | Asleep, until they are disturbed ([The timetable](#the-timetable)) | 148 in the timetable, bodies only for those near somebody |
| Beadles | NpcCrew crewmen, `WGCrewProfileBeadle` | NpcSquads, five to a squad | 20 to 90 |
| Hounds | `WGMobCathedralHound` | Family `WGCathedralHounds` | 2 packs of 4 |
| Risen | Remade of the congregation and the Charnel House | The Remade's own | As many as lie dead, 6 to a stroke at most |
| [Keepers](#the-keepers): ringer, blowers (2), washer, houndmaster, turnkey, shipwright | Pilgrim bodies with a job | Pilgrims' family, one job each | 7 |
| [Lamplighters](#the-lamplighter) | Whoever is nearest on the road | The same | 2 at most, from the timetable |
| [Masons](#masons) | None | None: a clock | Nobody meets them |
| [The Chandler](Steeple.md#the-chandler) | Pilgrim body, a pole and a light | None: a walk of its own | 1 |
| Watchers | Statues | None, until the stroke ([below](#the-watchers)) | 36 |
| Precentor | `WGMobPrecentor` | Family of its own, a boss | 1 |
| Dissenters | Pilgrim bodies | Pilgrims' family with a dialogue | 7: one to a passage, and one on the roads who hums out of tune |

### How many

`WGCathedralGarrisonSystem` musters squads of five by how many players are on:

```
squads = ceil((5 + online / 13) * (0.75 + 0.5 * filled) * patrols), at most 18
filled = share of pews with someone in them        patrols = what the evening's feast makes of them
```

At 175 players with half the pews filled: 18 squads, 90 beadles. With 40 on: 8 squads. With nobody on and empty pews: 4.
It is looked at all the time, and a squad that has been mustered is never sent home. **Nobody is replaced while it is
up.** Under, somebody new takes the line of one who is gone every 20 s, the beadles' and hounds' first.

Those who walk the roads are 148 whatever the hour, since a line in a timetable costs nothing. The villagers are among
them: some lines begin and end at a cottage.

`WGCathedralGarrisonComponent` on the ground has the squads, where each is sent, and what has been heard where.

### How they move

They all keep one time ([Laws](Laws.md)). It is what makes them look like more than mobs, and it is cheap:

- **In step.** A walking pilgrim's feet land on the half second by the world's clock, left on the even, right on the
  odd. Client only: `WaddleSystem`'s bob, driven by `CurTime` and not by the distance walked.
- **On the stroke they stop,** 68 to 72 s, whatever they are doing. `WGHeldComponent` and `HoldsCourse`; never by taking
  away their leave to move, which ends their jobs ([Laws](Laws.md#the-build)).
- **Eyes shut, eyes open** ([News](News.md#ears-and-eyes)).
- **They make room.** A visitor who stands in a file's way is flowed round, at an arm's length, and the file closes up
  again behind them. Nobody bumps into anyone.
- **They never hurry,** but for the runner.

### The timetable

**Everyone who walks here has walked it before.** Each has a line in a timetable one turn of [the
hand](Laws.md#the-hand) long, six breaths, and does all of it again in the next turn: out of a cottage in the west,
along to the third lamp, a minute on their knees at a stone, past two people coming the other way, home. Stand at one
lamp for seven minutes and the same people pass it at the same seconds. The same two meet there, and one of them says
the same thing, and the other finishes it.

- **Who is in it:** three files of 16 ([The procession](#the-procession)), 60 who walk alone and 20 pairs. By a road
  that is 5 going by in a breath, and nobody at all in sight for a third of the time: 8 seconds of it as a rule, seldom
  more than half a minute. Two who meet and say a call are heard from any one spot about twice in three breaths. That is
  enough to teach a visitor the calls by the time they reach the church, and enough empty road to talk on.
- **Kill one and nobody comes.** At that second there is nobody at that lamp for the rest of the rising. Those who used
  to meet them still say their half, and leave room for the other.
- **Disturb one and they lose their place.** They open their eyes, they do what [News](News.md) has them do, and when it
  is over they are late. Less than half a minute late, they walk a little quicker until they aren't, out of step the
  whole way: the only people on the road who are. Later than that, they stand on the verge where their line goes by, and
  wait for their own time to come round, and step back into it.
- **Returned players aren't in it,** and somebody who has watched one road for two turns can tell
  ([Returned](Returned.md#so-nobody-can-tell)). Nor are those who keep to a place, nor dissenters. So it is a reason to
  wonder about someone and never a proof.

**And there is a line in it for you.** The place kept for each visitor ([Laws](Laws.md#4-there-is-always-a-place-kept))
is a line like any other, and nobody is walking it.

- Pilgrims step round an empty piece of road. They say good evening to it by the name they have been calling you, and
  half of a call, and wait, and go on content.
- **Walk where it is, when it is there, and you aren't noticed.** Within 1.8 tiles of it you count as you do in the gap
  of a file ([News](News.md#what-is-seen)). It goes where a pilgrim would: from lamp to lamp, past the chapels, in at a
  door and out again. Nobody asks who walks. They can see who it is. With the Kennel broken nobody knows whose place is
  whose, and it is no use.
- **It costs what everything costs that helps you pass.** 0.1 Drift a second, over what the organ gives, and it doesn't
  fade while the organ plays. Walk it for one whole turn without leaving it, and the song asks you, as it does in your
  seat ([Pews](Pews.md#the-seat-that-is-kept-for-you)). You have been walking it, after all.
- It can be found by watching where people greet nobody. Shut your eyes, and someone is walking it, in their best clothes
  and about your height. Catch up and look: it is you. As you step into the place they aren't there any more.
- Which line is yours is settled as you set foot there: the one, of the 24 that are kept, that goes by nearest to you in
  the next two breaths. With more than 24 ashore two people have the same one, and will meet on it.
- **It doesn't stay empty for whoever stays.** Someone who dies here, or says yes to the song, is walking theirs by the
  next stroke. It is a hood like any other. To shut eyes it is them, and they are glad to see you. It knows how to walk
  and nothing else.

**The build.** `WGCathedralTimetable`, pure and shared: the server builds it from the plan, the client is sent only the
line that is kept for its own player.

```csharp
public sealed class WGTimetableLine
{
    public int Seed;                  // looks, name, which calls. The same 148 people every round, on new roads
    public (Vector2 At, float Stop)[] Way;   // points on planned cells, and the stay at each: 10 to 75 s
    public float Offset;              // where in the turn it begins
    public int? File; public int Rank;       // in a file: the leader's line, 1.6 / 2.5 s later for each pair
    public bool Kept;                 // nobody walks this one
}
static WGTimetableLine[] Build(WGCathedralPlan plan, int seed);
static (Vector2 At, Angle Facing, WGDoing Doing) Where(WGTimetableLine line, TimeSpan now);   // stops on the stroke
static IEnumerable<(int A, int B)> Meets(...);   // passing within 1.5 tiles. The lower seed calls
// Round a landed ship. The time it takes comes out of the next stop.
static WGTimetableLine Bend(WGTimetableLine line, Box2 hull, WGCathedralPlan plan);
```

- **When the bell doesn't keep time.** With the Belfry silent nobody stops, and everyone walks a little slower instead,
  so that each breath they are where they would have been: `Where` takes 72 s for what it did in 68, as the hand does.
  When the whole world is held at some other time (a visitor on the rope, a turned Belfry) the table's own clock stops
  for as long, and they are all late together until the world sinks. The files no longer come in with the hand, and
  anybody who has been watching will see it.
- **When only one of them stands,** for a call that nobody answers, they walk their own line as late as they are and
  make up for it by three seconds in ten. Never straight for where they should be: that cuts the corners of the road.
- **Who leaves it for good:** those who die, those who go off behind [the Sultan's hymn](Procession.md), and whoever
  takes a keeper's post. Theirs are lines nobody walks until the world is under, and nobody has been told to go round
  them.
- **Don't take the lines as they come.** 80 drawn at random leave a road empty for three fifths of the time and up to
  four minutes at once, since everyone's shortest way is the same few roads. Draw 1,400 (home, one to three places to
  go, home, 500 to 950 tiles in all, the rest of the turn shared out among the stops), and keep the 80 that together
  leave the least road empty, one at a time, the best first. Then the 24 that are kept, chosen so that one of them goes
  by every landing field's stretch of road in any two breaths: 12 would do it.
- Walking time is 68 s in every 72 and walking is 2.5 tiles a second, so a line is 1,020 tiles long less its stops. It
  ends where it begins: there and back, or right round over the edge.
- **A body only where somebody is near.** `WGTimetableSystem`, every 0.5 s: a line whose place is within 24 tiles of
  someone with a mind gets a body, made from its seed, and never within 14 of anyone; one that is 32 from everyone, and
  isn't hurt or out of its place, has it put away. That is about 6 to a place on the roads and 21 when a file goes by.
- **The body has a brain and it is asleep.** `HTNComponent.SleepPlayerCheckRangeOverride = NPCSystem.ManualSleepRange`,
  then `SleepNPC`: the server's own pass leaves such a one alone, as it does the crews of vehicles
  (`WGVehicleCrewSystem.cs`). `WGTimetableSystem` moves it itself, each tick, as `WGAquaticSystem` moves fish: write
  `CurTickWalkMovement` toward `Where(now + 0.3 s)`, and `LastInputTick`, after `NPCSteeringSystem` and before physics.
  Raise `SpriteMoveEvent` as each stops and starts, as steering does: idle movers are taken off the update list
  (`WGParkedMoverComponent`), and one whose input is only written to is found again up to ten ticks late. All of them
  have to start on the same tick after the stroke.
- **What wakes the brain:** their eyes opening, a hurt, a thing handed to them, a hand on them, a dead friend in the
  road, being 4 tiles from their place for 5 s. Then the range goes back to what it was, `WakeNPC`, and the line has
  nobody on it until they step back in.
- A way round a visitor who stands in it is worked out here and not by steering: 0.9 to the free side while they are
  within 1.5 tiles of the way ahead.

### The truce

`WGPlanetNativeSystem` makes every NPC whose brain starts on a planet a native, and natives never fight each other. So
pilgrims, beadles, hounds and Remade get on without a faction rule. A raider that lands with a crew NPC counts as one
too. Players are never natives, returned pilgrims among them: they are spared by the rules in [News](News.md).

New NPC faction `WGPilgrim`, friendly with `WGChoir` and `WGRemade`. Beadles are `WGChoir`.

## Families and traits

`Resources/Prototypes/_WG/Cathedral/numob_family.yml`:

```yaml
- type: mobFamily
  id: WGCathedralPilgrims
  priority: 150
  parents: [ WGMobPilgrim ]
  always: true
  root: WGPilgrimCompound          # Opening, Duty, Job, Quiet; as WGCivilianCompound without the vendor needs
  expectedJobs: [ FallIn, Tell, Kneel, Keep, Ring, Light, Mend, Carry, Listen ]
  alliedWith: [ WGCathedralHounds, Squatters ]
  traits: [ WGPilgrimBody, WGPilgrimWatch ]

- type: mobTrait
  id: WGPilgrimBody
  layer: Body
  components:
  - type: MobSenses
  - type: MobHazard
  - type: MobRules
    engagement: Never              # they never fight
  - type: MobRoutine
    cycle: [ { activity: Spots, minutes: 6 }, { activity: Rest, minutes: 4 }, { activity: Wander, minutes: 3 } ]

- type: mobFamily
  id: WGCathedralHounds
  priority: 150
  parents: [ WGMobCathedralHound ]
  always: true
  traits: [ Animal, WGHoundPack ]  # MobPack: minAllies 2, shadowRange 6
```

The exact compounds to copy from are `WGCivilianCompound` and its parts in
`Resources/Prototypes/_WG/Numob/civilians.yml`, and `Resources/Prototypes/_WG/CavernEncounters/numob_family.yml` for a
family that brings its own root. A family's tree must be able to run every stage of each job in `expectedJobs`, or a
test fails (`NumobRequirementsSystem.Jobs`).

## Jobs

Each is an `IMobJob` in `Content.Server/_WG/Cathedral/People`, one system to a job. Copy the shape of
`WGCrewFireSystem`. The mob holds its own state in one component to a job.

| Job | Category | Who | Stages | Ends when |
|---|---|---|---|---|
| `Tell` | Emergency | Any pilgrim | Run, Say | The news is told ([News](News.md)) |
| `Ring` | Emergency | Bell-ringer | Climb, Ring | Three blows |
| `Keep` | Duty | A keeper | Go, Keep | Never by itself ([The keepers](#the-keepers)) |
| `Carry` | Duty | Two pilgrims | Fetch, Straighten, Lift, Bear, Lay | A dead body is on a bier or in a pew |
| `FallIn` | Duty | Whoever has lost their place in [the timetable](#the-timetable) | Go, Wait | Their time comes round. The brain goes back to sleep |
| `Light` | Duty | Lamplighter | Go, Light, Sit | No lamp of their road is out |
| `Kneel` | Routine | Pilgrims | Go, Kneel | 40 s |

### The procession

Sixteen lines of [the timetable](#the-timetable) that are one line, each pair 1.6 tiles behind the last and 0.7 to
either side of the middle of the road.

- Three files. **They keep the hand's time** ([Laws](Laws.md#the-hand)): on every second stroke one comes in off the
  edge by the road the hand is lying on.
- **They never turn round.** In by one road, 40 s on their knees at its chapel, round the ring to the great doors, one
  breath in the pews, and out by the road opposite, all the way to its end. There they walk on. The world has no edge
  ([World](World.md#no-edge)), so they are coming in again where they began, and the hand is lying on that road again,
  because the whole way round is one turn: 293 seconds of walking, 40 kneeling, 24 of strokes and 75 in the pews. They
  have been walking for years, all of it in one direction.
- **On one of the six they leave the road,** at a gap in the hedge, and walk round by a path of their own
  ([Strange](Strange.md#the-long-road)). It takes three seconds longer, and they sit three seconds less.
- So three roads are for coming and three are for going, all round. A visitor who falls in with one that is leaving is
  carried off the end of the world and out onto the far side of it.
- **The Toll's doors open for them** (a rule beside the Vigil's in `OnOneWayOpen`: a procession member within 6 tiles).
- **The gap.** Behind every fourth pair there is a space of 2.5 tiles where another pair would be. Nobody looks at it
  and nobody steps into it. A visitor who walks in it is in the procession, robe or none; one in a robe is anywhere
  within 2.5 tiles of the line (`InProcession(mob)`, which is what [News](News.md) asks). Those in front of you will not
  turn round. If you leave it, the one behind says "Mind the step," to nobody.
- One that is killed leaves a second gap, and nobody closes up. When half of a file are gone the rest walk on as they
  were, with the spaces between them.
- From the second rising on, eight more walk where a visitor walked last time, once, by no road at all
  ([Strange](Strange.md#the-kept-walk)).
- **Block:** a ship that lands on their way is walked round, through the graves, from the next stroke on (`Bend`). Until
  then they kneel where they are, facing it.
- When the alarm sounds everyone on the road opens their eyes, breaks up and goes home, by the door their line goes in
  at or else to the nearest village, and stays in for as long as it lasts. For that time the timetable is empty, and
  players in robes who stay outside stand out. When it is over they come out where their lines are by then, all of them
  at once, and go on.

### The keepers

Seven people at the chapels who each do one thing, in time with the world, and without whom it doesn't happen
([Laws](Laws.md#8-nothing-happens-by-itself)). They stand at their chapel's work and don't walk the roads.

| Keeper | Where | What you see them do |
|---|---|---|
| Bell-ringer | The Belfry, up one ladder | Hands on the rope, counting under the breath. Lets go at 67.5 s |
| Two blowers | Behind the organ | One arm of the bellows each. Down for the world's breath out, up for its breath in |
| Washer | The Charnel House | Washes the hands and faces of the dead, and shuts their eyes. Everyone in the pews has been through her hands |
| Houndmaster | The Kennel | Goes along the pens saying names |
| Turnkey | The gate of the Cells | Walks the row trying every door, in order, and begins again |
| Shipwright | The Slipway | Has a ship's bell on the bench and is taking the name off it |

- **`Keep`** is a job with no end: at their post the keeper is `Keeping`, and `WGCathedralChapelSystem.Kept(kind)` is
  true. One question for each law. Asleep because nobody is near, they are still keeping.
- **Stopping one, quietly:** take hold of them for 5 s, or stand that long in front of one who is on the way to their
  post, and they let go, sit down on the floor and look at their hands. No suspicion, if nobody else is there. Give them
  something, the same. They don't call out. A minute later they get up and go to the nearest village, eyes open, and
  don't come back this rising.
- **Killing one** does it too, at once, and is heard as any killing is.
- **What stops, stops on the next stroke,** and not before. What a crew has done is felt all over the world at once: the
  wind doesn't get up again.
- **Another comes when the hand next lies over the chapel,** so in anything from one breath to six: a pilgrim steps out
  of their line a breath before, without being told, and walks there. They can be met on the road, and turned back like
  any other. A crew that stops a keeper as the hand is leaving has seven minutes. Six replacements in a rising, over all
  the posts; then nobody comes.
- A returned player can take an empty post and keep it, or keep it badly ([Returned](Returned.md)).

### Whoever is down when the bell strikes

Nobody in the sector dies of a shot alone: they go down, and it is minutes before their brain stops. Out here the
bell is quicker. One of the Shard's people who is unconscious as it strikes doesn't breathe in again. A crew that wants
to save one has until then, or drags them to where [the song doesn't carry](Laws.md#where-the-song-doesnt-carry). Those
who are awake, and a hound that is somebody's own, are spared (`WGLaidStraightSystem.StopTheirBreath`).

### The dead are laid straight

A body lying outside gets seen to at the next stroke that nobody is looking. Its eyes are shut, it lies straight in the
middle of the tile with its head to the side the church is on, and it is some time before anyone fetches it. Examine:
"Somebody has shut their eyes." A crew coming back for one of theirs will find them tidied. Whoever is dragged away and
left somewhere else is seen to again (`WGLaidStraightSystem`).

### Whoever falls asleep is put to bed

It is for a visitor who lies down to sleep out here, and for one whose player has gone and left them standing in the
road.

- **At the next stroke that nobody is looking there is a blanket over them.** At the one after that they are gone.
- **They are in a bed in the nearest village, behind one of the doors that won't open.** It opens while they are in
  there. Their boots are side by side by the door and what they had in their hands is on the chair. Nothing is taken.
- **The crew is told, if it asks.** For two breaths after, the pilgrim nearest to where they lay says to whoever comes
  by: "They were tired. They're at Long Acre." It is the truth.
- **Nobody of this world touches a sleeper.** Squads go by, and a hound that was following them lies down across the
  door. But it is no use lying down in front of somebody who knows you. They wait beside you until you are up.
- **Never to a pew.** A pew is for whoever sat down by themselves.
- **It costs** what everything does that helps you pass, 0.1 Drift a second while they lie there, up to 45. They have
  [the dream](Laws.md#one-dream) like anyone.
- **They wake** and are told: "You're in bed. Your boots are by the door." Which bed, they have to go and see.
- Not somebody in a chair or a bed of their own, not aboard a ship, not where [the song doesn't
  carry](Laws.md#where-the-song-doesnt-carry), not within a minute of being hurt, and not somebody who is down: those
  are [carried to the Cells](Chapels.md#cells). A crew that doesn't want it has to have somebody sit up and look.
- It is a way to cross the world unseen. It takes two breaths, somebody else picks where, and your boots are off.

**The build.** `WGCathedralBedSystem`, on the stroke, over `Visitors`: `SleepingComponent`, or
`SSDIndicatorComponent.IsSSD`, for 72 s. `WGCathedralEyes.On` says whether anyone is looking. The blanket is a sprite
layer. Then `SetCoordinates` to the bed and `TryBuckle`, boots unequipped on the floor, hands emptied onto the chair.
Nobody walks them there, since nobody is to see it.

### The lamplighter

Anyone can put a road lamp out with an empty hand, in 1 s, and light it again with any flame. A shot that is aimed at it
breaks the glass, and that isn't mended while the world is up. Whoever stands within 8 tiles sees who did it: 15
suspicion.

- **Somebody comes to light them.** When [the hand](Laws.md#the-hand) next lies over the road, a breath after the first
  went out at the least, whoever is nearest steps out of their line with a light on a pole, eyes open, and goes from
  lamp to lamp. Stand in front of them or take them by the arm for 3 s, or give them something, and they sit down by the
  road for a minute. The rest of the lamps then wait for the hand to come round again.
- **Four in a row make a stretch of road dark** (`WGRoadLampSystem`). To open eyes it is the same as the hand. A squad
  whose round leads there stands at the edge of it and looks in until its round comes back that way, and a chapel's squad
  can't get home. One that has been sent for goes in all the same, and so do hounds.
- **Something comes up there.** Once it has been dark for 90 s and a visitor is in it, one of the Remade comes up beside
  the road, off everybody's screen, and another every 3 minutes: one to a road at most and four in all, each from the
  garrison's number. It knows where whoever is in the dark stands. Anybody in the light it leaves alone, unless they hurt
  it, and it carries nobody off. With the lamps lit it is gone as soon as nobody looks. On the evening of
  [Lamps Out](Feasts.md) every road is like that from end to end.

### Masons

Nobody ever meets them. While the world is under their work goes on as a clock: 45 minutes to a chapel
([Chapels](Chapels.md)), and a lamp is whole and lit again as soon as nobody is near it. A wall, a door or a window that
is gone stays gone for the round.

## The garrison

`WGCathedralGarrisonSystem`. **There is one garrison, and it goes to the loudest place.**

- Posts, in this order for as far as they go round: a squad at the church, one at each chapel that stands, and the rest
  walk the lit roads (`WGSquadOrder.Move` along the centreline, then back).
- **A chapel's squad keeps to the timetable as everyone does** ([below](#the-timetable)). As [the
  hand](Laws.md#the-hand) leaves its chapel it goes after it: down the road to the close, ten seconds there, and home.
  It is gone for two breaths, the same two in every turn, and the chapel has its watchers and nobody else. With fewer
  than seven squads each goes twice in a turn, the second time three breaths after the first. The same orders as the
  rest have, given by the clock. A noise calls it off its walk as it would off its post.
- **So there is a right time to come, and it can be seen from the road.** The dark goes by, and then the lantern. A crew
  that wants to be quiet waits in the graves for both of them to pass. One that means to be loud does better to find
  them at home: met at the door they are five, and if they are out they come back on the bell with all the others. With
  25 fighters on the world a loud crew of five breaks its chapel about half as often if it begins while they are away.
- Walking in from a field, a crew meets a squad four times in ten with 25 fighters, one time in two with 50 and three in
  four with 90.
- **Noise** is kept by place: 32-tile squares, a number that fades by 10% a second. A shot adds 1, a blast 15, a broken
  window 3, a dead beadle 5 once somebody has come upon them, a runner's report 10, the bell 30 at the place it was told
  of. So does a landing within 30 tiles of a road, 10. The middle of every landing field is further off than that.
- Every 5 s: squads at their posts are shared out over the squares with noise above 5, by their share of all the noise,
  nearest first. Beadles know only what they were told: a square nobody has reported (no shot heard, no runner, no bell)
  gets nobody.
- **A squad that has been sent goes.** It isn't called off or sent on by what is heard after, only by a member's order
  ([Choir](Choir.md#leading-the-garrison)). Shared out again as they walk, they spend the whole fight going to and fro
  past the church between a noise and its echo.
- **They come in on the bell.** Squads sent to one place don't go in as they arrive. Each stops 11 tiles short, in the
  road or among the graves, sets its lantern down with a knock, and stands. On the last second of the next stroke all of
  them walk in together. Eleven tiles is just past the edge of a screen, and a lantern on the ground lights nine. So a
  crew that has made a noise hears the knocks, two, three, five of them, and sees white light come in over the edge and
  get stronger with each, with nobody standing in it, and knows to the second when. In orders that is `Move` to the last
  clear cell on the way, and `Assault` as the stroke ends; looks for 60 s, then back to the post. A squad that meets
  somebody on the way fights where it is.
- One crew meets all of them. Six crews at six chapels meet a sixth each.
- 30 of the congregation at most are awake at once; the rest stand up as those fall.

Spawning is `_crew.SpawnCrewman(role, post, ..., loadout, body, name, WGCrewProfileBeadle)`, then `_squads.Form(ground,
voice)` and `Join`, as `WGTrenchWarSystem` does. One man a tick.

**Beadles** carry a stave, and two in five a long gun. The one in front has a lantern, **the only white light on the
roads** ([Laws](Laws.md#white-light)). It lights six tiles, so it comes onto a screen two seconds before they do. The
staves tap the road every two seconds, all together, and are heard before that
([Sound](Sound.md#from-past-the-edge-of-the-screen)). The robes are those of the Choir's crews (`WGCrewChoirHand`),
whose own loadouts have only a pistol. They walk with their eyes open, the only ones who do, and aren't envied for it.
They challenge before they strike ([News](News.md#the-challenge)).

A squad walks four and one, the one in front with the lantern. **They never run,** in a fight or after one. The hounds
do that. Anyone who can still walk can get away from them, for as long as there is somewhere to go.

**They fire together.** One volley every 4 seconds by the world's clock, all of them on the world on the same tick, and
not a shot between. The lantern dips a second before. Behind a stone when it dips, up when it has gone by: a crew that
has found the time of it can cross open ground in front of twenty of them.

- `WGVolleyComponent { Every: 4, Window: 0.25 }` on those with a gun, and a handler of `ShotAttemptedEvent` on it that
  refuses every shot outside the window. `MobAim` for them has bursts of one, `semiAutoInterval` 0.5 and `hitGap` 0, or
  the first to hit would make the rest miss.
- Always walking is one more case in `MobWalk` (`NPCSteeringSystem.Walk.cs`), for whoever has `WGNeverRunsComponent`.
- The gun is one of its own, `WGCathedralLongGun`, from `BaseWeaponSniper` with the wooden rifle's looks: one round at a
  time, 45 to somebody with no armour on. **Not `WeaponSniperMosin`,** which can be handed in for a bounty, and there
  would be 36 of them lying about. It sells for 50.

**What they hear twice.** A shot's noise goes into the count at the place it was fired, and one breath later at half its
size at the point across the world ([Laws](Laws.md#6-what-is-done-here-is-done-again)). They know no better and go
there. While the Organ Loft's blowers are stopped they aren't fooled.

### What a fight should come to

Worked through on the floor plans of all six chapels, with volleys, the lights gathering, parts that give one to a
stroke and have to be looked at first, the statues, and the dead getting up once. It is for a crew whose members each
land about 30 damage a second and step out of the way of a volley. Tune towards it.

| Who | 25 fighters | 50 | 90 |
|---|---|---|---|
| A crew of five or six, one chapel, nobody else about | Take it, four times in five | Driven off | Driven off |
| The same, and one other crew making a noise anywhere | Take it | Take it, four times in five | Three times in ten. The Belfry three times in four, the Loft and the Charnel House never |
| The same, and two others | Take it | Take it | Take it, nearly nine times in ten |
| A crew of ten going from one to the next all rising | Five of the six | Five | Three to five, with two or three of them down at a time |
| Six crews of five, one to each | All six, about 7 minutes after they land | The same | The same, and one crew in 30 is driven off |

- **The second and third lines are the whole design.** Against 50 or more a crew on its own is beaten, and stops being
  beaten when somebody else on the world is shooting at something else.
- **A weaker crew is one crew short.** Landing 20 a second instead of 30, five people alone take one chapel in six from
  25 fighters, and against 50 they need two or three other crews about where the table says one. The shape holds; the
  lines move down by one.
- **The fewest who can do it:** with no fighters left, one person alone breaks any chapel, at one part to a breath: 4
  minutes for the Belfry, a little over 7 for the Charnel House. In the Organ Loft it is far longer, since there the
  statues can't be watched from where the pipes are. Against 25 with two other crews about, four people nearly always
  manage, three about one time in three, and two or one never by fighting.
- **Having to look costs a crew nothing.** The result is the same at a quarter of a second, 2 s and 3 s, since somebody
  is always looking. It costs a lone visitor their eyes for half of the stroke, and that is what it is for. The statues
  cost a crew about one chapel in ten.
- With parts that broke as they were hit, a crew of ten cleared the world in eight minutes and six crews did it in one
  and a half. With squads that came as they arrived, ten people killed all 90 of them, five at a time.
- Sending no more than half or a third of them in one breath was tried too. It changes who wins by next to nothing and
  isn't worth a rule.
- On a quiet server one crew can kill all 24 in its first ten minutes. That is allowed. The statues are still there, and
  the parts still take as long.

### Hounds

What the Coda made of people's pets. They have the names those animals had: `WGRemadeRisenEvent` for an animal taken
this round gives its name to the next hound, and the rest come from a list ([Voices](Voices.md#names-in-the-kennel)).

- Four to a pack. They run without a sound and in step, and their feet land together.
- They stop on the stroke in mid-stride, all four.
- **A stranger is looked at, by all four, and that is all they do.** They never ask. Stand still for them with nothing in
  your hands and not bleeding, and in a quarter of a minute they go on. Walk about in front of them and they don't.
- **Say a hound's name within 10 tiles of it, aloud, and it stops,** sits, and looks at whoever said it for 10 s. Once
  for each hound for each visitor. The names are on their collars (examine, 8 tiles), the houndmaster calls them, and a
  crew may well know one.
- If the owner is there, it stays with them. It follows, it doesn't fight, and it can go home. It isn't well, and it
  isn't hostile.
- With the houndmaster stopped, they don't answer to anything and hunt alone.

### The watchers

The statues of the old station: inside the chapels' doors, in the nave's aisles, at the crypt stair. A kneeling figure in
plate armour, stone, or something with wings.

**They move only on the stroke.** While everyone alive on the world stands still, they stand up and walk: 4 tiles in the
four seconds, by the straightest way, toward the nearest visitor they can see within 10. Then they are stone again,
wherever that is, in whatever pose.

- **What it means:** the four seconds in which nobody else can hurt you are the four in which they come. One bell more
  and it is beside you. Next to someone as a stroke begins, it strikes once: 35 blunt, and a shove of 3 tiles.
- **It stops for eyes.** While a visitor [looks at it](Laws.md#what-nobody-saw) it doesn't move. Off the edge of the
  screen it does. Shut your eyes and you can't see that there is one there at all.
- Stone, it takes a quarter of any damage. On the stroke, all of it: 250. Only a visitor who moves on the stroke can
  hurt it then, and that is noticed.
- It can be pulled over (3 s, two people at once, with nothing in their hands) and then stays down for the rising. That
  is heard as a theft is. One alone finds out that it isn't fixed to the ground.
- **36:** two inside each chapel's door ([Floors](Floors.md#the-chapels)), six in the close round the church, two at its
  crypt stair, two inside the door onto its roof, eight in the passages of
  [the crypts](Crypts.md#below-it-is-the-other-way-round), where it is the only one you can hear and the one you can't
  see, and six in the nave's aisles. Those walk only while the Precentor fights, at every stroke there is in the nave.
  A chapel whose keeper is stopped keeps its watchers; the Belfry's keeper stops all of them, since there is no stroke
  to move on.
- Choir, returned and natives aren't looked at, and nobody who is locked in a cell. A penitent isn't either, unless there
  is a weapon in their hand.
- **Build.** `WGStrokeWatcherSystem`: four times a second while the stroke is held, each goes straight at whoever it
  picked as the bell was struck, or back to where it belongs. No Numob: it has one thing to do. They are
  `WGCathedralWatcher` as well, so a fallen anchor's Vigil still wakes some of them for good.

## The Precentor

A boss, in the church's choir. It has been conducting since before you came, and it never leaves the church.

You see it from behind: a tall figure in white, arms up. Walk round it and you still see it from behind. It never speaks
to you, only to the choir, and it doesn't stop on the stroke, because it is the one who gives it. When your part has the
tune it holds one open hand out behind it, toward you ([Sound](Sound.md#in-the-nave-they-look-at-you)).

**It has two hands, and each leads one side.** The left hand has the pews to the left of the aisle, the right hand the
pews to the right. There are two sides to a choir, and they take it in turns.

| Phase | Begins | What it does |
|---|---|---|
| Conducting | | Doesn't fight. The congregation sleeps. For anyone who runs in the nave, or is heard in it, it lowers the hand on that side, and those near enough to hear open their eyes and look |
| First verse | Attacked, the hymn stops, or it gets too loud in the nave: three shots, or a blast | "Again." One in six of those in the pews stand up, from both sides, and two thirds as many more at the end of each stroke. They move together: a third go for the nearest, the rest flank |
| Second verse | The first hand gives | That sleeve comes down empty. Everyone who is up from its side turns round, walks back to their seat through whatever is going on, and sits. "Again." The hand that is left does the work of two, three times as fast: in the nave the stroke comes every 24 s. On the four seconds of each, everyone there who isn't behind a column **or standing still** is thrown and gets 25 Drift |
| Last verse | The second hand gives | "From the beginning." The nave is as it was: everyone is back in their seat, whole, those you killed among them, and the first verse starts over with both sleeves empty. Then it turns round. There is nobody in the hood |

- **A hand gives as everything does here:** on the stroke, one at a stroke, once it has had 800 damage and somebody has
  looked at the Precentor for two of the four seconds ([Chapels](Chapels.md)). Until then nothing shows, and what it
  gets over 800 is lost. If nobody looks it has both hands again, and always did. Which hand you hit depends on which
  side of it you stand.
- **So nobody is quick.** It takes two minutes from the first shot, whether five people came or ten.
- **What it looks like.** On each stroke all of them stop where they are, arms out, a foot off the ground, some of them
  a tile from your face. You have to look past them, at its hands. In the aisles the statues walk on that stroke too,
  and in the second verse they get three times as many.
- **It teaches what it fights with.** A crew that has learnt on the road to stand still for the bell can stand up to the
  second verse with no cover at all.
- **Each hand takes its voices with it.** With one gone, half of the song stops: the two parts that sat on that side.
  With both gone nobody sings. The last verse is fought in silence.
- **There are two ends to the last verse.** The robe gives as the hands did: 800, on the stroke. Or this. Nobody is
  singing, but [the heads still turn](Sound.md#in-the-nave-they-look-at-you), at the same moments as ever, to whoever
  has the next part. When they turn to you, hum. All who are up let their arms fall, go back and sit down. The rest come
  in under you, and they sing the last chord, the one that is always left to the bell. While it lasts the nave has the
  light it has [as it is sung](Sight.md), warm to the corners, and everyone sees it with their eyes open. On the next
  stroke the robe falls by itself. Nobody says any of this. But whoever has stood in the nave for one breath has been
  asked for exactly this.
- **What humming costs:** 25 Drift, and the next one has your name. It is made under the ground out of the oldest name
  in the pews, unless somebody else gave the last beat. When the world comes up again you can go and look. It is
  conducting, from behind, and examining it tells you who it is.
- Its robe is empty all the way down. What is left on the floor is a robe, a key, and a baton made from a ship's aerial.

Dead: the hymn stops, the congregation fights as a crowd with no plan, and it drops the Reliquary's key. There is
another one there the next time the world rises.

### What it should come to

Worked through on the church's own plan, with the piers for cover, squads coming up the nave on the bell, and the same
people as [in the chapels](#what-a-fight-should-come-to). Tune towards it.

| Who | 25 fighters | 50 | 90 |
|---|---|---|---|
| Five people, 30 to 50 in the pews, nobody else about | Four times in five | Half | One in five |
| The same, and two other crews making a noise elsewhere | | Four in five | More than half |
| Five people, 70 in the pews | Three in five | One in eight | Never |
| Five people, 100 in the pews | One in thirty | Never | Never |
| Ten people, 50 in the pews | Always | Five in six | Half |
| Ten people, 100 in the pews | | Two in three | One in three |

- **The pews decide it.** That is what they are for, and it is why somebody should go through the nave with [the
  icon](Procession.md), or carry bodies out of it, before anybody shoots. With no fighters left on the world and ten
  people in the pews, one person can do it alone. With 20 or 30 it takes two, and with 50 it takes three.
- **Humming is worth most to the fewest.** With 50 in the pews, three people against 25 fighters get to the end one time
  in four by shooting, and nearly one in two if one of them hums. Four people against 50 fighters: one in seven, and one
  in three. For five or more it makes next to no difference, but for what they see.
- It is for people who land about 30 damage a second. At 20 it comes down by a line and more: one time in three against
  25 fighters, and next to never against 50.
- With damage alone to stop it, 1,200 of it and a phase at each third, five people were through all three verses in 26
  seconds, and the second lasted eleven.

### How it is built

Phases are the numob's `MobPattern` component, in YAML, as Carcinoma's apex and defenders use it
(`Resources/Prototypes/_WG/Carcinoma/apex.yml`, `Resources/Prototypes/_WG/Numob/patterns.yml`):

- A list of phases, the last one that matches wins, and it never goes back within a fight. Each has conditions
  (`healthAtMost`, `after`, `inHazard`, `signal`), a `speed`, and `steps`.
- A step picks one of its `actions` by weight, after a `windup` with a `telegraph` and `sound`, then waits its
  `recovery`. The second verse's stroke is a step: 4 s of windup, 20 s of recovery, begun on a third of the breath so
  that every third one is the world's own. The telegraph is the light in the nave going down, as it does outside.
- **All three phases go by `signal`,** none by health: `verse`, `second`, `last`. `CathedralPrecentorSystem` raises
  `MobPatternSignalEvent` on it.
- **The hands.** `WGPrecentorComponent { Left, Right, Robe }`, each a `WGPartState` and the damage it has had. The same
  system handles `BeforeDamageChangedEvent` on it: cancels it, and adds it to the hand on the side `Origin` is on, half
  to each if there is none. So it has no health of its own for a gun to find. Whose eyes are on it is counted as for a
  chapel's parts, by `WGCathedralChapelSystem`.
- **Its back.** The sprite has one direction and `noRot: true`, so it is drawn for the viewer's screen and not for the
  way it faces. A sleeve each side, up or hanging, is a layer. The last verse swaps the state.
- **The nave's own stroke.** Nobody on the server asks `Held(now)` for itself. They ask
  `WGCathedralStrokeSystem.HeldAt(coordinates)`, which is the world's stroke, but in the nave and choir during the
  second verse also the last 4 s of each third of a breath. Beadles, congregation, statues and hands all go by it.
- With no contact for `resetAfter` (20 s) the pattern starts over. Set it to 10 minutes, or hiding behind a column
  resets the fight. Starting over gives it both hands back.
- Raising the congregation is an action with an event of its own. The number is worked out as each verse begins:
  `Min(Ceiling(sitting / 6f), 20)`, then two thirds of that at each stroke, 30 awake at most.

## Dissenters

Pilgrims who want to leave. One in each crypt passage, behind a loose panel, and one on the roads who hums out of tune.

- `WGStranger` with a dialogue (`WGStrangerDialoguePrototype`), started by the visitor or by them if someone unhunted
  comes within 3 tiles.
- They will hide up to 4 people in their cell (nobody searches it), tell one of: the way through the passage, the torn
  chapel's place, or which cell a prisoner is in.
- Ask one to come along: they follow (`MobCommand.Follow`), walking when you walk. Home alive (any station's grid that
  isn't the world), they pay 40,000 to the crew who brought them and tell you **one true thing**: when it rises next to
  within 5 minutes, or the spot if the Chapter House chose it, or the feast.
- They are cowards, not traitors. None of them ever turns you in.
- A beadle who sees one within 8 tiles calls out and comes for them, at a walk, for 12 s. One he reaches is taken back:
  they shut their eyes and go home. 20 s after the first call there may be another.
- **They have opened their eyes and can't get them shut again.** So they see the world as it is and nobody else they
  know does. They walk a little out of step, they say "I", and at the bell they stop because they are afraid to go on.
- Where they live the song doesn't carry ([Laws](Laws.md#where-the-song-doesnt-carry)), and their marks show the way
  there to those who look at the ground ([Sight](Sight.md#marks)).
- **Someone set free by the exchange** ([Strange](Strange.md#the-exchange)) is one of these in every way that matters.
  So is a pilgrim who has been played [their own recorder](Crypts.md#what-they-are-for). Two of the six passages'
  dissenters know which shelf one of those stands on.
- They live where they do to be near the shelves. They come down to listen.

## Tests

- `WGCathedralGarrisonTest` (unit): sizes across 0 to 200 players and all fills; sharing out squads puts all of them on
  one loud place and a sixth on each of six.
- `CathedralSquadTest`: a chapel's squad is at its door as the hand rests there, gone for the two breaths after, and
  back before the third, in three turns running; a shot calls it off its walk; three squads sent to one shot stand 11
  tiles off it until the stroke ends and go in on the same tick; none of them ever moves faster than a walk; all their
  shots in a minute fall in 15 windows.
- `WGCathedralTimetableTest` (unit, 100 seeds): every line ends where it began and is never off the planned cells;
  `Where` has no jump in it but the edge's, and doesn't move on the stroke; a file's round is one turn to the second,
  293 s of it walking; at every spot on a road at least 2.5 pass in a breath, and it is never empty for two fifths of a
  turn or for 90 s at once; one of the 24 that are kept goes by each landing field's stretch of road in any two breaths;
  two lines that meet, meet each turn at the same second.
- `CathedralTimetableTest`: one visitor by a road sees the same line pass 432 s apart, within half a second; killed, it
  doesn't come; pushed 5 tiles off it wakes, and is back in its place a turn later; a body is never made or put away
  within 14 tiles of anyone; walking a kept line past a beadle, nothing rises; a ship set down on the road is walked
  round and nobody is late at the church.
- `CathedralPeopleTest`: a file goes over the edge and all of it comes in opposite, in order; a lamp put out is lit
  again; a body on the road ends on a bier, straight, head to the church; every job in `expectedJobs` runs to its end;
  held on the stroke, none of them loses its job.
- `CathedralBedTest`: a sleeper alone on a road is in a village bed after the second stroke with everything they had in
  the room; with somebody looking they are where they were; one who is down, buckled or aboard a hull is left alone; an
  SSD player who comes back can open the door.
- `CathedralKeeperTest`: held for 5 s they let go; another is there when the hand next rests over it and not before; the
  seventh time nobody is.
- `CathedralWatcherTest`: it moves on the stroke and at no other time, not while it is looked at, and never with the
  ringer stopped; it strikes once beside someone.
- `CathedralHoundTest`: its name stops it once; its owner keeps it.
- `CathedralPrecentorTest`: any amount of damage in one breath takes one hand, on the stroke, and none if nobody is
  looking; damage from the left of it goes to the left hand; those up from that side sit and don't fight; standing still
  on the nave's stroke spares you; five from the pews stand up with 30 sitting and 17 with 100; a hum on your part in
  the last verse ends it at the next stroke, and the next one has that name.
- `CathedralLoadTest` ([Plan](Plan.md)).
