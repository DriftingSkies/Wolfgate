using Content.Shared._WG.Cathedral.Land;

namespace Content.Shared._WG.Cathedral.Laws;

/// <summary>
/// One stem of the office: the four parts, the octave under the basses, what holds the chord, the one who hums on the road,
/// and what is sung in place of all of it once the alarm is rung.
/// </summary>
public enum WGSongStem : byte
{
    Soprano,
    Alto,
    Tenor,
    Bass,
    Profondo,
    Organ,
    Road,
    Wrath,
}

/// <summary>
/// The song of the Shard: three settings of two breaths each, one after the other by the clock, so that everybody on it
/// hears the same bar. Pure functions, for both sides.
/// </summary>
public static class WGCathedralSong
{
    /// <summary>Seconds in a setting: two breaths.</summary>
    public const double Length = WGCathedralBreath.Length * 2;

    public const int Settings = 3, Stems = 8;

    /// <summary>Seconds in which the office breaks off when the alarm is rung, and after which the men come in: the bell has that long to itself.</summary>
    public const float BreaksOff = 0.8f, Bare = 8f;

    /// <summary>The Drift from which a visitor's own part begins to be heard, and at which nothing is missing any more.</summary>
    private const float PartFrom = 20f, PartWhole = 90f;

    /// <summary>Which setting is being sung, and how far into it they are.</summary>
    public static (int Setting, double Into) At(TimeSpan now)
    {
        var into = now.TotalSeconds % Length;
        return ((int) (Math.Floor(now.TotalSeconds / Length) % Settings), into);
    }

    /// <summary>Loudness of each stem at a place, 0 to 1.</summary>
    /// <param name="gains">One place for each <see cref="WGSongStem"/>.</param>
    /// <param name="place">The kind of place.</param>
    /// <param name="index">Which chapel or floor.</param>
    /// <param name="distance">Tiles from the middle of the church.</param>
    /// <param name="filled">How full the pews are, 0 to 1.</param>
    /// <param name="silent">The sides of the choir that don't sing.</param>
    /// <param name="alarm">The alarm has been rung.</param>
    public static void Levels(Span<float> gains, WGCathedralPlace place, int index, float distance, float filled = 0.25f, WGChoirSides silent = WGChoirSides.None,
        bool alarm = false)
    {
        // The road, the chapels and the villages sing by themselves; what comes from the church comes from its choir.
        var choir = place is WGCathedralPlace.Church or WGCathedralPlace.Steeple or WGCathedralPlace.Crypts or WGCathedralPlace.Fields;
        if (alarm)
        {
            // Everybody stops where they are and sings the alarm, and nothing else is heard with it.
            gains.Clear();
            gains[(int) WGSongStem.Wrath] = choir && silent == WGChoirSides.Both ? 0f : Wrath(place, index, Far(distance, filled));
            return;
        }

        From(gains, place, index, distance, filled);
        if (silent == WGChoirSides.None || !choir)
            return;

        if ((silent & WGChoirSides.Left) != 0)
            gains[(int) WGSongStem.Tenor] = gains[(int) WGSongStem.Soprano] = 0f;
        if ((silent & WGChoirSides.Right) != 0)
            gains[(int) WGSongStem.Bass] = gains[(int) WGSongStem.Alto] = gains[(int) WGSongStem.Profondo] = 0f;
        if (silent == WGChoirSides.Both)
            gains[(int) WGSongStem.Organ] = 0f;
    }

    /// <summary>From the church it carries a long way over open ground, and further the more there are.</summary>
    private static float Far(float distance, float filled) => MathF.Exp(-Math.Max(0f, distance - 50f) / (55f * (0.75f + filled)));

    /// <summary>It is sung to whoever is being looked for, so it is heard everywhere.</summary>
    private static float Wrath(WGCathedralPlace place, int index, float far)
    {
        return place switch
        {
            WGCathedralPlace.Church => 1f,
            WGCathedralPlace.Steeple => MathF.Pow(0.66f, Math.Max(1, index)),
            WGCathedralPlace.Crypts => 0.5f,
            _ => Math.Max(0.45f, 0.9f * far),
        };
    }

    private static void From(Span<float> gains, WGCathedralPlace place, int index, float distance, float filled)
    {
        // The low voices carry furthest.
        var far = Far(distance, filled);
        gains.Clear();
        switch (place)
        {
            case WGCathedralPlace.Church:
                gains.Fill(1f);
                gains[(int) WGSongStem.Organ] = 0.8f;
                gains[(int) WGSongStem.Road] = gains[(int) WGSongStem.Wrath] = 0f;
                return;
            case WGCathedralPlace.Steeple:
                // A third softer with each floor.
                gains.Fill(MathF.Pow(0.66f, Math.Max(1, index)));
                gains[(int) WGSongStem.Road] = gains[(int) WGSongStem.Wrath] = 0f;
                return;
            case WGCathedralPlace.Crypts:
                gains[(int) WGSongStem.Bass] = 0.35f;
                gains[(int) WGSongStem.Profondo] = 0.9f;
                gains[(int) WGSongStem.Organ] = 0.2f;
                return;
        }

        gains[(int) WGSongStem.Soprano] = 0.06f * far;
        gains[(int) WGSongStem.Alto] = 0.16f * far;
        gains[(int) WGSongStem.Tenor] = 0.28f * far;
        gains[(int) WGSongStem.Bass] = 0.34f * far;
        gains[(int) WGSongStem.Profondo] = 0.40f * far;
        gains[(int) WGSongStem.Organ] = 0.20f * far;
        switch (place)
        {
            case WGCathedralPlace.Road:
                gains[(int) WGSongStem.Road] = 0.8f;
                break;
            case WGCathedralPlace.Village:
                gains[(int) WGSongStem.Alto] = Math.Max(gains[(int) WGSongStem.Alto], 0.3f);
                gains[(int) WGSongStem.Tenor] = Math.Max(gains[(int) WGSongStem.Tenor], 0.3f);
                gains[(int) WGSongStem.Road] = 0.15f;
                break;
            case WGCathedralPlace.Yard:
                gains[(int) WGSongStem.Soprano] = Math.Max(gains[(int) WGSongStem.Soprano], 0.38f);
                break;
            case WGCathedralPlace.Chapel:
                // Each of the six has the keeping of one of them.
                gains[index % 6] = 0.85f;
                gains[(int) WGSongStem.Organ] = Math.Max(gains[(int) WGSongStem.Organ], 0.3f);
                break;
        }
    }

    /// <summary>How much of a visitor's own part they hear, 0 to 1, by their Drift.</summary>
    public static float Missing(float drift)
    {
        return Math.Clamp((drift - PartFrom) / (PartWhole - PartFrom), 0f, 1f);
    }
}
