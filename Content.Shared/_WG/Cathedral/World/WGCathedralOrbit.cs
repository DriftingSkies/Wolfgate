using System.Numerics;
using Content.Shared._WG.Cathedral.Laws;

namespace Content.Shared._WG.Cathedral.World;

/// <summary>How much of the Shard hangs in a sky as it comes or goes, each 0 to 1.</summary>
/// <param name="Tip">The steeple, from its point down.</param>
/// <param name="Drop">The shaft of light under it.</param>
/// <param name="Laid">The world, run down from the steeple's foot.</param>
/// <param name="Ring">The dust and the rail of lamps.</param>
/// <param name="Still">1 while it holds its breath, or it would start in the middle of one.</param>
public readonly record struct WGCathedralPose(float Tip, float Drop, float Laid, float Ring, float Still);

/// <summary>
/// The Shard's disc as pure functions of the clock and the light on it, so two crews side by side see the same thing.
/// Lengths are in its radii and angles in radians; x runs right, y up and z toward the viewer.
/// </summary>
public static class WGCathedralOrbit
{
    /// <summary>How far above its equator it is seen from, and how far it leans to the right.</summary>
    public const float Tilt = 0.40f, Roll = 0.13f;

    /// <summary>How high its star stands. A low sun gives a long shadow.</summary>
    private const float SunHeight = 0.18f;

    /// <summary>Seconds it takes to arrive and to leave, and from its arrival to its first breath.</summary>
    public const double Arrives = 40, Leaves = 60, FirstBreath = 2 * WGCathedralBreath.Length - WGCathedralBreath.Stroke;

    /// <summary>How long before it starts to leave it holds its breath: from the last time it stands shut.</summary>
    private const double Holds = WGCathedralBreath.Stroke - Leaves;

    /// <summary>The way to its star, from the bearing it is on in the sky, as the viewer sees it with its lean taken out.</summary>
    public static Vector3 Sun(Vector2 toStar)
    {
        var bearing = toStar.LengthSquared() > 1e-6f ? Vector2.Normalize(toStar) : Vector2.UnitX;
        var (sin, cos) = MathF.SinCos(Roll);
        return Vector3.Normalize(new Vector3(bearing.X * cos - bearing.Y * sin, bearing.X * sin + bearing.Y * cos, SunHeight));
    }

    /// <summary>The same from its own axis, which runs up through the steeple.</summary>
    public static Vector3 OnBody(Vector3 sun)
    {
        var (sin, cos) = MathF.SinCos(Tilt);
        return new Vector3(sun.X, sun.Y * cos + sun.Z * sin, sun.Z * cos - sun.Y * sin);
    }

    /// <summary>The same from its turning ground.</summary>
    public static Vector3 OnGround(Vector3 body, float turn)
    {
        var (sin, cos) = MathF.SinCos(turn);
        return new Vector3(body.X * cos - body.Z * sin, body.Y, body.X * sin + body.Z * cos);
    }

    /// <summary>
    /// How far its ground has turned: a sixth of the way round to a breath, set so that at each stroke the steeple's shadow
    /// lies across the same chapel as it does on the ground.
    /// </summary>
    public static float Turn(TimeSpan now, Vector3 body)
    {
        var breaths = (now.TotalSeconds - WGCathedralBreath.Stroke) / WGCathedralBreath.Length % WGCathedralBreath.Round;
        var turn = (Math.Atan2(-body.X, -body.Z) + breaths * Math.Tau / WGCathedralBreath.Round) % Math.Tau;
        return (float) (turn < 0 ? turn + Math.Tau : turn);
    }

    /// <summary>The longitude on its ground that a chapel stands at.</summary>
    public static float ChapelAt(int road)
    {
        return (WGCathedralBreath.Round - road) % WGCathedralBreath.Round * MathF.Tau / WGCathedralBreath.Round;
    }

    /// <summary>How much of it there is to see.</summary>
    /// <param name="now">The time.</param>
    /// <param name="rose">When it began to come; null where it always was.</param>
    /// <param name="goes">When it begins to go, if it does.</param>
    /// <param name="steeple">Whether its steeple stays when the world goes.</param>
    public static WGCathedralPose Pose(TimeSpan now, TimeSpan? rose, TimeSpan? goes, bool steeple)
    {
        var at = Arrives;
        var still = false;
        if (goes is { } leaving && now >= leaving - TimeSpan.FromSeconds(Holds))
        {
            // The way it came, backwards.
            at = Math.Clamp(Arrives - (now - leaving).TotalSeconds * Arrives / Leaves, 0, Arrives);
            still = true;
        }
        else if (rose is { } arriving)
        {
            var since = (now - arriving).TotalSeconds;
            at = Math.Clamp(since, 0, Arrives);
            still = since < FirstBreath;
        }

        return new WGCathedralPose(
            steeple ? 1f : Smooth(0, 6.4, at),
            steeple ? 1f : Smooth(5.6, 9, at),
            at >= 35 ? 1f : Smooth(6.5, 36.5, at) * 0.985f,
            Smooth(28, Arrives, at),
            still ? 1f : 0f);
    }

    /// <summary>What the shader takes for a chapel: 0 broken, two fifths to 1 as it stands with parts gone, 2 turned.</summary>
    public static float Lamp(WGChapelState state, float whole)
    {
        return state switch
        {
            WGChapelState.Turned => 2f,
            WGChapelState.Stands => 0.4f + 0.6f * Math.Clamp(whole, 0f, 1f),
            _ => 0f,
        };
    }

    private static float Smooth(double from, double to, double at)
    {
        var x = Math.Clamp((at - from) / (to - from), 0, 1);
        return (float) (x * x * (3 - 2 * x));
    }
}
