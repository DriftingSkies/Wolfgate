using Robust.Shared.Prototypes;

namespace Content.Shared._WG.Contracts;

/// <summary>
/// A career: a line of work a player can follow, such as hauling or salvage. It groups the contract categories it covers,
/// so the board can show one career's work at a time.
/// </summary>
[Prototype("wgContractCareer")]
public sealed partial class WGContractCareerPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField(required: true)]
    public LocId Name;

    /// <summary>The colour of its dot on the board.</summary>
    [DataField]
    public Color Color = Color.White;

    /// <summary>The kinds of contract that are this career's work.</summary>
    [DataField(required: true)]
    public List<WGContractCategory> Categories = new();

    /// <summary>Where it sits in the board's list of careers, lowest first.</summary>
    [DataField]
    public int Order;
}
