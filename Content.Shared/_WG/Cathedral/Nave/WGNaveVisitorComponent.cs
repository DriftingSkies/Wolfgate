using Content.Shared._WG.Cathedral.Laws;
using Robust.Shared.GameStates;

namespace Content.Shared._WG.Cathedral.Nave;

/// <summary>On a visitor in the nave or the choir who has a part to sing. Everyone is told, because everyone sees where the heads turn.</summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class WGNaveVisitorComponent : Component
{
    [DataField, AutoNetworkedField]
    public WGSongPart Part;

    /// <summary>They have so much Drift that nothing is missing any more.</summary>
    [DataField, AutoNetworkedField]
    public bool Whole;

    /// <summary>The breath in which they last came in on their turn.</summary>
    [DataField, AutoNetworkedField]
    public long Hummed = -1;

    /// <summary>Tiles within which those in the pews have heard them, and until when they look at them for it with open eyes.</summary>
    [DataField, AutoNetworkedField]
    public float Loud;

    [DataField, AutoNetworkedField]
    public TimeSpan Until;
}
