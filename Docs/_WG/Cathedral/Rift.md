# The rift

The way in and out while the world is under. Step 2 of [Plan](Plan.md).

## What players meet

The deepest part of the Coda, where nothing agrees with anything: two clocks on one bulkhead, a name on the radar that
reads differently from the next seat. Then, for no reason, it clears. The static goes. The clocks match. Whoever was
talking to you from inside the wall has stopped. That is how you know you are near it.

One rift. A ship that holds inside it for three seconds is carried to the pocket, where the world hangs in front of a
pale star. If nobody of the Choir is flying, the rift does nothing and the crew is told, now and then: "It doesn't know
the hand on your helm."

**Decided:**

- It is there from the start of the round, deep in the Coda.
- Only a ship with a Choir member at the helm may go in. Any ship may leave.

## Placing it

`WGCathedralWorldSystem.PlaceGate(EntityUid map)`, called from `Update` once for each sector map that has a
`WGLatticeFieldComponent` and whose Rests have settled (`WGRestSystem.Settled(map)`).

- Distance from the centre 100 to 118 km, any bearing.
- At least 20 km from every Rest (`RestsOn(map)`), as they keep from each other, and 5 km from any grid. This is
  `WGRestSystem.Clear`; make it `internal` with the distances as arguments rather than copying it.
- 60 tries, then the best of them with a warning in the log. There is always a gate in a round with a Lattice.

Spawn `WGCathedralGate` there: no sprite, `CleanupImmune`, `WGCathedralWorld`. Then `_rests.OpenRift(at, gate, back:
false)`, with the rift's `Toll` set to null and its colour to `#C9A15A`, so that on a scanner it is not one of the
violet ones.

`WGCathedralPrototype` (exists) gains the placement numbers. They are read from there, not written in code.

### It is quiet round the gate

Within 2 km of it everything agrees ([Laws](Laws.md#what-is-wrong-with-it)):

- Readouts and names on the radar aren't garbled, the scope has no snow on it, and Drift's hallucinations don't come.
  `WGCathedralWorldSystem.Agrees` is asked, as on the ground, and `WGDriftComponent.Quiet` tells the client
  ([Sight](Sight.md#the-build)).
- **Drift itself rises as it does anywhere that deep.** It only stops showing, on the gauge as well. A crew that takes
  the clear water for safety and waits there will feel wonderful until they are asked a question.
- **The word comes out whole there** ([Laws](Laws.md#the-word)), for the only time off the world, and nobody answers to
  it. A crew will take a while to notice what they have just said.
- The rift holds the Fermata, one chord that never resolves. In the pocket it does.

## Changes to the Rests module

All in `_WG`, so no markers. Each is small:

1. `WGRiftComponent.Kind` (`ProtoId<WGPocketPrototype>?`). `Exit` passes it: `EnsurePocket(rift.Rest, rift.Kind)`.
   **Without this the gate's pocket is a random one**, because `EnsurePocket` picks a kind for a Rest it doesn't know.
2. `WGPocketPrototype.MinWrecks` and `MaxWrecks` (3 and 5, today's numbers). The Cathedral's are 0: no salvage there.
3. Two events, raised on the rift by `PullThrough`:

```csharp
/// Raised on a rift as a ship has held in it long enough; a handler may turn her away and say why.
[ByRefEvent]
public record struct WGRiftAttemptEvent(EntityUid Ship, HashSet<EntityUid> Group, bool Cancelled, LocId? Reason);

/// Raised on a rift once a ship is on her way.
[ByRefEvent]
public readonly record struct WGRiftCarriedEvent(EntityUid Ship, HashSet<EntityUid> Group);
```

   The attempt goes before the toll is looked for. `Refuse` takes the reason, default `wg-rift-wants`, and keeps its 20
   second quiet.
4. `Tint` takes a colour as well as a kind.

## Who is at the helm

`WGCathedralWorldSystem.ChoirAtHelm(HashSet<EntityUid> group)`, over the ship and everything docked to her:

For each `ShuttleConsoleComponent` on a grid of the group, each of its `SubscribedPilots`: alive, and either with
`WGChoirMemberComponent`, or an NPC in faction `WGChoir`. An NPC pilot is on that list like a player:
`WGPilotDutySystem` takes the helm through `_console.AddPilot`.

| Case | Answer |
|---|---|
| Choir player flying a stolen navy ship | In |
| A crew holding a Choir pilot at gunpoint | In. This is the way in for a bold crew |
| Choir player aboard but not flying | Out |
| A Choir hull flown by anyone else | Out |
| A ship docked to a Choir ship | In with her. `PullThrough` already carries the group |
| Choir member at the helm, dead or unconscious | Out. They must be flying |
| Pilot lets go in the last second | Out. It is asked when the dwell is up, not when it starts |
| AI core or drone pilot | Out |

## Leaving

The way back is `OpenRift(..., back: true)`, made by `EnsurePocket`. It asks nothing of anyone. Ships come out 300 to
450 m from the gate, over 100 km from home, where no jump drive works.

- `OnPocketFtlAttempt` already keeps drives dead in the pocket.
- While the world is up its pocket still stands. A ship that leaves orbit then always comes out in the sector, next to
  the sector body, and has no need of the rift ([Rising](Rising.md)). So while it is up the rift lets Choir ships into
  the pocket, and from there into orbit; the way out is the sector.
- A crew with no ship: the torn chapel ([Rooms](Rooms.md)).

## The harbour

A Choir ship coming in ties up at the top of the [steeple](Steeple.md#the-way-in-and-the-way-out), in the world's orbit,
and her crew walk down into the church. The door there keeps the rift's own rule: inward for a member's hand, outward
for anyone.

## Tempo

`Dwell` stays 3 s. `Grace` stays 45 s. A Choir raider can be home and gone again in under a minute, which is wanted.

## Edge cases

- **The rift is guarded by the band itself.** Hunters who camp outside sit in the worst of the Coda: Drift to 100, no
  drives, the hazards. That is enough. Don't add defences.
- **Admins and tests** pass `force: true`, which skips the helm.
- **A Choir member is freed of the song mid-pull:** the jump goes on. They're in the pocket and can leave.
- **Round with no Choir players:** the Choir's NPC ships still use it. Nobody else gets in until the first rise.
- **`KeepHome`** puts the rift back if a grid drags it. The gate is pinned the same way (`ForceParentSystem`).

## Tests

`CathedralRiftTest`:

- `QuietRoundTheGate`: no garbling, no hallucinations and no stumbling over the word within 2 km, and Drift still
  climbs.
- `GateIsPlaced`: one per Lattice sector, in range, clear of Rests; 200 seeds of the pure placement in a unit test.
- `OnlyTheChoirGoIn`: the table above, row by row, by calling `PullThrough` on a small hull with one console. One case
  per row, one map.
- `AnyoneLeaves`: the same hull with no Choir aboard goes out by the pocket's rift.
- `PocketIsTheCathedral`: the pocket behind the gate is `WGPocketCathedral` whichever way it is first opened.
- `WGRestTest` still passes: ordinary rifts ask their toll and roll their kinds.
