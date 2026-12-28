using Robust.Shared.GameStates;

namespace Content.Shared._WG.Cathedral.Laws;

/// <summary>
/// On a light that somebody has brought to the Shard: it is the colour of the lamps there for as long as nobody has noticed
/// them, and its own once somebody has. Each client colours it, since most lights that are carried don't tell theirs.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class WGAgreedLightComponent : Component
{
    /// <summary>The colour of every lamp on the Shard.</summary>
    public static readonly Color Amber = Color.FromHex("#D8A86A");

    /// <summary>The light's own colour.</summary>
    [DataField, AutoNetworkedField]
    public Color Own = Color.White;

    /// <summary>It is the colour of the lamps now.</summary>
    [DataField, AutoNetworkedField]
    public bool Agrees;

    /// <summary>What colour it is now.</summary>
    public Color Shown => Agrees ? Amber : Own;
}
