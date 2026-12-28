using Content.Shared._FarHorizons.StarSystem.Helpers;

namespace Content.Shared._FarHorizons.StarSystem;

public abstract partial class SharedStarSystemMapSystem
{
    /// <summary>A map's star system with the planets added to it since; null for a map without one.</summary>
    protected PlanetarySystem? WgBuildWithExtras(StarSystemMapComponent map)
    {
        if (map.System is not { } id || BuildPlanetarySystem(id) is not { } system)
            return null;

        foreach (var extra in map.WgExtraPlanets)
        {
            if (_protoMan.TryIndex(extra.Type, out var type))
                system.Planets.Add(new Planet(type, _protoMan, extra.Position));
        }

        return system;
    }
}
