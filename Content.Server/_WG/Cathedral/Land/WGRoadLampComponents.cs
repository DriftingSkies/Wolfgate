using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Cathedral.Land;

/// <summary>On the Shard's ground: the lamps of its roads, and which stretches of them are dark.</summary>
[RegisterComponent, Access(typeof(WGRoadLampSystem))]
public sealed partial class WGRoadLampsComponent : Component
{
    /// <summary>What may come up where a road is dark.</summary>
    [DataField]
    public List<EntProtoId> Comes = new();

    /// <summary>What a lamplighter carries.</summary>
    [DataField]
    public EntProtoId Pole = "WGChandlerPole";

    /// <summary>The roads, in the plan's order.</summary>
    [ViewVariables]
    public WGLitRoad[] Roads = Array.Empty<WGLitRoad>();

    /// <summary>Whether each squad's round was on a dark stretch at the last look. Whoever was there as the lamps went out walks on.</summary>
    [ViewVariables]
    public readonly Dictionary<int, bool> Inside = new();
}

/// <summary>The lamps of one road.</summary>
public sealed class WGLitRoad
{
    public required WGCathedralRoad Road;

    /// <summary>The lamps along it from the church outward, each with the point of the road's middle that it stands by.</summary>
    public readonly List<(EntityUid Lamp, int At)> Row = new();

    /// <summary>Lamps on the ring and elsewhere that are nearer to this road than to any other.</summary>
    public readonly List<EntityUid> Others = new();

    /// <summary>Its dark stretches, from one point of its middle to another.</summary>
    public readonly List<(int From, int To)> Dark = new();

    /// <summary>One of its lamps is out or broken.</summary>
    public bool Worn;

    /// <summary>Since when there has been a lamp to light, and who is seeing to it.</summary>
    public TimeSpan? Since;
    public EntityUid? Lighter;

    /// <summary>When something can next come up out of the dark.</summary>
    public TimeSpan Stirs;
}

/// <summary>On one of the Shard's people who has stepped out of their line to light a road's lamps again.</summary>
[RegisterComponent, Access(typeof(WGRoadLampSystem))]
public sealed partial class WGRoadLighterComponent : Component
{
    [ViewVariables]
    public int Road;

    /// <summary>The lamp they are going to, and where they stand to light it.</summary>
    [ViewVariables]
    public EntityUid? Lamp;

    [ViewVariables]
    public EntityCoordinates Stand;

    /// <summary>What they carry.</summary>
    [ViewVariables]
    public EntityUid? Pole;

    /// <summary>When the lamp will be lit, once they are at it or while nobody sees them.</summary>
    [ViewVariables]
    public TimeSpan? Lights;

    /// <summary>Since when somebody has kept them from it.</summary>
    [ViewVariables]
    public TimeSpan? Held;

    /// <summary>They were stopped, and sit by the road until then.</summary>
    [ViewVariables]
    public TimeSpan? Sits;

    public int Revision;
}

/// <summary>On one of the Remade that came up out of the dark on a road. It goes for nobody who stands in the light.</summary>
[RegisterComponent, Access(typeof(WGRoadLampSystem))]
public sealed partial class WGOutOfTheDarkComponent : Component
{
    [ViewVariables]
    public int Road;

    /// <summary>When it next finds out where somebody is.</summary>
    [ViewVariables]
    public TimeSpan Finds;

    /// <summary>Those who have hurt it from the light, and until when it goes for them there.</summary>
    [ViewVariables]
    public readonly Dictionary<EntityUid, TimeSpan> Stung = new();
}
