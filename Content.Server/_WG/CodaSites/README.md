# CodaSites

Seven small places, and an echo of Central that goes by another name each round (Afterimage, The Hollow Hour...), far out in the Lattice's Coda (95 to 130 km). `WGCodaSiteSystem` places each one at round start
on every Lattice map, on a random bearing in the last band and clear of other grids (`wgCodaSite` prototypes in
`Resources/Prototypes/_WG/CodaSites/sites.yml`; admins: `wgcodasite place|where`). `Docs/_WG/CodaSites/DESIGN.md` has
the design and the decisions taken.

**Mercy.**
- **The Lighthouse**'s lamp sweeps a beam round the tower and blinks on radar up to 40 km off. Its keeper gives each
  visitor, once a round, a flare and a warm cup that calms 25 Drift. It shelters (a station anchor, `WGLatticeShelter`, no hazards) and calls "safe harbour" on common
  every ten minutes. Its keeper, in the Divine Archer garb and an Antique Short Cloak, keeps a round from tea to
  logbook to dock to lamp to anchor to lanterns to beds, sometimes asks after a dead player by name, and stands over
  anyone who wakes aboard.
- **The Last Anchor** can be fed power cells (a minute each) or exotic matter (three) to hold longer, or to catch
  again while failing. It holds for three minutes and fails for one by cutting its own power, and its lights go out with
  it. While it fails, players within 2 km take Drift.
- **The Hospice** is the planetside hospital, sealed against space with reinforced walls round its edge and a docking airlock on each side, its beds made
  into cots. An attendant speaks to each healed patient, who is marked and followed by whispers for a while. Its cots heal whoever lies on one, fully, for 25 Drift, and the third visit brings the Choir's song.

**Fear.**
- **The Orchard's vines** creep towards anyone near and snare anyone who stands still among them for four seconds; cutting one drops its hanged bodies as Remade.
- **The Graveyard Field's rocks** carry the round's dead (`WGCodaSiteSystem.DeadThisRound`); breaking a named one
  gives the nearest player its Drift, while tending one calms 10 Drift, once per grave.
- **The Waiting Room's board** calls a number every three minutes, spiking that player's Drift, until it's broken.
- **The Broadcast Tower** records the Common channel (never secure channels) and words spoken aloud at its mast, and
  replays them twenty minutes late as if on Common, with a speaker's name swapped and the numbers changed, until its
  mast is broken. Only players in the Coda's hazard bands receive the replays.

**People.** The keeper, the Hospice's two attendants (Sister Maren and Orderly Tobin) and the Echo's figures each carry a
`WGCodaRoutine` (`WGCodaSiteSystem.Routine.cs`): a round of stops kept in order, each beside a piece of furniture, at
their own post or a few steps off it, with something they are seen doing there and something to say. They only move
while a player is within 28 tiles.
- **Talk:** lines for each stop, a greeting by name for each new visitor, a word for the wounded, names from this
  round, exchanges between the two attendants, and answers by topic to what visitors say aloud near the keeper and the
  attendants. Every line and every topic's words are in `codasites.ftl`; a prefix's lines are numbered from 1 and found
  by the system, so adding one needs no code.
- **Conversation:** whoever is nearest answers what a visitor says within four tiles. In order: someone from this
  round named in it, a yes or no to a question it just asked, the topic whose words and phrases fit best (73 for the
  keeper, from the tea to who raised the Lattice), "why?" or "go on" for more of the last topic, and otherwise a vague
  word if it was the one spoken to. Each visitor hears a topic's lines in order, so asking again goes further, and it
  stops its round to talk. Only the living count: ghosts and admin observers are never greeted, answered, named or
  woken for.
- **Where they may go:** they walk tile to tile over floor with floor on all four sides and nothing solid on it, and
  through inside doors that open to a push. Never a hull-edge tile, lattice, a docking airlock or a bolted door.
