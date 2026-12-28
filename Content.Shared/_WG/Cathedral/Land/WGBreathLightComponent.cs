namespace Content.Shared._WG.Cathedral.Land;

/// <summary>A light from below: it comes up as the Shard opens and is out while it is shut. Each client works it out.</summary>
[RegisterComponent]
public sealed partial class WGBreathLightComponent : Component
{
    /// <summary>The light's energy with the world wide open.</summary>
    [DataField]
    public float Energy = 1.5f;
}

/// <summary>A lamp on the Shard whose light has a wedge missing while the steeple's shadow lies over it.</summary>
[RegisterComponent]
public sealed partial class WGHandLampComponent : Component;

/// <summary>A rack of recorders in the crypts: each client draws the little lights on it.</summary>
[RegisterComponent]
public sealed partial class WGCryptShelfComponent : Component;
