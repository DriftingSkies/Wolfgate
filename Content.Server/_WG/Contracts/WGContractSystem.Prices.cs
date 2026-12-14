using System.Linq;
using Content.Server._WG.ShipCommand;
using Content.Shared._Mono.Company;
using Content.Shared._WG.Contracts;
using Content.Shared._WG.ShipCommand;

namespace Content.Server._WG.Contracts;

/// <summary>
/// Prices by standing, through <see cref="WGServiceTermsEvent"/>: a contractor's ranks are given a discount on the
/// services it runs at its home station and on its trade anywhere, the contractor short of hands thanks those who worked
/// for it, a shop chit in hand takes a share off once, and bad standing pays more at the station or is turned away.
/// Ships are never discounted, so none can be bought cheap and sold back.
/// </summary>
public sealed partial class WGContractSystem
{
    private void InitializePrices()
    {
        SubscribeLocalEvent<WGServiceTermsEvent>(OnServiceTerms);
    }

    /// <summary>
    /// The lowest price among the discounts that apply: rank, short of hands, a chit in hand. The station's own
    /// contractors then decide on bad standing: nothing if any of them stands the customer neutral or better, else the
    /// mildest surcharge under any discount, and refusal, whatever the discounts, once all of them refuse.
    /// </summary>
    private void OnServiceTerms(ref WGServiceTermsEvent ev)
    {
        if (ev.Kind is WGShipServiceKind.Shipyard or WGShipServiceKind.None || HolderOf(ev.Customer) is not { } holder)
            return;

        var station = _station.GetOwningStation(ev.Service);
        var company = CompOrNull<CompanyComponent>(ev.Customer)?.CompanyName.Id;
        Dictionary<string, EntityUid>? homes = null;
        var best = 1f;
        string? bestRule = null;
        EntityUid? spent = null;
        var owners = 0;
        var fine = false;
        float? mildest = null;
        string? mildestRule = null;
        WGContractorPrototype? refusedBy = null;

        foreach (var contractor in _proto.EnumeratePrototypes<WGContractorPrototype>())
        {
            // A members-only contractor sets no prices for anyone outside its companies.
            if (contractor.Companies.Count > 0 && (company == null || !contractor.Companies.Any(c => c.Id == company)))
                continue;

            var home = station != null && contractor.HomeServices.Contains(ev.Kind)
                       && (homes ??= ContractorHomes()).TryGetValue(contractor.ID, out var at) && at == station;
            if (!home && !contractor.TradeServices.Contains(ev.Kind))
                continue;

            var name = Loc.GetString(contractor.Name);
            var rank = RankWith(holder, contractor.ID);
            if (rank.Discount > 0 && 1f - rank.Discount < best)
            {
                best = 1f - rank.Discount;
                bestRule = Loc.GetString("wg-contract-price-rule", ("rank", Loc.GetString(rank.Name)), ("contractor", name));
            }

            if (!home)
                continue;

            if (contractor.ID == _shortHanded && _shortHandedHelped.Contains(holder) && 1f - Table.ShortHandedDiscount < best)
            {
                best = 1f - Table.ShortHandedDiscount;
                bestRule = Loc.GetString("wg-contract-price-short-handed", ("contractor", name));
            }

            owners++;
            if (rank.Refused && contractor.Refuses)
                refusedBy ??= contractor;
            else if (rank.Discount >= 0)
                fine = true;
            else if (mildest == null || 1f - rank.Discount < mildest)
            {
                mildest = 1f - rank.Discount;
                mildestRule = Loc.GetString("wg-contract-price-surcharge", ("rank", Loc.GetString(rank.Name)), ("contractor", name));
            }
        }

        if (ev.Kind == WGShipServiceKind.Vending && _saleDay is { } sale && station != null
            && (homes ??= ContractorHomes()).TryGetValue(sale, out var saleHome) && saleHome == station && 1f - Table.SaleDiscount < best)
        {
            best = 1f - Table.SaleDiscount;
            bestRule = Loc.GetString("wg-contract-price-sale-day", ("station", StationName(saleHome)));
        }

        if (ev.BasePrice > 0 && Chit(ev.Customer, holder, station, ev.Kind, homes ??= ContractorHomes(), ev.BasePrice) is { } chit)
        {
            var share = ChitShare(chit.Comp, ev.BasePrice);
            if (chit.Comp.Reusable)
            {
                // A loyalty card is kept, and goes on top of whatever else comes off: a Partner's rank rate included.
                best *= 1f - share;
                bestRule = bestRule == null
                    ? Loc.GetString("wg-contract-price-card")
                    : Loc.GetString("wg-contract-price-and-card", ("rule", bestRule));
            }
            else if (1f - share < best)
            {
                best = 1f - share;
                bestRule = Loc.GetString("wg-contract-price-chit");
                spent = chit;
            }
        }

        // Bad standing at the station isn't bought off: the refused stay refused on a sale day or with a chit in hand, and
        // a surcharge is paid before any discount comes off it.
        if (owners > 0 && !fine)
        {
            if (mildest is { } surcharge)
            {
                best *= surcharge;
                if (best >= 1f)
                    bestRule = mildestRule;
            }
            else if (refusedBy != null)
            {
                ev.Refusal = Loc.GetString("wg-contract-price-refused", ("contractor", Loc.GetString(refusedBy.Name)));
                return;
            }
        }

        if (bestRule == null)
            return;

        ev.Multiplier = best < 1f ? Math.Min(ev.Multiplier, best) : Math.Max(ev.Multiplier, best);
        ev.Rule = bestRule;
        ev.Spent = spent;
    }

