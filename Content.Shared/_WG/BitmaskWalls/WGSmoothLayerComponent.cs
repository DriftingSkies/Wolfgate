namespace Content.Shared._WG.BitmaskWalls;

/// <summary>A second layer of a bitmask wall, such as the panes of a window: a picture for each set of sides it joins on, and a few to choose from.</summary>
[RegisterComponent]
public sealed partial class WGSmoothLayerComponent : Component
{
    /// <summary>The layer's name in the sprite.</summary>
    [DataField]
    public string Layer = "panes";

    /// <summary>What its states begin with. The rest is which of the variants it is, a dash, and the sides: "panes2-12".</summary>
    [DataField(required: true)]
    public string Base = string.Empty;

    [DataField]
    public int Variants = 1;

    /// <summary>The end of its state as it stands.</summary>
    [ViewVariables]
    public string Joins = "0-0";
}
