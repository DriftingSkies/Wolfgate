using Content.Shared._WG.ShipCommand;

namespace Content.Server._WG.ShipCommand;

/// <summary>
/// Raised off a commanded ship when a service prices something for a customer or checks whether to serve them, so
/// other systems can set the terms: a multiplier on the price with the name of what set it, or a refusal.
/// </summary>
[ByRefEvent]
public record struct WGServiceTermsEvent(EntityUid Service, EntityUid Customer, WGShipServiceKind Kind)
{
    /// <summary>The multiplier on the price: below 1 a discount, above 1 a surcharge.</summary>
    public float Multiplier = 1f;

    /// <summary>What set the multiplier, in words, for the log and the customer.</summary>
    public string? Rule;

    /// <summary>Why the customer is turned away, in words, if they are.</summary>
    public string? Refusal;

    /// <summary>The usual price being quoted; 0 when only asking whether to serve.</summary>
    public int BasePrice;

    /// <summary>What the customer holds that set the price and is spent once they pay, such as a shop chit.</summary>
    public EntityUid? Spent;
}

/// <summary>
/// Raised once a customer has paid for a service off a commanded ship, with what it would have cost and what they paid,
/// so whatever lowered the price can be spent.
/// </summary>
[ByRefEvent]
public readonly record struct WGServiceChargedEvent(EntityUid Service, EntityUid Customer, WGShipServiceKind Kind, int BasePrice, int Charged);