- **Never in a wall, never in space:** anyone mapped or spawned on a blocked tile is moved to the nearest clear floor
  (the Echo's figures, the attendants, the Waiting Room's figure and the keeper over a sleeper are all placed that way).
  Anyone off their grid or over space, dragged or thrown, is put back at the last stop they reached, as is anyone who
  can't find a way three stops running.
- **The Echo's figures** come in twelve trades (`WGEchoFigure*`: dockmaster, clerk, teller, shopper, barkeep, cook,
  medic, engineer, officer, janitor, traveller, announcer), each dressed for it and stood where a machine it would have
  used was stripped out (`posts`), facing where it was. They don't turn to visitors.
- The keeper's and the attendants' clothes can't be taken off them; the Echo's crumble like everything else aboard.

Every site's grid music is silence (`WGCodaSilence`), so no fallback music plays aboard. Shared stone, glass, light and clutter (`shared.yml`, `tiles.yml`) and what keeps a site standing (`WGCodaGridSystem`:
self-power, air that never drains, a hull that heals) are here too. The maps are built by `its generator (sites.py, kept outside the repo)`, with art from `its generator (draw_art.py, kept outside the repo)`, and tested by
`CodaSitesTest`.

<!-- WOLFGATE-GENERATED START -->
<!-- Generated by python Tools/_WG/Ci/modules.py --write. Don't edit by hand. -->

## Files

### Server

- [`Content.Server/_WG/CodaSites/WGCodaGridComponents.cs`](WGCodaGridComponents.cs)
- [`Content.Server/_WG/CodaSites/WGCodaGridSystem.cs`](WGCodaGridSystem.cs)
- [`Content.Server/_WG/CodaSites/WGCodaRoutineComponent.cs`](WGCodaRoutineComponent.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteCommand.cs`](WGCodaSiteCommand.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteComponents.cs`](WGCodaSiteComponents.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteSystem.cs`](WGCodaSiteSystem.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteSystem.Echo.cs`](WGCodaSiteSystem.Echo.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteSystem.Fear.cs`](WGCodaSiteSystem.Fear.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteSystem.Refine.cs`](WGCodaSiteSystem.Refine.cs)
- [`Content.Server/_WG/CodaSites/WGCodaSiteSystem.Routine.cs`](WGCodaSiteSystem.Routine.cs)

### Shared

- [`Content.Shared/_WG/CodaSites/WGCodaSitePrototype.cs`](../../../Content.Shared/_WG/CodaSites/WGCodaSitePrototype.cs)

### Integration tests

- [`Content.IntegrationTests/Tests/_WG/CodaSites/CodaSitesTest.cs`](../../../Content.IntegrationTests/Tests/_WG/CodaSites/CodaSitesTest.cs)

### Prototypes

- [`Resources/Prototypes/_WG/CodaSites/entities.yml`](../../../Resources/Prototypes/_WG/CodaSites/entities.yml)
- [`Resources/Prototypes/_WG/CodaSites/shared.yml`](../../../Resources/Prototypes/_WG/CodaSites/shared.yml)
- [`Resources/Prototypes/_WG/CodaSites/sites.yml`](../../../Resources/Prototypes/_WG/CodaSites/sites.yml)
- [`Resources/Prototypes/_WG/CodaSites/tiles.yml`](../../../Resources/Prototypes/_WG/CodaSites/tiles.yml)

### Localization

- [`Resources/Locale/en-US/_WG/CodaSites/codasites.ftl`](../../../Resources/Locale/en-US/_WG/CodaSites/codasites.ftl)

### Textures

