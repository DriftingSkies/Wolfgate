using System.Numerics;
using Content.Shared._WG.Cathedral.Laws;

namespace Content.Shared._WG.Cathedral.Nave;

/// <summary>Which way one of those in the pews looks. They all sit with their faces to the altar.</summary>
public enum WGLook : byte
{
    Ahead,
    Left,
    Right,
}

/// <summary>A visitor in the nave, as those in the pews know them.</summary>
/// <param name="At">Where they are.</param>
/// <param name="Part">The part of the song that is theirs.</param>
/// <param name="Whole">They are so far gone that nothing is missing any more, and nobody waits for them.</param>
/// <param name="Hummed">The breath in which they last came in when it was their turn.</param>
public readonly record struct WGNaveVisitor(Vector2 At, WGSongPart Part, bool Whole, long Hummed);

/// <summary>The nave and the choir of the great church, and what goes on in them by the clock. Pure functions, for both sides.</summary>
public static class WGCathedralNave
{
    /// <summary>Seats that count, and those among them that are filled when a round begins.</summary>
    public const int Seats = 120, AtFirst = 30;

    /// <summary>Between two strokes in the nave while one hand does the work of two, and how long each lasts.</summary>
    public const double Third = WGCathedralBreath.Length / 3, Lasts = WGCathedralBreath.Length - WGCathedralBreath.Stroke;

    /// <summary>Seconds into somebody's turn that the heads begin to come round, and over which they do and go back.</summary>
    private const double Waits = 1, Straggle = 0.5, Back = 0.1;

    /// <summary>How long they sing the close for.</summary>
    public static readonly TimeSpan Close = TimeSpan.FromSeconds(24);

    /// <summary>Whether a place, measured from the middle of the church, is in the nave, the choir or the sanctuary.</summary>
    public static bool Contains(Vector2 at)
    {
        return at is { X: >= -9.5f and <= 9.5f, Y: >= -33.5f and < 25.5f }
            || at is { X: >= -7.5f and <= 7.5f, Y: >= 25.5f and < 28.5f }
            || at is { X: >= -5.5f and <= 5.5f, Y: >= 28.5f and < 31.5f };
    }

    /// <summary>Whether it is one of the strokes that only the nave has, three to a breath, the last of them the world's own.</summary>
    public static bool Held(TimeSpan now)
    {
        return WGCathedralBreath.At(now) % Third >= Third - Lasts;
    }

    /// <summary>Which way somebody in the pews looks: to whoever has the next part, until they come in with it.</summary>
    /// <param name="seat">Where they sit.</param>
    /// <param name="visitors">Everyone in the nave with a part to sing.</param>
    /// <param name="now">The time.</param>
    /// <param name="late">How slow this one is, 0 to 1.</param>
    public static WGLook Look(Vector2 seat, IReadOnlyList<WGNaveVisitor> visitors, TimeSpan now, float late)
    {
        // Nobody turns out of turn, and between two turns nobody has had time to turn back at once either.
        if (WGCathedralBreath.Turn(now - TimeSpan.FromSeconds(Waits + Straggle * late)) is not { } part
            || WGCathedralBreath.Turn(now - TimeSpan.FromSeconds(Back * late)) != part)
            return WGLook.Ahead;

        var breath = WGCathedralBreath.Count(now);
        var nearest = float.MaxValue;
        var look = WGLook.Ahead;
        foreach (var visitor in visitors)
        {
            if (visitor.Part != part || visitor.Whole || visitor.Hummed == breath)
                continue;

            var off = visitor.At - seat;
            if (off.LengthSquared() >= nearest)
                continue;

            nearest = off.LengthSquared();
            // Straight in front of them there is nothing to turn for.
            look = off.Y > 0f && MathF.Abs(off.X) < 0.75f ? WGLook.Ahead : off.X < 0f ? WGLook.Left : WGLook.Right;
        }

        return look;
    }
}