    /// <summary>
    /// Why a hull is not sold to a buyer: a contractor sells it only to those with so much standing with it. Null when it
    /// is sold to them, or to anyone.
    /// </summary>
    public string? HullLocked(EntityUid buyer, string vessel)
    {
        foreach (var contractor in _proto.EnumeratePrototypes<WGContractorPrototype>())
        {
            if (!contractor.Hulls.TryGetValue(vessel, out var needed))
                continue;

            if (HolderOf(buyer) is not { } holder || Standing(holder, contractor.ID) < needed)
                return Loc.GetString("wg-contract-hull-locked", ("rank", Loc.GetString(RankName(RankOf(needed)))),
                    ("contractor", Loc.GetString(contractor.Name)));
        }

        return null;
    }

    /// <summary>
    /// The shop chit the customer holds that takes most off this price, if any: one for this station's shops and this
    /// kind of service, or a note for this kind anywhere. A bound card works for its holder alone; a kept card wins a tie.
    /// A chit already spent this tick, waiting to be deleted, takes nothing off.
    /// </summary>
    private Entity<WGContractChitComponent>? Chit(EntityUid customer, WGContractHolder holder, EntityUid? station, WGShipServiceKind kind,
        Dictionary<string, EntityUid> homes, int basePrice)
    {
        Entity<WGContractChitComponent>? best = null;
        var bestShare = 0f;
        foreach (var held in _hands.EnumerateHeld(customer))
        {
            if (!TryComp<WGContractChitComponent>(held, out var chit) || !_proto.TryIndex(chit.Contractor, out var contractor)
                || chit.Holder is { } bound && bound != holder
                || TerminatingOrDeleted(held) || EntityManager.IsQueuedForDeletion(held))
                continue;

            var kinds = chit.Kinds.Count > 0 ? chit.Kinds : contractor.HomeServices;
            if (!kinds.Contains(kind)
                || !chit.Anywhere && (station == null || !homes.TryGetValue(contractor.ID, out var home) || home != station))
                continue;

            var share = ChitShare(chit, basePrice);
            if (best == null || share > bestShare || share == bestShare && chit.Reusable && !best.Value.Comp.Reusable)
            {
                best = (held, chit);
                bestShare = share;
            }
        }

        return best;
    }

    /// <summary>The share of a price a chit takes off: its discount, up to its cap in thalers.</summary>
    private static float ChitShare(WGContractChitComponent chit, int basePrice)
    {
        return basePrice > 0 ? Math.Min(chit.Discount, (float) chit.MaxOff / basePrice) : 0f;
    }
}
