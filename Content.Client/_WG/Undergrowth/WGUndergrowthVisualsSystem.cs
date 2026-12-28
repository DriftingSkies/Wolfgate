using System.Numerics;
using Content.Client._CE.ZLevels.Core;
using Content.Client.Parallax;
using Content.Shared._CE.ZLevels.Core.Components;
using Content.Shared._WG.Undergrowth;
using Content.Shared.Parallax.Biomes;
using Robust.Client.Graphics;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Map.Enumerators;

namespace Content.Client._WG.Undergrowth;

/// <summary>Grows a biome's <see cref="WGUndergrowthComponent"/> plants round the view, from the same noise the server has.</summary>
public sealed partial class WGUndergrowthVisualsSystem : EntitySystem
{
    /// <summary>Tiles to a side of what is grown at once.</summary>
    private const int Side = 8;

    /// <summary>Tiles beyond the view that are grown, and how many more before they go again.</summary>
    private const float Beyond = 3f, Leave = 6f;

    /// <summary>Squares grown in one frame at the most.</summary>
    private const int MostAtOnce = 3;

    /// <summary>How many storeys down can be seen.</summary>
    private const int Storeys = 3;

    [Dependency] private BiomeSystem _biome = default!;
    [Dependency] private CEClientZLevelsSystem _levels = default!;
    [Dependency] private IEyeManager _eye = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private WGUndergrowthSystem _undergrowth = default!;
    [Dependency] private EntityQuery<BiomeComponent> _biomes = default!;
    [Dependency] private EntityQuery<CEZMapComponent> _layers = default!;
    [Dependency] private EntityQuery<MapGridComponent> _grids = default!;

    private readonly Dictionary<(EntityUid Map, Vector2i Square), List<EntityUid>> _grown = new();
    private readonly HashSet<EntityUid> _seen = new();
    private readonly List<(EntityUid Map, Vector2i Square)> _gone = new();

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<TileChangedEvent>(OnTileChanged);
    }

    /// <inheritdoc/>
    public override void Shutdown()
    {
        base.Shutdown();
        _grown.Clear();
    }

    private void OnTileChanged(ref TileChangedEvent args)
    {
        if (_grown.Count == 0)
            return;

        // It is grown again from the new floor on the next frame.
        foreach (var change in args.Changes)
        {
            Clear((args.Entity, SharedMapSystem.GetChunkIndices(change.GridIndices, Side)));
        }
    }

    /// <inheritdoc/>
    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);
        _seen.Clear();
        var view = _eye.GetWorldViewbounds().CalcBoundingBox();
        if (_maps.TryGetMap(_eye.CurrentEye.Position.MapId, out var map))
        {
            Look(map.Value, view);
            if (_layers.TryComp(map, out var layer))
            {
                for (var down = 1; down <= Storeys && _levels.TryMapOffset((map.Value, layer), -down, out var below); down++)
                {
                    Look(below, view);
                }
            }
        }

        if (_grown.Count == 0)
            return;

        var keep = view.Enlarged(Beyond + Leave);
        _gone.Clear();
        foreach (var key in _grown.Keys)
        {
            if (!_seen.Contains(key.Map) || !keep.Intersects(Box2.FromDimensions(key.Square * Side, new Vector2(Side))))
                _gone.Add(key);
        }

        foreach (var key in _gone)
        {
            Clear(key);
        }
    }

    /// <summary>Grows some of what a map has in view and hasn't been grown yet.</summary>
    public void Look(EntityUid map, Box2 view)
    {
        if (!_biomes.TryComp(map, out var biome) || !_grids.TryComp(map, out var grid) || !_undergrowth.HasAny(biome.Layers))
            return;

        _seen.Add(map);
        var made = 0;
        var squares = new ChunkIndicesEnumerator(view.Enlarged(Beyond), Side);
        while (made < MostAtOnce && squares.MoveNext(out var square))
        {
            if (_grown.ContainsKey((map, square.Value)))
                continue;

            _grown[(map, square.Value)] = Grow((map, biome, grid), square.Value * Side);
            made++;
        }
    }

    private List<EntityUid> Grow(Entity<BiomeComponent, MapGridComponent> map, Vector2i corner)
    {
        var plants = new List<EntityUid>();
        for (var x = 0; x < Side; x++)
        for (var y = 0; y < Side; y++)
        {
            // A floor that hasn't come yet is grown once it has.
            var tile = corner + new Vector2i(x, y);
            if (!_maps.TryGetTileRef(map, map.Comp2, tile, out var floor) || floor.Tile.IsEmpty
                || !_biome.TryGetEntity(tile, map.Comp1, (map, map.Comp2), out var proto) || !_undergrowth.IsUndergrowth(proto)
                || _maps.GetAnchoredEntities(map, map.Comp2, tile).MoveNext(out _))
                continue;

            plants.Add(SpawnAttachedTo(proto, _maps.GridTileToLocal(map, map.Comp2, tile)));
        }

        return plants;
    }

    private void Clear((EntityUid Map, Vector2i Square) key)
    {
        if (!_grown.Remove(key, out var plants))
            return;

        foreach (var plant in plants)
        {
            Del(plant);
        }
    }
}
