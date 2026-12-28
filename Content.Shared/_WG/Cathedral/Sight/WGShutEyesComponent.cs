using Content.Shared.Actions;
using Robust.Shared.GameStates;

namespace Content.Shared._WG.Cathedral.Sight;

/// <summary>On everybody on the Shard: they can shut their eyes there, and see it as it is sung.</summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class WGShutEyesComponent : Component
{
    /// <summary>Only players have it: nobody else's side may know of it.</summary>
    public override bool SendOnlyToOwner => true;

    [DataField, AutoNetworkedField]
    public bool Shut;

    /// <summary>They are of the Choir, or dead: it costs them nothing, and they see everyone.</summary>
    [DataField, AutoNetworkedField]
    public bool Theirs;

    [DataField, AutoNetworkedField]
    public EntityUid? Action;

    /// <summary>For whoever can't hold Drift: when their eyes open by themselves, and from when they can shut them again.</summary>
    [ViewVariables]
    public TimeSpan Opens, Rested;

    /// <summary>For whoever has them shut by nature: when they shut again, if something has made them look up.</summary>
    [ViewVariables]
    public TimeSpan? Glimpses;
}

/// <summary>Raised on somebody who shuts their eyes or opens them.</summary>
public sealed partial class WGCathedralShutEyesActionEvent : InstantActionEvent;
