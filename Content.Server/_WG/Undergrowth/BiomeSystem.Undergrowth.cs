using Content.Shared._WG.Undergrowth;

namespace Content.Server.Parallax;

/// <summary>Leaves the plants that are only looked at to the clients.</summary>
public sealed partial class BiomeSystem
{
    [Dependency] private WGUndergrowthSystem _wgUndergrowth = default!;
}
