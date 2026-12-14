## The Favours tab: what contractors will do, for favours they owe, standing, or both.

wg-contract-tab-favours = Favours
wg-contract-favours-help = A contractor owes you a favour the first time you reach each rank with it, every fourth job in a row, at the end of most stories and for poorly paid work that says so. Favours are scarce, so they buy what changes a shift. Standing you have banked buys everyday help, and it is never spent below neutral. Most things can be asked for once a shift.
wg-contract-favours-empty = No contractor has anything to offer you yet.
wg-contract-favours-standing = {$rank} · {$points} standing
wg-contract-callin-cost-favours = {$count ->
    [one] 1 favour
   *[other] {$count} favours
}
wg-contract-callin-cost-standing = {$points} standing
wg-contract-callin-cost-thalers = {$pay} thalers
wg-contract-callin-per-shift = {$count ->
    [one] Once a shift
   *[other] {$count} a shift
}{$used ->
    [0] {""}
   *[other] , {$used} used
}
wg-contract-callin-needs = Needs {$rank}
wg-contract-callin-button = Call it in
wg-contract-callin-button-confirm = Call it in? Press again
wg-contract-standing-word-button = Speak for me

wg-contract-callin-locked-rank = Open to those ranked {$rank} or higher with them.
wg-contract-callin-locked-used = {$count ->
    [one] Already asked for this shift.
   *[other] Already asked for {$count} times this shift.
}
wg-contract-callin-locked-favours = {$count ->
    [one] They need to owe you a favour first.
   *[other] They need to owe you {$count} favours first.
}
wg-contract-callin-locked-standing = Costs {$points} standing, more than you have above neutral.
wg-contract-callin-locked-sees-hidden = You already see the hidden markets.
wg-contract-callin-locked-thalers = Costs {$pay} thalers, more than your account holds.
wg-contract-callin-locked-story = Opens once you have finished {$story}.
wg-contract-callin-no-account = There is no account to pay it into.
wg-contract-callin-done = {$contractor}: {$name}.
wg-contract-callin-not-on-world = A supply drop only lands on a world's ground. Ask for it when you are standing on one.
wg-contract-callin-no-room = There is no clear ground near you for the pod to land on.
wg-contract-callin-pod-landing = The pod is coming down at {$x}, {$y}, a few paces from you.
wg-contract-callin-no-work = They have no other work to post right now.
wg-contract-callin-posted = "{$title}" is up on the board, held for you for {$minutes} minutes.
wg-contract-callin-no-live = You hold no live contract of theirs whose pay can still be raised.
wg-contract-callin-raised = "{$title}" now pays {$percent}% more.
wg-contract-callin-hidden-market-granted = The hidden markets now show in your Market app's Underground tab {$minutes ->
    [0] until the shift ends.
   *[other] for {$minutes} minutes.
}
wg-contract-callin-commend-radio = {$contractor} commends {$name} for good work on its behalf.
wg-contract-ledger-call-in = Called in: {$name}

wg-contract-loan-name = {$name} (on loan)
wg-contract-loan-examine = On loan. It goes back to its lender in {$minutes ->
    [one] a minute
   *[other] {$minutes} minutes
}.

## What contractors will do

