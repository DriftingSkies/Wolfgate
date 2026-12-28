using Content.Shared._WG.Cathedral.Laws;

namespace Content.Shared._WG.Cathedral.World;

/// <summary>Where the Shard is in its rising.</summary>
public enum WGCathedralPhase : byte
{
    /// <summary>Behind its rift, in the pocket.</summary>
    Under,

    /// <summary>On its way: four bells, then it is there.</summary>
    Tolling,

    /// <summary>In the sector.</summary>
    Up,

    /// <summary>Still in the sector, for five minutes more.</summary>
    Sinking,
}

/// <summary>How long the Shard waits and stays. Pure, so it can be tested without a round.</summary>
public static class WGCathedralClock
{
    /// <summary>How long it stays under before it rises again.</summary>
    /// <param name="proto">The numbers.</param>
    /// <param name="fallen">Primary anchors that have fallen.</param>
    /// <param name="rises">Times it has risen already.</param>
    public static TimeSpan Wait(WGCathedralPrototype proto, int fallen, int rises)
    {
        if (rises == 0)
            return proto.FirstRise;

        var wait = proto.Wait - proto.WaitPerFallen * Math.Max(0, fallen);
        return wait < proto.WaitLeast ? proto.WaitLeast : wait;
    }

    /// <summary>How long it stays up.</summary>
    /// <param name="proto">The numbers.</param>
    /// <param name="fallen">Primary anchors that have fallen.</param>
    /// <param name="filled">How full its pews are, 0 to 1.</param>
    public static TimeSpan Stay(WGCathedralPrototype proto, int fallen, float filled)
    {
        var stay = proto.Stay + proto.StayPerFallen * Math.Max(0, fallen) + proto.StayForPews * Math.Clamp(filled, 0f, 1f);
        return stay > proto.StayMost ? proto.StayMost : stay;
    }

    /// <summary>The first stroke at or after a time: every change of phase falls on one.</summary>
    public static TimeSpan OnStroke(TimeSpan when)
    {
        var stroke = WGCathedralBreath.NextStroke(when);
        return stroke < when ? stroke + TimeSpan.FromSeconds(WGCathedralBreath.Length) : stroke;
    }

    /// <summary>How much of its steeple is still lit, 1 as it arrives to 0 as it goes.</summary>
    public static float Left(TimeSpan now, TimeSpan rose, TimeSpan sinks)
    {
        if (sinks <= rose)
            return 0f;

        return (float) Math.Clamp((sinks - now) / (sinks - rose), 0, 1);
    }
}
