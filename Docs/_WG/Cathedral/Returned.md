# The dead who come back

Step 8 of [Plan](Plan.md).

**Decided:** dead players can come back as pilgrims or as the Choir's, if they choose. Nobody can tell which pilgrim is
a player.

## What players meet

A ghost gets one message: "The Cathedral has room for you." If they want it, they wake on a bench in a robe with a new
name. It is a fine evening. There is barley on both sides of the road, and people with kind faces, and one of them moves
up to make room. They see it as it is sung, and will unless they open their eyes ([Sight](Sight.md)).

Nobody on the world gives them a second look, and no visitor knows which of the people walking past is a person.

## Who and when

- A ghost whose character died this round at least 10 minutes ago, whatever they died of. Not someone who used cryo, not
  an observer who never spawned.
- While the world is Up, and while it is under: under it is a quiet life among the Choir, with the rift.
- One body in the world at a time for each player. If that one dies too, 10 minutes again.
- **It doesn't touch the respawn timer.** They can still respawn at a station when that is due
  (`RespawnSystem.GetRespawnTime`); this fills the wait.

| | A pilgrim | One of the Choir |
|---|---|---|
| Places | One for each 10 players online, 3 to 16 | What the cap leaves (`WGChoirSystem.Cap` less `Members`) |
| Body | A random human-sized species, robe, hood, candle | The same, with a Choir hand's kit |
| Side | Their own | The Choir's, with the briefing and the role |
| May leave | Yes, with a crew, or by the torn chapel | Yes |
| Dies | Dead | Gets up |

Their old body stays where it is. If it's revived, they are asked, however often they have come back since, and can go
back to it. Whoever has found a life at a station by then isn't asked.

## The build

`WGCathedralReturnedSystem`:

- **Asking.** On the ghost's own screen a button in the ghost menu, "Return at the Cathedral", grey with the time left
  on it until they may. One chat line when it becomes possible, once a death. Never a popup that covers the screen.
  Opens a `WolfmedChoiceEui`-style window with two choices and what each means.
- **Making them.** `StationSpawningSystem.SpawnPlayerMob` with a random profile of that species: name from the pilgrims'
  name list, no job, no traits, no loadout. **Not their own profile:** their look would give them away, and their gear
  and bank are not to be used here. New mind (`CreateMind`, `TransferTo`); the old mind stays with the old body.
- **`WGCathedralReturnedComponent { User, As, Was }`.** `OnWorld` systems put them in `ReturnedHere`, not
  `Visitors`.
- **Bank and cards:** no ID, no bank account. `TryBankWithdraw` and `TryBankDeposit` both refuse a body without
  `BankAccountComponent`. `SpawnPlayerMob` adds one only with a job that has a role loadout, so pass no job.
  `TryGetBalance(EntityUid)` doesn't look for the component and answers with the player's selected character, so a
  console may show a balance. It can't be spent.

### So nobody can tell

What gives a player away, and what is done:

