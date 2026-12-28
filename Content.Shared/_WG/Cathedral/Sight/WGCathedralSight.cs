using System.Numerics;

namespace Content.Shared._WG.Cathedral.Sight;

/// <summary>
/// The two of everything on the Shard: the world as it is, and as it is sung. How much of the second somebody sees is a
/// number from 0 to 1, and each thing turns at its own point of it. Pure functions, the same on the server and a client.
/// </summary>
public static class WGCathedralSight
{
    /// <summary>The Drift from which it begins to come through, and at which it is whole.</summary>
    public const float From = 50f, Whole = 90f;

    /// <summary>What a second of shut eyes costs in Drift, and the most they bring a head to.</summary>
    public const float Costs = 0.5f, Most = 95f;

    /// <summary>How much of it somebody has to see to use a door that is only sung, and the Drift that costs.</summary>
    public const float Doors = 0.25f, DoorCosts = 5f;

    /// <summary>The least and the most of it at which anything turns.</summary>
    private const float First = 0.1f, Last = 0.9f;

    /// <summary>Tiles across a patch of ground that turns together.</summary>
    private const float Patch = 4.5f;

    /// <summary>How much somebody sees of the world as it is sung.</summary>
    /// <param name="drift">The Drift in their head.</param>
    /// <param name="shut">Their eyes are shut.</param>
    /// <param name="carries">The song carries where they are.</param>
    public static float Of(float drift, bool shut, bool carries)
    {
        if (!carries)
            return 0f;

        return shut ? 1f : Math.Clamp((drift - From) / (Whole - From), 0f, 1f);
    }

    /// <summary>The point at which a thing turns, by its number on the network, so that everyone sees the same ones turned.</summary>
    public static float Point(int entity)
    {
        return First + (Last - First) * Share(entity, 7919);
    }

    /// <summary>Which of so many something is, by its number on the network.</summary>
    public static int Pick(int entity, int of)
    {
        return Math.Min(of - 1, (int) (Share(entity, 104729) * of));
    }

    /// <summary>The point at which a tile of the ground turns. The ground comes up in patches.</summary>
    public static float Ground(Vector2i tile)
    {
        var at = new Vector2(tile.X, tile.Y) / Patch;
        var x = (int) MathF.Floor(at.X);
        var y = (int) MathF.Floor(at.Y);
        var u = Smooth(at.X - x);
        var v = Smooth(at.Y - y);
        var low = Share(x, y) * (1f - u) + Share(x + 1, y) * u;
        var high = Share(x, y + 1) * (1f - u) + Share(x + 1, y + 1) * u;
        var patch = low * (1f - v) + high * v;
        // The middle of a patch is seldom at either end of the scale, so it is drawn out, and its edge is ragged.
        return First + (Last - First) * Math.Clamp((patch - 0.5f) * 1.5f + 0.5f + (Share(tile.X, tile.Y) - 0.5f) * 0.2f, 0f, 1f);
    }

    /// <summary>A number from 0 to 1 for a pair of numbers, the same every time.</summary>
    public static float Share(int x, int y)
    {
        unchecked
        {
            var hash = (uint) x * 374761393u + (uint) y * 668265263u + 974711u;
            hash = (hash ^ (hash >> 13)) * 1274126177u;
            hash = (hash ^ (hash >> 16)) * 2246822519u;
            return ((hash ^ (hash >> 15)) & 0xffffff) / 16777216f;
        }
    }

    private static float Smooth(float x) => x * x * (3f - 2f * x);
}
