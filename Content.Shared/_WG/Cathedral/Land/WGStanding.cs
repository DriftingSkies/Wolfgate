using System.Linq;
using System.Numerics;
using Content.Shared._WG.Cathedral.Sight;

namespace Content.Shared._WG.Cathedral.Land;

/// <summary>
/// Those who wait round the church to be asked in: one place for each name on the Wall, the nearest to the great door
/// first. A pure function of the tile, the same on both sides.
/// </summary>
public static class WGStanding
{
    /// <summary>Places that are taken before there is a name on the Wall.</summary>
    public const int First = 300;

    /// <summary>Tiles from the middle of the church to the last of them.</summary>
    public const int Reach = 70;

    /// <summary>One tile in this many is a place, until all of those are gone.</summary>
    private const float Apart = 0.25f;

    /// <summary>The church itself, and its great door, from its middle.</summary>
    private static readonly Box2i Church = new(-31, -49, 31, 49);
    private static readonly Vector2 Door = new(0.5f, -51.5f);

    private static Dictionary<Vector2i, int>? _places;

    /// <summary>How many places there are.</summary>
    public static int Most => Places.Count;

    private static Dictionary<Vector2i, int> Places => _places ??= Lay();

    /// <summary>Which place a tile is, from the middle of the church, counted from the great door; null if nobody can stand there.</summary>
    public static int? At(Vector2i tile) => Places.TryGetValue(tile, out var place) ? place : null;

    /// <summary>Whether somebody stands on a tile.</summary>
    /// <param name="tile">The tile, from the middle of the church.</param>
    /// <param name="count">How many wait.</param>
    public static bool Taken(Vector2i tile, int count) => At(tile) is { } place && place < count;

    private static Dictionary<Vector2i, int> Lay()
    {
        var tiles = new List<Vector2i>();
        for (var x = -Reach; x <= Reach; x++)
        for (var y = -Reach; y <= Reach; y++)
        {
            var tile = new Vector2i(x, y);
            if (tile.Length <= Reach && !Church.Contains(tile))
                tiles.Add(tile);
        }

        var places = new Dictionary<Vector2i, int>(tiles.Count);
        foreach (var tile in tiles.OrderBy(tile => WGCathedralSight.Share(tile.X + 91, tile.Y) < Apart ? 0 : 1)
                     .ThenBy(tile => (new Vector2(tile.X + 0.5f, tile.Y + 0.5f) - Door).LengthSquared()).ThenBy(tile => tile.X))
        {
            places[tile] = places.Count;
        }

        return places;
    }
}
