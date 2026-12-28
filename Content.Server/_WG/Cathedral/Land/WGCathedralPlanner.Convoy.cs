using System.Linq;
using System.Numerics;
using Content.Shared._WG.Cathedral.Land;

namespace Content.Server._WG.Cathedral.Land;

public sealed partial class WGCathedralPlanner
{
    /// <summary>Tiles between two of the Convoy's stops, and how far it can go in one where something is in the way, in stops.</summary>
    private const int StopApart = 6, StopsOver = 12;

    /// <summary>How far to either side of the Slipway it may start, in stops.</summary>
    private const int Beside = 12;

    /// <summary>Half the length and half the width of the ground a hull of the Convoy has at each stop.</summary>
    public const int ConvoyHalfLong = 12, ConvoyHalfWide = 7;

    /// <summary>Half the space between the two furrows.</summary>
    private const float Furrows = 3f;

    /// <summary>
    /// Finds the Convoy's way: once round the world outside the chapels, from the Slipway back to it, through nothing that is
    /// there already. The ground of it is laid bare before the woods grow.
    /// </summary>
    private void LayConvoy()
    {
        if (!_full || Array.Find(_plan.Chapels, chapel => chapel.Kind == WGCathedralChapelKind.Slipway) is not { Kind: WGCathedralChapelKind.Slipway } yard)
            return;

        float inner = _radius * 0.7f, outer = _radius * 0.9f;
        const int step = 2;
        var turns = (int) (MathF.Tau * (inner + outer) / 2f / StopApart);
        var rings = (int) ((outer - inner) / step) + 1;
        var first = MathF.Atan2(yard.Centre.Y, yard.Centre.X);

        // How many tiles are laid below and to the left of each, so that a box of them is four sums.
        var size = _radius * 2 + 2;
        var sums = new int[size, size];
        for (var x = 1; x < size; x++)
        for (var y = 1; y < size; y++)
        {
            sums[x, y] = sums[x - 1, y] + sums[x, y - 1] - sums[x - 1, y - 1] + (Laid(new Vector2i(x - 1 - _radius, y - 1 - _radius)) ? 1 : 0);
        }

        var free = new bool[turns, rings];
        for (var a = 0; a < turns; a++)
        for (var r = 0; r < rings; r++)
        {
            free[a, r] = Free(At(a, r), Away(a));
        }

        // From whichever place by the yard is nearest it and can be come back to.
        foreach (var (start, from) in Enumerable.Range(-Beside, Beside * 2 + 1).SelectMany(a => Enumerable.Range(0, rings).Select(r => ((a + turns) % turns, r)))
                     .Where(place => free[place.Item1, place.Item2]).OrderBy(place => (At(place.Item1, place.Item2) - yard.Centre).LengthSquared()))
        {
            if (Round(start, from) is not { } way)
                continue;

            foreach (var (a, r) in way)
            {
                _plan.Convoy.Add(new WGConvoyStop(Tile(At(a, r)), Quarter(Away(a))));
            }

            break;
        }

        for (var i = 0; i < _plan.Convoy.Count; i++)
        {
            var stop = _plan.Convoy[i];
            foreach (var tile in Ground(stop))
            {
                Lay(tile, WGCathedralCell.Track);
            }

            // What it has worn into the ground, wherever it doesn't cross anything.
            var next = _plan.Convoy[(i + 1) % _plan.Convoy.Count].At;
            var way = new Vector2(next.X - stop.At.X, next.Y - stop.At.Y);
            for (var along = 0f; along < way.Length(); along += 0.5f)
            {
                var on = new Vector2(stop.At.X, stop.At.Y) + Vector2.Normalize(way) * along;
                var side = Vector2.Normalize(new Vector2(-way.Y, way.X)) * Furrows;
                foreach (var tile in new[] { Tile(on + side), Tile(on - side) })
                {
                    if (_plan.Cells.GetValueOrDefault(tile, WGCathedralCell.Track) == WGCathedralCell.Track)
                        Lay(tile, WGCathedralCell.Rut, true);
                }
            }
        }

        return;

        Vector2 At(int a, int r) => Out(a) * (inner + r * step);
        Vector2 Out(int a) => new(MathF.Cos(first + MathF.Tau * a / turns), MathF.Sin(first + MathF.Tau * a / turns));
        Vector2 Away(int a) => new(-Out(a).Y, Out(a).X);

        int Sum(int x, int y) => sums[Math.Clamp(x + _radius, 0, size - 1), Math.Clamp(y + _radius, 0, size - 1)];

        bool Free(Vector2 at, Vector2 way)
        {
            var room = Room(new WGConvoyStop(Tile(at), Quarter(way)));
            if (Sum(room.Right, room.Top) - Sum(room.Left, room.Top) - Sum(room.Right, room.Bottom) + Sum(room.Left, room.Bottom) > 0)
                return false;

            // The Long Road has the same three times over within sight of it.
            foreach (var corner in new[] { at, room.BottomLeft, room.TopLeft, room.TopRight, room.BottomRight })
            {
                if (OffLongRoad(corner) < 18f)
                    return false;
            }

            return true;
        }

        // The shortest way round that starts and ends on one ring.
        List<(int, int)>? Round(int start, int from)
        {
            var cost = new float[turns + 1, rings];
            var came = new (int A, int R)[turns + 1, rings];
            for (var a = 0; a <= turns; a++)
            for (var r = 0; r < rings; r++)
            {
                cost[a, r] = float.PositiveInfinity;
            }

            cost[0, from] = 0f;
            for (var a = 1; a <= turns; a++)
            for (var r = 0; r < rings; r++)
            {
                if (!free[(start + a) % turns, r])
                    continue;

                for (var back = 1; back <= Math.Min(StopsOver, a); back++)
                for (var was = Math.Max(0, r - back); was <= Math.Min(rings - 1, r + back); was++)
                {
                    if (float.IsPositiveInfinity(cost[a - back, was]))
                        continue;

                    var here = cost[a - back, was] + (At(start + a, r) - At(start + a - back, was)).Length() + (back - 1) * (back - 1) * 3f + Math.Abs(r - was) * 1.5f;
                    if (here < cost[a, r])
                        (cost[a, r], came[a, r]) = (here, (a - back, was));
                }
            }

            if (float.IsPositiveInfinity(cost[turns, from]))
                return null;

            var way = new List<(int, int)>();
            for (var at = came[turns, from]; at.A > 0; at = came[at.A, at.R])
            {
                way.Add(((start + at.A) % turns, at.R));
            }

            way.Add((start, from));
            way.Reverse();
            return way;
        }
    }