- [`Resources/Textures/_WG/CodaSites/Decor/bones.rsi/`](../../../Resources/Textures/_WG/CodaSites/Decor/bones.rsi/)
- [`Resources/Textures/_WG/CodaSites/Decor/hanging.rsi/`](../../../Resources/Textures/_WG/CodaSites/Decor/hanging.rsi/)
- [`Resources/Textures/_WG/CodaSites/Lighting/brazier.rsi/`](../../../Resources/Textures/_WG/CodaSites/Lighting/brazier.rsi/)
- [`Resources/Textures/_WG/CodaSites/Lighting/candle.rsi/`](../../../Resources/Textures/_WG/CodaSites/Lighting/candle.rsi/)
- [`Resources/Textures/_WG/CodaSites/Lighting/candle_stand.rsi/`](../../../Resources/Textures/_WG/CodaSites/Lighting/candle_stand.rsi/)
- [`Resources/Textures/_WG/CodaSites/Lighting/lantern_post.rsi/`](../../../Resources/Textures/_WG/CodaSites/Lighting/lantern_post.rsi/)
- [`Resources/Textures/_WG/CodaSites/Lighting/wall_torch.rsi/`](../../../Resources/Textures/_WG/CodaSites/Lighting/wall_torch.rsi/)
- [`Resources/Textures/_WG/CodaSites/Structures/stained_glass.rsi/`](../../../Resources/Textures/_WG/CodaSites/Structures/stained_glass.rsi/)
- [`Resources/Textures/_WG/CodaSites/ticket_dispenser.rsi/`](../../../Resources/Textures/_WG/CodaSites/ticket_dispenser.rsi/)
- [`Resources/Textures/_WG/CodaSites/Tiles/attributions.yml`](../../../Resources/Textures/_WG/CodaSites/Tiles/attributions.yml)
- [`Resources/Textures/_WG/CodaSites/Tiles/rough.png`](../../../Resources/Textures/_WG/CodaSites/Tiles/rough.png)
- [`Resources/Textures/_WG/CodaSites/Tiles/stone.png`](../../../Resources/Textures/_WG/CodaSites/Tiles/stone.png)
- [`Resources/Textures/_WG/CodaSites/Tiles/wood.png`](../../../Resources/Textures/_WG/CodaSites/Tiles/wood.png)
- [`Resources/Textures/_WG/CodaSites/transmitter.rsi/`](../../../Resources/Textures/_WG/CodaSites/transmitter.rsi/)
- [`Resources/Textures/_WG/CodaSites/waiting_board.rsi/`](../../../Resources/Textures/_WG/CodaSites/waiting_board.rsi/)
- [`Resources/Textures/_WG/CodaSites/Walls/stone_wall.rsi/`](../../../Resources/Textures/_WG/CodaSites/Walls/stone_wall.rsi/)

### Audio

- [`Resources/Audio/_WG/CodaSites/attributions.yml`](../../../Resources/Audio/_WG/CodaSites/attributions.yml)
- [`Resources/Audio/_WG/CodaSites/silence.ogg`](../../../Resources/Audio/_WG/CodaSites/silence.ogg)

### Maps

- [`Resources/Maps/_WG/CodaSites/broadcast_tower.yml`](../../../Resources/Maps/_WG/CodaSites/broadcast_tower.yml)
- [`Resources/Maps/_WG/CodaSites/graveyard.yml`](../../../Resources/Maps/_WG/CodaSites/graveyard.yml)
- [`Resources/Maps/_WG/CodaSites/last_anchor.yml`](../../../Resources/Maps/_WG/CodaSites/last_anchor.yml)
- [`Resources/Maps/_WG/CodaSites/lighthouse.yml`](../../../Resources/Maps/_WG/CodaSites/lighthouse.yml)
- [`Resources/Maps/_WG/CodaSites/orchard.yml`](../../../Resources/Maps/_WG/CodaSites/orchard.yml)
- [`Resources/Maps/_WG/CodaSites/waiting_room.yml`](../../../Resources/Maps/_WG/CodaSites/waiting_room.yml)

### Docs

- [`Docs/_WG/CodaSites/DESIGN.md`](../../../Docs/_WG/CodaSites/DESIGN.md)

## Non-modular edits

None.

<!-- WOLFGATE-GENERATED END -->
