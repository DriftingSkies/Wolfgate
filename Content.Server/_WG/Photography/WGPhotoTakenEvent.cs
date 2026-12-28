using Robust.Shared.Map;

namespace Content.Server._WG.Photography;

/// <summary>Raised broadcast as a camera puts out a photograph.</summary>
/// <param name="At">The middle of the square it shows.</param>
/// <param name="Tiles">How many tiles that is across.</param>
[ByRefEvent]
public readonly record struct WGPhotoTakenEvent(EntityUid Camera, EntityUid User, MapCoordinates At, int Tiles, EntityUid Photo);
