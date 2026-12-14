using Robust.Shared.Serialization;

namespace Content.Shared._WG.ShipCommand;

/// <summary>Sent by a vending menu when it fills, asking what its viewer pays at this machine.</summary>
[Serializable, NetSerializable]
public sealed class WGVendorTermsRequestMessage : BoundUserInterfaceMessage;

/// <summary>
/// The viewer's own prices at a vending machine, for the items that differ from the list, and why in words: a rank's
/// rate, a surcharge, a shop chit, a commanded ship's rule, or that the machine won't serve them.
/// </summary>
[Serializable, NetSerializable]
public sealed class WGVendorTermsMessage(Dictionary<string, int> prices, string? notice) : BoundUserInterfaceMessage
{
    public readonly Dictionary<string, int> Prices = prices;
    public readonly string? Notice = notice;
}
