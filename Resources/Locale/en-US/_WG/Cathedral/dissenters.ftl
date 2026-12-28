# Those of the Shard who are awake, and want to be gone from it. They say "I", "maybe" and "sorry", and lose their thread.

ent-WGMobDissenter = { ent-WGMobPilgrim }
    .desc = Someone in a hood, barefoot, with their eyes open.
ent-WGMobDissenterRoad = { ent-WGMobPilgrim }
    .desc = { ent-WGMobDissenter.desc }
ent-WGMobFreed = someone in ordinary clothes
    .desc = They are barefoot, and they are looking at everything.
ent-WGCathedralLooseShelf = { ent-WGCathedralShelf }
    .desc = { ent-WGCathedralShelf.desc }
ent-WGCathedralMarkArrow = chalk mark
    .desc = An arrow, no longer than a hand. Somebody drew it low down, where you would only see it if you were looking at the ground.
ent-WGCathedralMarkSafe = chalk mark
    .desc = A hand with its thumb up. Somebody drew it low down, where you would only see it if you were looking at the ground.
wg-cathedral-loose-shelf = The floor in front of it is scratched, in a curve.

# Talk.
wg-cathedral-dissenter-hail = You're awake. Sorry. Sorry, come in, shut that.
wg-cathedral-dissenter-awake = They don't look in here. They can't see the chalk. You can stay as long as you like, I think. I think that's how it works.
wg-cathedral-dissenter-ask-who = Who are you?
wg-cathedral-dissenter-who = I was a cook. On the, on a hauler. I think it was a hauler. I've stopped shutting my eyes. It's awful out there. Is it always that colour?
wg-cathedral-dissenter-ask-way = How do we get out of here?
wg-cathedral-dissenter-way = There's a chapel with no roof, right at the edge. It's { $side } of here. There's nothing behind the door. Go through it anyway. Somebody marked the last of the way, low down.
wg-cathedral-dissenter-way-none = I don't know. There's the ships. I don't know another way, sorry.
wg-cathedral-dissenter-ask-held = Is one of ours being held?
wg-cathedral-dissenter-held = In the Cells. On the { $side } side. There's a bar in every one of them that comes out. They don't tell you that. I'm telling you that.
wg-cathedral-dissenter-held-none = In the Cells? No. Not when I was last up. Maybe I missed them, sorry.
wg-cathedral-dissenter-ask-bell = What happens at the bell?
wg-cathedral-dissenter-bell = You stop. Please stop. If you stop they go right past.
wg-cathedral-dissenter-ask-box = Is any of what's on these shelves worth taking?
wg-cathedral-dissenter-box = There's one with { $name } on it. That's somebody who's still up there, walking about. About { $steps } steps { $side } of here. If they heard it, maybe. If you stood right next to them.
wg-cathedral-dissenter-box-none = Not that I know of. I only come out to listen. There was one about soup.
wg-cathedral-dissenter-ask-come = Come with us.
wg-cathedral-dissenter-come = Now? Like this? ... Yes. Yes. Don't run. I'll keep up if you don't run.
wg-cathedral-dissenter-ask-leave = We can't take you.
wg-cathedral-dissenter-leave = No. No, that's all right. I've got the bread.
wg-cathedral-dissenter-word = Don't. Don't say that here. They'll think you mean them.
wg-cathedral-dissenter-hums = hums along with the others. It isn't quite the tune.

# Which way something is.
wg-cathedral-side = { $side ->
    [North] north
    [NorthEast] north-east
    [East] east
    [SouthEast] south-east
    [South] south
    [SouthWest] south-west
    [West] west
   *[NorthWest] north-west
}

# On the way.
wg-cathedral-beadle-astray = One of ours is out of step.
wg-cathedral-beadle-found = There you are. It's this way.
wg-cathedral-dissenter-taken = The beadles have taken { $name } back.
wg-cathedral-dissenter-quiet = It's gone quiet. Maybe it was only ever quiet.
wg-cathedral-dissenter-ashore = I don't know how to sleep in this. There's nobody breathing.
wg-cathedral-dissenter-home = { $name } is home. You were paid ${ $pay }.

# What they tell you once they are at a station.
wg-cathedral-dissenter-tells-rises = It comes up again in about { $minutes } minutes. I can still feel it.
wg-cathedral-dissenter-tells-spot = They've settled where it comes up next. It's { $x }, { $y }.
wg-cathedral-dissenter-tells-feast = They're getting ready for something the next time it comes up. { $feast }, they call it.
wg-cathedral-dissenter-tells-sinks = It goes down in about { $minutes } minutes. Is everyone off?
wg-cathedral-dissenter-tells-tolling = Listen. It's on its way up now.
wg-cathedral-dissenter-tells-nothing = I don't know where it goes. I only walked there.

# Whoever had the place that somebody else has taken.
wg-cathedral-exchange-room = I think somebody's taken my place. Is there room?
wg-cathedral-exchange-home = { $name } came home.

# A way that somebody walked the last time it rose, and that pilgrims have walked again.
wg-cathedral-kept-walk-end = Pilgrims on the Shard walked the way { $name } had walked before: { $tiles } tiles of it.

# Signs that visitors leave for each other.
wg-cathedral-mark-verb = Scratch a Sign
wg-cathedral-mark-arrow = This Way
wg-cathedral-mark-hand = Safe Here
wg-cathedral-mark-barred = Don't Go On
wg-cathedral-mark-danger = Danger
wg-cathedral-mark-skull = Somebody Died Here
wg-cathedral-mark-question = What Is This?
wg-cathedral-mark-paw = Hounds
wg-cathedral-mark-box = Something Is Hidden Here
wg-cathedral-mark-full = There is a sign here already.
wg-cathedral-mark-scrape = Scrape Off
wg-cathedral-mark-scraped = You scrape it away with your heel.
wg-cathedral-mark-scraped-choir = You scrape it away with your heel. Nobody will come this way by it now.
ent-WGCathedralScratchedArrow = scratched sign
    .desc = An arrow. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedHand = scratched sign
    .desc = A hand with its thumb up. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedBarred = scratched sign
    .desc = A ring with a line through it. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedDanger = scratched sign
    .desc = A stroke and a dot in a triangle. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedSkull = scratched sign
    .desc = A skull. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedQuestion = scratched sign
    .desc = A question mark. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedPaw = scratched sign
    .desc = The print of a paw. It was cut with something sharp, and not long ago.
ent-WGCathedralScratchedBox = scratched sign
    .desc = A box with a handle. It was cut with something sharp, and not long ago.
