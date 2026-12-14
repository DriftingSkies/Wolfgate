namespace Content.Server._WG.TradeGoods.Components;

/// <summary>
/// A look at the hidden markets granted to someone outside the underground companies, such as a contractor's favour:
/// the Market app shows them the Underground tab until it runs out.
/// </summary>
[RegisterComponent]
public sealed partial class WGUndergroundLookComponent : Component
{
    [ViewVariables]
    public TimeSpan Until;
}
