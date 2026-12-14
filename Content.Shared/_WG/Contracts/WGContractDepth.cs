using Content.Shared._WG.Encounters;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._WG.Contracts;

/// <summary>
/// An optional extra shown on the offer. Each one met pays its share of the reward on top, so a contract's pay is graded
/// instead of pass or fail.
/// </summary>
[ImplicitDataDefinitionForInheritors]
public abstract partial class WGContractBonus
{
    /// <summary>Share of the reward added when it is met.</summary>
    [DataField]
    public float Pay = 0.1f;
}

/// <summary>Finished inside a share of the time allowed.</summary>
public sealed partial class WGContractBonusFast : WGContractBonus
{
    [DataField]
    public float Share = 0.5f;
}

/// <summary>No member of the crew died while it ran.</summary>
public sealed partial class WGContractBonusNoDeaths : WGContractBonus;

/// <summary>Every piece of its cargo arrived without a scratch. Needs cargo that can take damage, such as fragile parcels.</summary>
public sealed partial class WGContractBonusIntact : WGContractBonus;

/// <summary>
/// A complication rolled in secret when the contract is taken. The offer only says one may happen; if it fires, the
/// holder is told and it pays extra. A contract rolls at most one.
/// </summary>
[ImplicitDataDefinitionForInheritors]
public abstract partial class WGContractTwist
{
    /// <summary>The chance it is rolled when the contract is taken.</summary>
    [DataField]
    public float Chance = 0.25f;

    /// <summary>Share of the reward added if it fires.</summary>
    [DataField]
    public float Pay = 0.25f;

    /// <summary>What the holder is told when it fires, with the contract's title as <c>title</c>.</summary>
    [DataField(required: true)]
    public LocId Message;
}

/// <summary>Where an ambush waits.</summary>
public enum WGContractTwistPlace : byte
{
    /// <summary>The work's own site: a rival crew at the salvage, or friends of the target.</summary>
    Site,

    /// <summary>The station the cargo goes to: the drop-off is an ambush.</summary>
    Destination,
}

/// <summary>Hostile ships waiting where the work leads, which come in once the crew is close.</summary>
public sealed partial class WGContractTwistAmbush : WGContractTwist
{
    /// <summary>The ships that come in; none for more of the contract's own target, its friends.</summary>
    [DataField]
    public ProtoId<WGEncounterPrototype>? Encounter;

    [DataField]
    public WGContractTwistPlace At = WGContractTwistPlace.Site;

    /// <summary>Metres from the place the crew must come before it fires.</summary>
    [DataField]
    public float Range = 2500f;

    /// <summary>Metres from the place the ships come in from.</summary>
    [DataField]
    public float Distance = 1500f;
}

/// <summary>Traps aboard the wreck, set off when the crew first boards it.</summary>
public sealed partial class WGContractTwistTrap : WGContractTwist
{
    [DataField(required: true)]
    public List<WGContractSpawn> Spawns = new();
}

/// <summary>
/// Someone else who would take the delivery instead: bring it to their station rather than the client's for more pay,
/// at a cost in the client's standing. The choice is made at hand-in, by where the cargo is taken.
/// </summary>
[DataDefinition]
public sealed partial class WGContractRivalBuyer
{
    [DataField(required: true)]
    public ProtoId<WGContractorPrototype> Contractor;

    /// <summary>What they pay, against the reward.</summary>
    [DataField]
    public float Pay = 1.3f;

    /// <summary>Standing lost with the client for selling to them.</summary>
    [DataField]
    public int Cost = 200;
}

/// <summary>
/// No waypoint at first: the target is known only to lie somewhere in a wide circle, and sightings narrow it as the
/// clock runs, until it is pinned down.
/// </summary>
[DataDefinition]
public sealed partial class WGContractClues
{
    /// <summary>The first circle's radius, in metres.</summary>
    [DataField]
    public float Radius = 6000f;

    /// <summary>Minutes between sightings.</summary>
    [DataField]
    public float Every = 4f;

    /// <summary>What each sighting leaves of the circle's radius.</summary>
    [DataField]
    public float Shrink = 0.5f;

    /// <summary>The radius in metres below which the target is pinned down and its waypoint given.</summary>
    [DataField]
    public float Exact = 600f;
}

/// <summary>A bonus objective as the board shows it: its terms, and once the contract is under way, how it stands.</summary>
[Serializable, NetSerializable]
public sealed record WGContractBonusView(string Text, WGContractBonusState State);

[Serializable, NetSerializable]
public enum WGContractBonusState : byte
{
    /// <summary>Not settled yet, or still possible.</summary>
    Open,

    /// <summary>Met.</summary>
    Met,

    /// <summary>Lost: it can no longer be met.</summary>
    Lost,
}

/// <summary>
/// Several objectives in turn, each a stage with its own site, waypoint and share of the pay: sweep to find, inspect to
/// confirm, a bounty to act, a recovery to bring it home. Each stage's share is paid as it is done.
/// </summary>
public sealed partial class WGContractStages : WGContractObjective
{
    [DataField(required: true)]
    public List<WGContractStage> Stages = new();
}

/// <summary>One stage of a staged contract.</summary>
[DataDefinition]
public sealed partial class WGContractStage
{
    /// <summary>What the board calls the stage: "Find the wreck".</summary>
    [DataField(required: true)]
    public LocId Name;

    [DataField(required: true)]
    public WGContractObjective Objective = default!;

    /// <summary>Share of the reward paid when it is done; none for an even split of what the other stages leave.</summary>
    [DataField]
    public float Pay;
}

/// <summary>A stage as the board shows it: its name and the share of the pay it brings.</summary>
[Serializable, NetSerializable]
public sealed record WGContractStageView(string Name, int Percent);