| Tell | What is done |
|---|---|
| SSD marker | All pilgrims lack `SSDIndicator` |
| "They are catatonic" on examine | `MindContainer.ShowExamineInfo = false` on both |
| Typing bubble | `TypingIndicator` off for the returned, and every NPC pilgrim shows none |
| Status icons, crew HUD, medical HUD | The same set for both. No job icon |
| Name | Both from one list, and both "a pilgrim" until they speak |
| Nobody else says anything clever | **NPC pilgrims murmur what this round's dead really said** (below) |
| Movement | NPCs already pause, look round and kneel. Tell players in the briefing: walk with them. "Fall in" on their action bar gives their legs to the nearest file, or to a line of [the timetable](People.md#the-timetable) nobody walks any more, until they press a key. Held up on the way, they walk up to 1.4 times as fast until they are back in their place |
| **They don't come round again** | Whoever walks the roads passes the same lamp every seven minutes. A returned player doesn't, unless they have fallen in. Left as it is: those who keep to a place, dissenters and anyone who has been disturbed don't either, so it is a reason to look twice and no more |
| **Missing the stroke** | "Keep time," a toggle on their action bar, on from the start: it holds them still for the four seconds and puts their steps on the beat, as an NPC's are. It is theirs to switch off, and somebody who watches the road on the bell will see who has |
| **Not saying "Here"** | Said for them, with the others, while "Keep time" is on ([Laws](Laws.md#the-word)). Their hood turns too, as it does in the nave. They get a line of small text: "You said it with the others." |
| Eyes | Shut, as every pilgrim's. If they open them, two points of light show in the hood, as in anyone's |
| Not answering a call | NPC pilgrims fail to answer one time in ten |
| Ghosts and admins | They can see. Ghost chat already spoils more than this |

### Murmurs

**Decided:** NPC pilgrims murmur lines this round's dead really said.

- Every 20 to 60 s one line is picked for the whole world, and one awake pilgrim near each visitor says it, all in the
  same second ([Laws](Laws.md#one-line-at-a-time)). It comes from `_lines` in `WGCathedralSystem.Dead.cs`, by
  `MobBarkSystem` or a plain whisper, never one spoken by someone within 10 tiles.
- Skipped: whispers, lines over 90 characters, lines with a name of anyone alive in them, lines that failed the chat
  filter.
- Three in ten; the rest come from `people.ftl`.

## What they are told

One window as they wake, and the guidebook. A pilgrim's:

> You died. The Cathedral kept a place for you, and here you are nobody.
> Walk with the others and no one will look at you. Help whom you like, or no one.
> You may leave with a crew if they will take you.
> When the bell goes, stand still.

Rules that go with it, in the role's rules text: you don't remember how you died or who did it, and you don't take part
in your old quarrels.

## Something to do

Walking round in a robe is good for a quarter of an hour. What else there is:

- **Take a post.** A keeper's place that stands empty can be taken by any returned pilgrim
  ([People](People.md#the-keepers)): hold the rope, work the bellows, walk the pens, carry the
  [Chandler's](Steeple.md#the-chandler) pole. The world goes on because of them, or doesn't. No NPC comes while they
  have it, and one who was already on the way turns back. Nobody checks whether it is done well.
- **Ring it, or don't.** One who has the ringer's post decides whether the runner was heard.
- **Say the calls** to visitors, and see who answers.
- **Lead a file.** At the head of a procession for two minutes it is theirs, and goes where they walk, along any road or
  lane. When they let it go it stands where it is until its own place in the turn comes by, and falls in.
- **Open your eyes,** go to the cell behind the panel, and see who is there.
- Lamps, shoes, letters, bread.

## Antagonism

A pilgrim is no antagonist. They may lie, hide people, lead people wrong and run to the Belfry. They may not kill
without a reason, like anyone. A pilgrim who joins the Choir becomes one, by the usual offer.

## Edge cases

- **They leave the world:** the robe is only a robe; suspicion rules end; they are an ordinary traveller with nothing.
- **A visitor attacks pilgrims at random to find players:** each one is 5 points on their face and 100 suspicion. Being
  a player gives no message of any kind.
- **The world sinks:** they stay with it, and live under until it rises.
- **SSD for 10 minutes:** the body becomes an NPC pilgrim. A brain can be added to a body that had a mind: zombies
  (`ZombieSystem.Transform.cs`) and `WGParasiteAISystem.AddHtn` do it. Ensure `HTNComponent`, set `RootTask` and
  `NPCBlackboard.Owner`, ensure `NumobComponent` with the pilgrims' family and `MobRulesComponent`, then `_npc.WakeNPC`.
  Remove `MouseRotatorComponent` and `NoRotateOnMoveComponent`, or its facing stays pinned.
- **Rejoining player:** the mind is still in the pilgrim's body.
- **A Choir place is full:** the choice shows as full, not hidden.

## Tests

- `CathedralReturnedTest`:
  - `AGhostReturns`: after 10 minutes and not before; new body, new mind, old body untouched; the respawn time is
    unchanged.
  - `RevivedAndAsked`.
  - `NoTells`: for a returned pilgrim and an NPC one, examine text, component list (the tells above) and name style are
    the same.
  - `KeepsTime`: with the toggle on, still for the four seconds, and "Here" with the rest; off, neither.
  - `TakesAPost`: at the bellows the law holds, and stops when they walk away.
  - `PlacesRunOut`.
  - `MurmursAreClean`: whispers and living names never come out.

## Open

- Should a returned pilgrim be able to look their old crew in the face and say who they were? Proposed: no, as above.
