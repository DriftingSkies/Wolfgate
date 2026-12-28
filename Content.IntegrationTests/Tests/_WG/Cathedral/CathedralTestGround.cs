#nullable enable
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Content.IntegrationTests.Pair;
using Content.Server._WG.Cathedral;
using Content.Shared.GameTicking;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>A strip of floor that counts as the Cathedral's ground, for tests to set its working parts on.</summary>
public static class CathedralTestGround
{
    public const int Length = 60;

    /// <summary>
    /// Has every system forget the round before: a server that has run another test keeps what its systems remember, because
    /// the pool only takes the entities away.
    /// </summary>
    public static async Task NewRound(TestPair pair)
    {
        await pair.Server.WaitPost(() => pair.Server.EntMan.EventBus.RaiseEvent(EventSource.Local, new RoundRestartCleanupEvent()));
    }

    /// <summary>Lays one unbroken floor, 60 tiles by 9, from (0, -4).</summary>
    public static EntityUid Create(IEntityManager em, ITileDefinitionManager tiles, MapId map)
    {
        var maps = em.System<SharedMapSystem>();
        var grid = maps.CreateGridEntity(map);
        var floor = new Tile(tiles["Plating"].TileId);
        var laid = new List<(Vector2i, Tile)>();
        for (var x = 0; x < Length; x++)
        {
            for (var y = -4; y <= 4; y++)
                laid.Add((new Vector2i(x, y), floor));
        }

        maps.SetTiles(grid.Owner, grid.Comp, laid);
        em.AddComponent<WGCathedralGridComponent>(grid.Owner);
        return grid.Owner;
    }

    /// <summary>Sets something down in the middle of a tile.</summary>
    public static EntityUid Put(IEntityManager em, EntityUid grid, string proto, int x, int y)
    {
        return em.SpawnAttachedTo(proto, new EntityCoordinates(grid, new Vector2(x + 0.5f, y + 0.5f)));
    }
}