    /// <summary>
    /// Where each of so many hulls stands while the first is at a stop: each at the nearest one behind it where it is clear of
    /// those before it.
    /// </summary>
    public static WGConvoyStop[] Line(IReadOnlyList<WGConvoyStop> way, int head, int hulls)
    {
        var line = new WGConvoyStop[hulls];
        var at = head;
        for (var i = 0; i < hulls; i++)
        {
            for (var back = 0; back < way.Count; back++, at--)
            {
                line[i] = way[(at % way.Count + way.Count) % way.Count];
                if (line.Take(i).All(other => !Room(other).Intersects(Room(line[i]))))
                    break;
            }
        }

        return line;
    }

    /// <summary>The ground that a hull of the Convoy has at a stop, as a box: its right and top edges are not in it.</summary>
    public static Box2i Room(WGConvoyStop stop)
    {
        var half = stop.Quarter % 2 == 0 ? new Vector2i(ConvoyHalfWide, ConvoyHalfLong) : new Vector2i(ConvoyHalfLong, ConvoyHalfWide);
        return new Box2i(stop.At - half, stop.At + half + Vector2i.One);
    }

    /// <summary>The ground that a hull of the Convoy has at a stop.</summary>
    public static IEnumerable<Vector2i> Ground(WGConvoyStop stop)
    {
        var room = Room(stop);
        for (var x = room.Left; x < room.Right; x++)
        for (var y = room.Bottom; y < room.Top; y++)
        {
            yield return new Vector2i(x, y);
        }
    }
}
