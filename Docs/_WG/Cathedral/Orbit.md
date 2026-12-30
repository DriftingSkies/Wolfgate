# From orbit

What a ship sees when the world hangs in front of it, and what it can read there.

## What players meet

A cracked, bone-pale world with wine-dark lowlands and low cloud. At its pole stands one steeple a third longer than the
world's radius, among dozens of lesser spires, and its shadow lies across the day side. On the night side the villages
are lit, and six roads of lamps run to six chapels.

It leans a little, turns slowly and never stops. Round it lies a thin ring of dust, and outside that a rail of sixty
lamps.

Then it breathes. The upper half of the world lifts off the lower. Light comes out of the break, with towers and vaults
in it, and grit sifts down from the rim. The dead come out in files, wind outward and take their places in the ring:
headstones standing upright in five ranks, all facing out. They orbit there a while. Then they are called back in, the
outer rank first, the world closes, and a single bell stroke runs out through the dust. The lamps flare as it passes
them.

**Decided:**

- This is the look: the Spire, as a real planet with terrain, weather, a night side and a crust with thickness.
- The breath is slow and methodical. Nothing about it is a swarm. The Pyramid is chaos, this is a liturgy.
- The turning has to feel natural.
- The break opens only a little ([Numbers](#numbers)). Any wider and it reads as a grin.
- The disc shows the live state of the fight: the six chapels, the pews and the bell.

## How it moves

It moves as a real world does. No part of it stops and starts, and nothing hangs still over a turning ground.

**Everything turns the same way,** its front to the right, on one axis that leans 0.13 rad to the right:

| What | Speed |
|---|---|
| The ground, and all that stands on it: steeple, spires, chapels, the towers and vaults inside, the rail of lamps | 60° in 72 s, always. 0.83° a second |
| The clouds | 11% faster than the ground |
| Rank `j` and its dust, at `r = 1.175 + 0.080·j` | `0.04 · r^−1.5` rad a second, as orbits go: 1.8° a second for the innermost, 1.25° for the outermost |

A steady turn brings the next chapel to the front with each breath, and in six breaths they have all been there.

**The steeple's shadow is a clock's hand** ([Laws](Laws.md#the-hand)). The turn's zero is set once for each body from
the bearing of its star, so that the shadow lies across one of the chapels at every stroke, the same one as on the
ground. From orbit a crew can read off which chapel is next and how long that is. Up here it doesn't rest for the stroke
but goes by at an even pace, never more than two degrees from the one on the ground.

One sign rules this. A thing at longitude `θ` on the ground is drawn at `θ + turn`. The ground's texture is looked up at
`θ − turn`, and the steeple's faces, the spires and the towers must agree with it, or they slide the wrong way over the
ground.

**One breath is 72 seconds.** `S(x)` is the smootherstep `x³(x(6x − 15) + 10)`, clamped to 0..1, and `t` is the time
into the breath.

| From | To | What | Curve |
|---|---|---|---|
| 2 s | 26 s | The world opens | `open = S((t−2)/24) − S((t−47)/21)` |
| 4 s | 28 s | The ranks go out, inner first | `out = S((t−4−2.5j−5u)/9) − S((t−45−2(4−j)−5u)/9)` |
| 28 s | 45 s | They stand in the ring and orbit | |
| 45 s | 67 s | They are called in, outer rank first, and the world closes by 68 s | as above |
| 68 s | 72 s | One bell stroke, a thin ring running out at 0.15 radii a second from 0.95. It reaches the lamps 4.7 s later | |

`u` is a stone's place in its file, 0 to 1. A rank is six files of a sixth of the ring each, and the ones behind leave
up to 5 s later, so a rank winds out as six trailing arms that close into a circle. Without `u` it grows like a hoop,
which looks wrong.

**The clock is the server's.** The client works the angles out from `CurTime` in doubles, wraps them and passes them in.
It never uses the shader's own `TIME`, so two crews side by side see the same thing.

**The ground keeps the same breath** ([Laws](Laws.md#1-it-breathes)). When the world is seen to open, the headstones by
the roads are lifting out of the ground at that moment, and the bell that runs out through the dust is the one that has
everyone down there standing still. The curves are in one place, `WGCathedralBreath`, and both read them.

## What it tells

| On the disc | Means | From |
|---|---|---|
| A chapel's lamp is red | It stands | `WGCathedralChapelEvent` |
| The red lamp burns lower | Some of its parts are gone ([Chapels](Chapels.md#breaking)), down to two fifths with one left. Anyone in orbit can see which chapel is being fought over, and how it goes | As each part goes |
| Its lamp is gold | It is turned | |
| Its lamp and its road are dark, the yard round it dimmed | It is broken, and stays so until it is mended whole | |
| The lamps on the outer rail, ten over each road, lit from the road outward and evenly over all six | The pews, two seats to a lamp, rounded down. Any side of the ring tells the same. With full pews the lamps close into a whole circle | [Pews](Pews.md) |
| Every light of the world's own turns red: the shaft, the windows, the roads, the villages, the lamps | The bell has rung ([News](News.md)). It lasts as long as the alarm, 5 minutes, and takes 4 s to turn either way. Sunlight on the ground stays as it was | The alarm |
| Road and village lights out, chapel lamps and steeple still lit | The feast is Lamps Out | [Feasts](Feasts.md) |

It tells everyone the same, Choir or not. No names, no numbers and no places of people.

**Decided,** all three:

- **The time left.** The steeple burns down like a candle: its windows are lit to the top as the world is whole, and
  dark from the top down to the foot by the time it sinks. Under, they light again from the foot up until the next rise.
  Somebody is walking down it putting them out, and can be made late ([Steeple](Steeple.md#the-chandler)): then the dark
  stops where it is.
- **Arriving,** 40 s: the steeple first, then the world down from it. **Leaving** is the same backwards, over the last
  minute ([below](#how-it-comes-and-goes)). The world is whole and enterable for all of it. It is only a picture.
- **From far off,** its ring shows as a small shape from anywhere in the sector while the world is up. Near by, its disc
  slides by a tenth of the ship's distance, as any planet's does. From where that would take it out of the view it stays
  at the view's edge on its bearing, and shrinks the farther off it is (`WGCathedralOrbit.Seen`). A ship that flies at
  it sees it grow ahead.

Built, and not ruled on:

- **In the pocket, while the world is up,** only the steeple and its light are left hanging. The way in still works. The
  steeple is in both places at once, and the world comes and goes round it ([Steeple](Steeple.md#what-it-is)).

## How it comes and goes

**The steeple is a candle and the world is what runs down it.** It hangs from the steeple's foot like wax, runs, closes
under itself at the far pole and sets. When its time is up it runs back.

| Seconds | What |
|---|---|
| 0 to 6 | A point of light where nothing is. It moves down, and leaves the steeple behind it, tip first |
| 6 to 9 | The shaft drops out of the steeple's foot, two radii long, into nothing |
| 7 to 35 | The world runs down from the foot in long rounded drips, 10 or 12 of them ahead of the rest. The edge is as bright as the shaft; a tenth of a radius behind it the ground has gone dull and set. The lesser spires stand up as it passes them. Between the drips you see the shaft, and the stars on the other side |
| 28 to 40 | The dust spreads outward from the world, then the rail, then its lamps, from the roads outward |
| 72 | The first breath |

- **It never starts mid-breath.** The fourth bell is the first second of this, and the world stays closed until the
  next.
- **Leaving, the steeple is dark.** Its candles are out. So the last light there is runs up it from the foot to the
  point, and goes out there.
- The edge is a height on the world's own axis against how much of it is laid (`wgLaid`), less the drips: three octaves
  of noise along the meridian alone, flattened at the top so that they end round. Nothing is simulated.

## The state on clients

`WGCathedralOrbitComponent` rides each map that draws the world: its pocket's, and the sector's while it is up. It holds
the body's place, which picks it out of the map's planets, the six chapels and how whole each is, the lamps on the rail,
the alarm, Lamps Out, when the world came into that sky and when it goes, and between which times its steeple burns down
or lights again.

- **Server:** `WGCathedralOrbitSystem` listens to the phase, the chapels and the alarm, counts the pews, and writes both
  maps' components. They are sent only when a value has changed.
- **Client:** `WGCathedralOrbitSystem.Feed` finds the component at the planet's place and sets the shader's inputs. For
  any other shader it returns at once.
- The fades (4 s for the bell, 2 s for a chapel) are the client's own, stepped in `FrameUpdate`.
- The bodies are sent to every client (`AddGlobalOverride`) and their maps go with them, so the state is known on the
  ground and on the hold map too.

The shader's inputs are listed at its top. Those that tell something are `wgBreath`, `wgOpen` and `wgTurn` (the breath,
how far it stands open, how far it has turned), `wgChapelsA` and `wgChapelsB` (three chapels each: 0 broken, 1 stands, 2
turned, less with parts gone), `wgPews` (the share of the rail's 60 lamps that is lit), `wgRoads`, and `wgLaid` and
`wgLeft` (how much of it is laid, how much of its time is left).

## Where it is drawn

`SetupPlanetShader` sets inputs once and keeps the shader, so each of the four places that draws one feeds it first:

| Place | File | What is different |
|---|---|---|
| The sky in space | `PlanetOverlay.Draw` | The world's own system draws it, and keeps it in view from far off |
| The hop into orbit | `WGPlanetApproachOverlay` | It builds a system from its prototype, which a world added mid-round isn't in. `WGPlanetHopSystem.Effects` says which world it is |
| The map's backdrop over a world | `ShuttleMapControl` | Its ring keeps still: one that moves behind the plot is in the way |
| The scan scope's small discs | `WGPlanetScopeSprites` | The planet's `reach`, 2.45 radii, leaves room for the steeple and the ring |

## The shader

`Resources/Textures/_WG/Cathedral/Shaders/cathedral_world.swsl`, prototype `WGCathedralWorld` in
`Resources/Prototypes/_WG/Cathedral/shaders.yml` with `parallaxFactor: 0.1` and `planetaryRadiusFactor: 5`. It includes
`shader_utils.swsl` and `planet_utils.swsl` for the parallax and the light, and draws the rest itself.

No ray marching. Each pixel is one straight ray against two half-spheres, their inside faces and one cut plane, and the
nearest hit is shaded. All lengths are in planet radii.

| Part | Values |
|---|---|
| View | From 0.40 rad above the equator |
| Halves | Upper centre at `0.010 + 0.098·open`, lower at `−0.010 − 0.027·open`. The crust is 0.135 thick |
| The break | Ragged by three octaves of noise, 0.085, 0.034 and 0.014 deep. Both rims use the same noise, so it closes fit to fit |
| Cut face | The lower half's top, seen as a ring: strata, pale at the outside, lit from within at the inside |
| Hollow | 36 vaults on the far wall, 30 towers standing and hanging, the shaft of light on the axis |
| Steeple | 1.32 tall, half-width 0.047 falling to a point plus a flared foot; 8 faces, 9 stages with collars, two lancets to a face |
| Lesser spires | 60, tallest at the foot of the steeple, out to 0.6 rad from the pole. Those past the horizon are drawn before the world and the rest after it, or they would be cut off as they come round |
| Chapels | At latitude 0.60 rad, one every 60°, each in a round walled yard 0.11 in radius with straight rows and a cross of paths |
| Dust | One sheet from 1.13 to 1.54, fine ringlets with a gap between ranks, clumped along the orbit. A fifth of its strength is there always, so the ring never vanishes |
| Stones | Two files to a rank, 156 to 204 places in each, a few empty. Upright, 0.014 wide and 0.031 high with round shoulders, thinner towards the ring's ends where they are seen edge on. The nearest one wins |
| Rail | 60 posts at 1.66, a flame on each lit one |
| Ground | Height from two 6-octave fields, steps climbing to the pole, cracks near the break. Relief from its slope |
| Cloud | One layer, warped, wound round the pole, thinner over the break, with a shadow on the ground |
| Shadows | Steeple on ground, ring on the lower half, cloud on ground, world on ring. All closed forms |

| Colour | Value |
|---|---|
| Ash, wine, bone, air (`WGPaletteCathedral` 1 to 4) | `#3C343C`, `#542A32`, `#B8AC99`, `#9987A8` |
| Its own light, at peace and under alarm | `(1, .90, .74)`, `(1.25, .13, .07)` |
| Villages and roads, at peace and under alarm | `(1, .55, .22)`, `(1.2, .12, .06)` |
| A chapel standing, turned | `(1, .17, .09)`, `(1, .66, .24)` |

- **Light.** It comes from the star's bearing at a height of 0.18, not the shared 0.4: a lower sun gives the longer
  shadow. The look holds with the star at any of eight bearings, so it can rise anywhere. Only the star's hue is taken,
  at half strength, and not its brightness: a dim star would leave the world black.
- **Size.** `earthMass: 1.9` makes the disc 12 m across. The rail is then 20 m across and the steeple's tip stands 13 m
  over the centre, which fits a normal view. It is about 190 pixels in radius at normal zoom, and reads well at that
  size.
- **Anything drawn below two pixels** shimmers as the world turns, so edges are softened by the size of a pixel
  (`wgPixel`), and fine rows fade out where they get too small.
- **The ring's own light.** The sun falls on each stone's face, the world's shadow crosses the ring with a soft edge,
  and the stones behind the world are lit warm by the break.
- **Nothing is drawn past 2.5 radii.** The overlay goes over the whole viewport for every world, near or not.

## Numbers

| What | Value | Why |
|---|---|---|
| One breath | 72 s | Slow enough that you notice it only when you stay |
| Opening | 0.125 radii more than at rest | Twice that looked like a mouth |
| Cost | About 1.5 × Vallum's disc | 4.8 ms against 3.3 for the same 1400 px frame |
| Update of the pews | 5 s at most | They change in ones and twos |

If it costs too much on a weak card: drop one file of each rank first, then the cloud's shadow.

## Edge cases

- **Two maps show it at once** while it is up. Both components are written together.
- **A client that joins mid-breath** gets the right pose, since it is a function of the clock.
- **The list of planets is rebuilt** at a rise and a sinking, and `PlanetOverlay` makes new shaders. `Feed` keeps
  nothing on the shader, so nothing is lost.
- **A Keystone's early end** moves `Leaves`, and the steeple's light drops at once. It is meant to be alarming.
- **No plan yet** (the world has not been built): all six stand and 15 lamps are lit, for the 30 Old in their seats.

## Tests

- `WGCathedralOrbitTest` (unit): wherever its star stands the steeple's shadow lies across chapel n at stroke n, it
  turns a sixth of the way round to a breath and never jumps, from far off it stays in the view on its bearing and
  only gets smaller, and the steeple comes first and the ring last.
- `CathedralRisingTest`: the sector has the body only while the world is up, and clients' charts follow.
- `CathedralSteepleTest`: the time that is left reaches the sky.
- On a real client: the sky, the hop in, the map backdrop, the scope, from the ground and back; a `Sandbox violation`
  grep; frame time beside Vallum's.

## Open

- What is left in the pocket while the world is up ([above](#what-it-tells)).
- Whether the lore ties this world to the Pyramid's. The Choir goes quiet around that one.
