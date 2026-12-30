# Faces

The world remembers who hurt it. Step 15 of [Plan](Plan.md).

**Decided:** it learns your face. Portraits hang in every chapel the next time it rises.

## What players meet

You burnt a chapel, and left with a relic. The next time it rises there is a painting of you inside the door of each
chapel, with candles under it, and the beadles on the road look twice at everyone about your height.

It is a kind picture. It is how they will have you when you come back. There is a hook beside it for your coat.

## The tally

`WGCathedralFacesSystem`, on the gate, by character (mind and name):

| What | Points |
|---|---|
| A pilgrim killed | 5 |
| A beadle, hound or risen killed | 1 |
| A chapel broken | 25 |
| A prisoner freed | 15 |
| A pew emptied by procession | 2 |
| The Precentor, shot down. A hum costs nothing | 30 |
| Keystone lifted | 40 |
| A relic taken off the world | 10 |

What somebody dies of names nobody: they bleed, or the bell takes them. `WGLastBlowSystem` keeps who hurt each of them
last, with a gun as whoever holds it, and that is whose doing the death is.

As the world starts Tolling, the three highest with 20 or more are **known faces**. All tallies halve then, so a face
fades in two or three rises. Those who have joined the Choir are dropped.

## The portraits

- `WGCathedralPortrait`, one on each side of a chapel's door and one in the Toll porch: 13 in all, three faces in turn.
- **What it shows.** The character's own look as they were last seen on the world, without gear, in a frame, in violet
  tones. Crew Setup already sends a face this way: `WGCrewPortrait` (name, species, sex, appearance, `BodyRig` code) is
  serializable, and its `LeaderPortrait` control (`Content.Client/_WG/RoundSetup/WGRoundSetupWindow.Identity.cs`) builds
  a profile from it, spawns a client-side dummy with `LobbyUIController.LoadProfileEntity` and draws it in a
  `BodyRigSpriteView`. Custom bodies come with it. The portrait's component networks one `WGCrewPortrait` with the name
  left empty, plus the worn head and mask as prototype IDs.
- The picture opens in a window on use, as a photograph does. In the frame on the wall it is one of six painted
  silhouettes: a live character on 13 walls isn't worth its cost.
- For a copy of a body on the server, `SharedHumanoidAppearanceSystem.CloneAppearance` copies the custom body too.
- Masked on the day, masked in the portrait: "A face behind a gas mask". Then it doesn't help the beadles either.
- With your eyes shut the frame has a window in it, and the person is standing outside, waving.
- Examine gives the name if the world ever heard it (they spoke on it, or a pilgrim was near when someone said it), else
  "Nobody here knows the name."
- **Take it down** (3 s, empty hand): that chapel's people don't know the face. Burn or cut it, the same. All 13 gone,
  the face is forgotten.
- A visitor may take a portrait home. It is an item 2 by 2 that hangs on a wall. Players will want these.

## What a known face means

- Suspicion never below 40 where a portrait of them hangs within 60 tiles ([News](News.md)).
- Hood and robe hold it at 40: they look, they challenge, they don't attack.
- The Font clears it for its ten minutes.
- Beadles use the name if they have it: "Stand, { $name }. Who walks?" It isn't the answer they want. Prisoners with a
  known face are held in the end cell, the one with the drain.

## Edge cases

- **Consent and content:** a portrait shows only what the character creator allows, no nudity: draw underwear as the
  character has it, body cropped at the shoulders.
- **Left the round or in cryo:** the portrait stays, the next highest fills no gap.
- **Same person, new character:** a new name is a new face.

## Tests

- `WGCathedralMemoryTest` (unit): the worst three are known, and nobody for a scuffle.
- `CathedralMemoryTest.ItKnowsAFace`: somebody who hurt it enough has five portraits hung, no two on one tile, and
  isn't a stranger within sight of one until the last is taken down. A name that was heard is on the plate. The end
  cell is theirs.
- On a real client: look at portraits of a human, a synthetic, a taur and a custom body.
