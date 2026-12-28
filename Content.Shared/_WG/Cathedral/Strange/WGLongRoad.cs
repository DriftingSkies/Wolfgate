using System.Numerics;

namespace Content.Shared._WG.Cathedral.Strange;

/// <summary>
/// The road that begins again for whoever runs on it. Its stretch is three thirds that are the same to the tile, so that
/// somebody who is moved by one of them sees nothing change. Pure functions.
/// </summary>
public static class WGLongRoad
{
    /// <summary>Tiles from the middle of the road within which somebody is on it.</summary>
    public const float Half = 9f;

    /// <summary>Tiles past the middle third's ends that somebody can still be put back from.</summary>
    public const float Spare = 9f;

    /// <summary>How far along the stretch a place is, from its near end, and how far off its middle.</summary>
    /// <param name="at">The place, from the middle of the world.</param>
    /// <param name="third">One third of the stretch, along the road and outward.</param>
    /// <param name="from">Tiles from the middle of the world at which it begins.</param>
    public static (float Along, float Off) Where(Vector2 at, Vector2 third, float from)
    {
        var along = Vector2.Normalize(third);
        return (Vector2.Dot(at, along) - from, MathF.Abs(at.X * along.Y - at.Y * along.X));
    }

    /// <summary>Whether somebody is still to be put back if they run on, now that they are this far along.</summary>
    /// <param name="was">Whether they were.</param>
    public static bool Holds(bool was, bool runs, float along, float length)
    {
        // It takes them in its middle, and lets go of whoever has walked out of that or got too far past it.
        return along >= length && along <= length * 2f || was && runs && along >= length - Spare && along <= length * 2f + Spare;
    }

    /// <summary>How many thirds somebody whom it holds is to be moved by as they run: one back, one on, or none.</summary>
    public static int Turn(float along, float length)
    {
        return along > length * 2f ? -1 : along < length ? 1 : 0;
    }
}
