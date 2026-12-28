# Work on the Monolithian Shard, posted as it begins to toll (WGContractSystem.Cathedral).

## Contracts.

wg-contract-shard-prisoner = Bring { $target } home
wg-contract-shard-prisoner-brief = { $target } was taken on the Monolithian Shard and is locked in the Cells there. Get them out and bring them to any station alive. They will do as your crew says and nobody else.
wg-contract-shard-player-brief = { $target } has been taken on the Monolithian Shard and is locked in the Cells there. Get them out and bring them to any station alive. If they are let go before you come, find them and bring them all the same.
wg-contract-shard-dead = The body of { $target }
wg-contract-shard-dead-brief = { $target } died on the Monolithian Shard and was left there. The Stellar Blessing would like to bury them. Find the body and put it in the morgue of any station. If a doctor gets them up again on the way, bring them alive instead.
wg-contract-shard-recorder = How the { $target } was lost
wg-contract-shard-recorder-brief = The { $target } was lost with her recorder. The Choir keep it on a shelf in the crypts under the great church on the Monolithian Shard, where it is still playing. Her owners would like to have it. Bring it to { $home }.
wg-contract-shard-dissenter = One who wants to leave
wg-contract-shard-dissenter-brief = { $target } lives on the Monolithian Shard and wants to leave it. They are hiding in the crypts under the great church. Find them and bring them to any station alive.
wg-contract-shard-likeness = A likeness of the { $target }
wg-contract-shard-likeness-brief = We have no picture of the { $target }, one of the six chapels on the Monolithian Shard. Photograph the altar inside it. Bring the print to { $home }.
wg-contract-shard-twice = The same door twice
wg-contract-shard-twice-brief = Photograph the altar of the { $target }, on the Monolithian Shard, two times: once with your eyes open, and once with them shut. Bring both prints to { $home }. Our records do not agree with each other and we would like to know why.
wg-contract-shard-silence = The { $target } must not stand
wg-contract-shard-silence-brief = The Choir draw on six chapels on the Monolithian Shard, and the { $target } is one of them. Break it, or turn its altar. One of you has to be there when it happens.
wg-contract-shard-relic = A thing they keep: { $target }
wg-contract-shard-relic-brief = The Monolithian Shard keeps an object that our records call the { $target }. Bring it to { $home }. It is not safe to carry, so do not hold on to it for longer than you have to.
wg-contract-shard-procession = { $count } empty seats
wg-contract-shard-procession-brief = We are lending you an icon of the Sultan. Light it on the Monolithian Shard and lead { $count } of its people off that world to any station. Do not carry a weapon in your hands beside it.

## Where it is, and what there is to do.

wg-contract-location-shard = { $up ->
        [true] The Monolithian Shard. It is in the sector now.
       *[false] The Monolithian Shard. It rises when its bells stop.
    }
wg-contract-objective-prisoner = Bring { $target } from the Cells to any station
wg-contract-objective-dead = Bring the body of { $target } to a morgue on any station
wg-contract-objective-dissenter = Bring { $target } from the crypts to any station
wg-contract-objective-likeness = Bring a photograph of the altar of the { $target } to { $home }
wg-contract-objective-likeness-plain = Bring a photograph taken with open eyes
wg-contract-objective-likeness-sung = Bring a photograph taken with shut eyes
wg-contract-objective-silence = Break the { $target }, or turn it
wg-contract-objective-relic = Bring the { $target } to { $home }
wg-contract-objective-recorder = Bring the recorder of the { $target } from the crypts to { $home }
wg-contract-objective-procession = Lead people off the Shard to any station: { $done } of { $count }
wg-contract-likeness = It shows the altar of the { $chapel }{ $sung ->
        [true] , with flowers on it and somebody kneeling there.
       *[false] , with nobody near it.
    }

## How it can end.

wg-contract-reason-captive-gone = the person you were sent for is gone.
wg-contract-reason-body-gone = there is nothing left of the body.
wg-contract-reason-captive-dead = the person you were sent for is dead.
wg-contract-reason-captive-joined = the person you were sent for has joined the Choir.
wg-contract-reason-shard-gone = the Monolithian Shard has gone.

## Those who are waiting.

ent-WGMobShardPrisoner = prisoner
    .desc = They have scratched a tally into the wall. It goes up by five each time.
ent-WGMobShardDissenter = pilgrim
    .desc = Their eyes are open, and they keep them on you.
