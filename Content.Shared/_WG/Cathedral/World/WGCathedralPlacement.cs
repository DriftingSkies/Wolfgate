using System.Numerics;

namespace Content.Shared._WG.Cathedral.World;

/// <summary>
/// Where the Shard rises. Pure: it is handed points and answers with the spots to try in order, so thousands of
/// sectors can be tried without one being built.
/// </summary>
public static class WGCathedralPlacement
{
    private const int Bearings = 48;
    private const int Distances = 8;

    /// <summary>
    /// Every spot between the two distances that keeps clear of the given points, the one nearest the most deaths
    /// first; any order when nobody has died.
    /// </summary>
    /// <param name="proto">The distances.</param>
    /// <param name="centre">The sector's centre.</param>
    /// <param name="worlds">Every other world.</param>
    /// <param name="stations">Every station and place of interest.</param>
    /// <param name="rifts">Every rift and Rest, and the gate.</param>
    /// <param name="deaths">Where people died, and how much each counts for.</param>
    /// <param name="random">Turns the spots, so no two rounds try the same ones.</param>
    /// <param name="first">A spot to try before any other, if it passes. If it doesn't, those nearest to it come first.</param>
    public static List<Vector2> Spots(WGCathedralPrototype proto, Vector2 centre, IReadOnlyList<Vector2> worlds,
        IReadOnlyList<Vector2> stations, IReadOnlyList<Vector2> rifts, IReadOnlyList<(Vector2 At, float Weight)> deaths,
        System.Random random, Vector2? first = null)
    {
        var spots = new List<(Vector2 At, float Order)>();
        var pull = first ?? Densest(deaths, proto.DeathsTogether);
        var turn = random.NextDouble() * Math.Tau / Bearings;
        for (var b = 0; b < Bearings; b++)
        {
            var bearing = turn + b * Math.Tau / Bearings;
            var way = new Vector2((float) Math.Cos(bearing), (float) Math.Sin(bearing));
            for (var d = 0; d < Distances; d++)
            {
                var at = centre + way * (proto.RiseNearest + (proto.RiseFarthest - proto.RiseNearest) * d / (Distances - 1));
                if (Passes(proto, centre, at, worlds, stations, rifts))
                    spots.Add((at, pull is { } place ? (at - place).Length() : (float) random.NextDouble()));
            }
        }

        spots.Sort((a, b) => a.Order.CompareTo(b.Order));
        var found = new List<Vector2>(spots.Count + 1);
        if (first is { } chosen && Passes(proto, centre, chosen, worlds, stations, rifts))
            found.Add(chosen);
        foreach (var spot in spots)
        {
            found.Add(spot.At);
        }

        return found;
    }

    /// <summary>Whether a spot keeps every distance the Shard has to keep.</summary>
    public static bool Passes(WGCathedralPrototype proto, Vector2 centre, Vector2 at, IReadOnlyList<Vector2> worlds,
        IReadOnlyList<Vector2> stations, IReadOnlyList<Vector2> rifts)
    {
        // A metre of play, so a spot put exactly on a limit isn't lost to rounding.
        var away = (at - centre).Length();
        return away >= proto.RiseNearest - 1f && away <= proto.RiseFarthest + 1f
            && ClearOf(at, worlds, proto.FromWorlds)
            && ClearOf(at, stations, proto.FromStations)
            && ClearOf(at, rifts, proto.FromRifts);
    }

    /// <summary>The place with the most deaths round it, or null if nobody has died.</summary>
    public static Vector2? Densest(IReadOnlyList<(Vector2 At, float Weight)> deaths, float together)
    {
        Vector2? best = null;
        var most = 0f;
        foreach (var (at, _) in deaths)
        {
            var sum = 0f;
            foreach (var other in deaths)
            {
                if ((other.At - at).LengthSquared() <= together * together)
                    sum += other.Weight;
            }

            if (sum <= most)
                continue;

            most = sum;
            best = at;
        }

        return best;
    }

    private static bool ClearOf(Vector2 at, IReadOnlyList<Vector2> points, float distance)
    {
        foreach (var point in points)
        {
            if ((point - at).LengthSquared() < distance * distance)
                return false;
        }

        return true;
    }
}
