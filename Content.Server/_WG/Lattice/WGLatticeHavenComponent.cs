namespace Content.Server._WG.Lattice;

/// <summary>
/// A haven from the Lattice's end. On an anchor, it keeps holding after the Unstringing as a mobile relay does, with no
/// fuel. On an anchor or a grid, the grid it stands on is spared the dark after Tacet.
/// </summary>
[RegisterComponent]
public sealed partial class WGLatticeHavenComponent : Component;