wg-contract-callin-chit = A chit for the shops
wg-contract-callin-chit-desc = Good for a fifth off one purchase at their station's vending machines or traders' counters, up to 5,000 thalers. Anyone may use it, so it can be given away or sold.
wg-contract-callin-first-pick = First pick
wg-contract-callin-first-pick-desc = New work, posted at once and held for you alone for ten minutes.
wg-contract-callin-tow-gear = Tow gear
wg-contract-callin-tow-gear-desc = Thirty metres of tow cable to keep, and a tether installer lent for 45 minutes.
wg-contract-callin-advance = An advance on your pay
wg-contract-callin-advance-desc = Twenty thousand thalers into your account now, against standing you have banked.
wg-contract-callin-jetpack = A jetpack on loan
wg-contract-callin-jetpack-desc = A filled jetpack from the Marshals' stores, lent for half an hour.
wg-contract-callin-danger-money = Danger money
wg-contract-callin-danger-money-desc = A fifth more pay on a live contract of yours for them, once per contract.
wg-contract-callin-commend = A commendation
wg-contract-callin-commend-desc = They name you on the cargo channel for good work, for the whole sector to hear.
wg-contract-callin-drill = A mining drill on loan
wg-contract-callin-drill-desc = A Mieyo drill, lent for 45 minutes.
wg-contract-callin-voucher = A drydock voucher
wg-contract-callin-voucher-desc = Good for one full repair of any ship at the Anvilhold Drydock.
wg-contract-callin-meal = Rations and a medkit
wg-contract-callin-meal-desc = A box of rations and a first aid kit, for whoever needs them.
wg-contract-callin-pod = A supply drop
wg-contract-callin-pod-desc = A pod of rations, first aid kits and a spare air tank, dropped a few paces from you. It only lands on a world's ground.
wg-contract-callin-rations = A crate of rations
wg-contract-callin-rations-desc = A full crate of field rations, set down beside you.
wg-contract-callin-scanner = An anomaly scanner on loan
wg-contract-callin-scanner-desc = Lent for 45 minutes, for a survey or a sample.
wg-contract-callin-scrip-tsf = Military credits
wg-contract-callin-scrip-tsf-desc = Three UN military credits for the requisition station, against standing you have banked.
wg-contract-callin-scrip-pdv = Data chits
wg-contract-callin-scrip-pdv-desc = Three data chits for the requisition station, against standing you have banked.
wg-contract-callin-scrip-asf = Reward grants
wg-contract-callin-scrip-asf-desc = Three reward grants for the grant kiosk, against standing you have banked.
wg-contract-callin-scrip-mmc = Industrial credits
wg-contract-callin-scrip-mmc-desc = Three MMC industrial credits for the requisition kiosk, against standing you have banked.
wg-contract-callin-stabiliser = A Drift stabiliser on loan
wg-contract-callin-stabiliser-desc = A Drift stabiliser flatpack, lent for an hour. Built or not, it goes back when the hour is up.
wg-contract-callin-crate = A ship component crate
wg-contract-callin-crate-desc = One crate of ship components, and no questions asked.
wg-contract-callin-hidden-market = A look at the hidden markets
wg-contract-callin-hidden-market-desc = Helios and the Underground's fence show in your Market app's Underground tab for the rest of the shift, with their prices, what they want and their alerts.
wg-contract-callin-hidden-market-feed = The off-books market feed
wg-contract-callin-hidden-market-feed-desc = A copy of the feed Sevastopol keeps on the hidden markets. Helios and the Underground's fence show in your Market app for the rest of the shift.

## Shops: chits and the contractor short of hands

wg-contract-price-chit = Shop chit
wg-contract-price-card = Loyalty card
wg-contract-price-and-card = {$rule}, and a loyalty card
wg-contract-price-short-handed = Thanks from {$contractor}
wg-contract-chit-spent = The {$chit} is spent.
wg-contract-chit-examine = Good for {$percent}% off {$reusable ->
    [true] every purchase
   *[false] one purchase
} at {$station}: {$services}. Hold it when you buy.
wg-contract-chit-examine-anywhere = Good for {$percent ->
    [100] up to {$max} thalers
   *[other] {$percent}% off, up to {$max} thalers,
} of {$services} anywhere. Hold it when you pay.
wg-contract-chit-bound = It is made out to {$name}, and works for no one else.
wg-contract-chip-short-handed = Short of hands
wg-contract-short-handed-radio = {$contractor} is short of hands this shift. Anyone who finishes a job for it gets {$percent}% off at {$station} until the shift ends.
wg-contract-short-handed-note = {$contractor} is short of hands this shift. Finish a job for it, and {$station} takes {$percent}% off for you until the shift ends.
wg-contract-short-handed-thanks = {$contractor} thanks you: {$percent}% off at its station for the rest of the shift.

## The counter, and favours that call on other systems

wg-contract-callin-tow-kit = A tow kit
wg-contract-callin-tow-kit-desc = Thirty metres of tow cable and a tether installer, yours to keep.
wg-contract-callin-recall = A recall beacon
wg-contract-callin-recall-desc = Set it off in your hand and hold on. Fifteen seconds later, you are standing at their station. One use.
wg-contract-callin-deposit-voucher = A deposit box voucher
wg-contract-callin-deposit-voucher-desc = A voucher for up to 1,000,000 thalers off one safety deposit box, at any station that rents them.
wg-contract-callin-tug = A luggage tug on loan
wg-contract-callin-tug-desc = A tug and two trolleys, lent for an hour, for moving crates about a station.
wg-contract-callin-maintenance-pass = A maintenance pass
wg-contract-callin-maintenance-pass-desc = Opens the station's maintenance doors while you hold it. Lent for half an hour.
wg-contract-callin-jetpack-buy = A jetpack
wg-contract-callin-jetpack-buy-desc = A filled jetpack from the Marshals' stores, to keep.
wg-contract-callin-warrants = Warrant intel
wg-contract-callin-warrants-desc = Every open warrant on the world you stand on is marked on radar, and you are told where each target is.
wg-contract-callin-drill-buy = A mining drill
wg-contract-callin-drill-buy-desc = A Mieyo drill, to keep.
wg-contract-callin-drydock-note = Drydock work on the house
wg-contract-callin-drydock-note-desc = A credit note good for up to 15,000 thalers of drift cleaning, repairs or refits at any drydock that takes credits.
wg-contract-callin-market-tip = A market tip
wg-contract-callin-market-tip-desc = Where the three goods furthest above their usual price sell for the most right now.
wg-contract-callin-exchange-tsf = Change into military credits
wg-contract-callin-exchange-tsf-desc = Trade five of any other faction's scrip in your hand for three UN military credits.
wg-contract-callin-exchange-pdv = Change into data chits
wg-contract-callin-exchange-pdv-desc = Trade five of any other faction's scrip in your hand for three data chits.
wg-contract-callin-exchange-asf = Change into reward grants
wg-contract-callin-exchange-asf-desc = Trade five of any other faction's scrip in your hand for three reward grants.
wg-contract-callin-exchange-mmc = Change into industrial credits
wg-contract-callin-exchange-mmc-desc = Trade five of any other faction's scrip in your hand for three MMC industrial credits.
wg-contract-callin-medkit-buy = A first aid kit
wg-contract-callin-medkit-buy-desc = A full first aid kit from the settlers' stores.
wg-contract-callin-rations-buy = A crate of rations
wg-contract-callin-rations-buy-desc = A full crate of field rations, set down beside you.
wg-contract-callin-combat-medkit-buy = A combat medkit
wg-contract-callin-combat-medkit-buy-desc = A combat medkit from the Halcyon's infirmary.
wg-contract-callin-fuel-note = Fuel on account
wg-contract-callin-fuel-note-desc = A credit note good for up to 5,000 thalers at any trader's counter, refuelling included.
wg-contract-callin-licence = An import licence
wg-contract-callin-licence-desc = Three more crates of the capped luxury goods from each station's vendors, for the rest of the shift.
wg-contract-callin-scanner-buy = An anomaly scanner
wg-contract-callin-scanner-buy-desc = An anomaly scanner, to keep.
wg-contract-callin-escort = An escort wing
wg-contract-callin-escort-desc = Two of their armed ships fly with yours for twenty minutes, firing on ADS and Reaver ships and nothing else. Ask aboard a ship in open space.
wg-contract-callin-relay-buy = A relay anchor
wg-contract-callin-relay-buy-desc = A relay anchor flatpack, to build and keep.
wg-contract-callin-vehicle = A vehicle on loan
wg-contract-callin-vehicle-desc = A drop beacon for an ATV, lent for an hour. Set it off on open ground under the sky.
wg-contract-callin-quiet-exit = A quiet way out
wg-contract-callin-quiet-exit-desc = A recall beacon to the Vipers' office at Camelot. Set it off and hold on, and fifteen seconds later you are gone.
wg-contract-callin-loyalty-card = A loyalty card
wg-contract-callin-loyalty-card-desc = Their card for Partners: a tenth off at their station's shops every time, on top of any other discount. It is yours to keep and made out to you alone.
wg-contract-callin-commendation-ribbon = A commendation ribbon
wg-contract-callin-commendation-ribbon-desc = A ribbon to wear at the neck, for long and good service.
wg-contract-callin-item-loyalty-card = {$contractor} loyalty card
wg-contract-callin-item-ribbon = {$contractor} commendation ribbon
wg-contract-callin-item-ribbon-desc = Awarded by {$contractor} for long and good service.

wg-contract-callin-exchange-none = Hold at least {$count} of another faction's scrip in your hand.
wg-contract-callin-escort-no-ship = An escort wing can only find a ship in open space. Ask aboard one.
wg-contract-callin-escort-coming = An escort wing is on its way to {$ship}.
wg-contract-callin-tip-none = There is nothing worth telling right now.
wg-contract-callin-tip = The best sales right now:
wg-contract-callin-tip-line = {$good}: {$pay} thalers at {$station}.
wg-contract-callin-licence-granted = You may take {$count} more crates of the capped goods from each station's vendors until the shift ends.
wg-contract-callin-warrants-no-world = Warrant intel covers the world you stand on. Ask for it on one.
wg-contract-callin-warrants-none = There are no open warrants on this world.
wg-contract-callin-warrants-found = {$count ->
    [one] One open warrant on this world, now marked on radar:
   *[other] {$count} open warrants on this world, now marked on radar:
}
wg-contract-callin-warrants-line = {$name}, near {$x}, {$y}.

wg-contract-recall-armed = The beacon is counting down: {$seconds} seconds. Hold on to it.
wg-contract-recall-cancelled = You call the beacon off.
wg-contract-recall-nowhere = The beacon finds no station to bring you to.
wg-contract-recall-contained = The beacon can't reach you in there.
wg-contract-recall-done = The beacon brings you to {$station}.
wg-contract-hull-locked = This hull is sold only to those ranked {$rank} or higher with {$contractor}.

wg-contract-newcomer-pay = Your first contract this shift pays {$percent}% more: {$pay} thalers on top.
wg-contract-retainer = {$contractor} pays you its retainer for the shift: {$pay} thalers.
wg-contract-buy-back = {$contractor} pays {$percent}% over the usual rate for your goods: {$pay} thalers on top.
wg-contract-price-sale-day = Sale day at {$station}
wg-contract-chip-sale-day = Sale day
wg-contract-sale-day-radio = Sale day at {$station}: {$percent}% off every vending machine aboard until the shift ends.
wg-contract-sale-day-note = It is sale day at {$station}: {$percent}% off every vending machine aboard until the shift ends.

wg-contract-location-pests = Loose aboard {$station}. No ship is needed.
wg-contract-objective-pests = {$active ->
    [true] Kill the vermin ({$done}/{$count})
   *[false] Kill {$count} vermin
}

wg-encounter-name-favour-escort-tsf = UN escort wing {$designation}
wg-encounter-name-favour-escort-pdv = Vanguard escort wing {$designation}
wg-encounter-name-ferry = Port Authority ferry {$designation}
wg-encounter-announce-ferry = This is {$name}, the Port Authority ferry, calling at {$stops} stations, first {$destination}. Passengers may walk aboard or off while we are docked. No fare is charged.
wg-contract-callin-loaner = A loaner shuttle
wg-contract-callin-loaner-desc = A Port Authority Guppy, docked at the station you stand on and lent for 45 minutes. It goes back once its time is up and nobody is aboard.
wg-contract-callin-loaner-none = There is nowhere here to dock a loaner. Ask aboard a station.
wg-contract-callin-loaner-docked = {$ship} is docked at {$station}, yours for {$minutes} minutes. Bring it back empty.
wg-contract-callin-loaner-due = {$ship} is due back. Leave it, and it goes home on its own.
wg-contract-callin-loaner-gone = {$ship} has gone back to the Port Authority.
wg-contract-callin-loaner-taken = {$ship} is overdue and has gone back to the Port Authority. You were set down at the station it was lent from.
