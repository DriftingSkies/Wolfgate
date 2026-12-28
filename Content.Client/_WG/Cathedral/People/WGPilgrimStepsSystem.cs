using System.Numerics;
using Content.Client._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.People;
using Robust.Client.GameObjects;
using Robust.Client.Player;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Physics.Components;
using Robust.Shared.Player;
using Robust.Shared.Timing;

namespace Content.Client._WG.Cathedral.People;

/// <summary>
/// The Shard's people walk in step, all of them, by the clock: a foot comes down every half second. Many together make
/// one sound, and all of them rise and sink by a hair with it.
/// </summary>
public sealed partial class WGPilgrimStepsSystem : EntitySystem
{
    /// <summary>Seconds from one footfall to the next.</summary>
    private const double Beat = 0.5;

    /// <summary>Tiles from which feet are heard, and between two feet that sound as one.</summary>
    private const float Reach = 14f, Together = 5f;

    /// <summary>How many it takes to sound like a file, and the most single steps heard at once.</summary>
    private const int Many = 5, MostAlone = 4;

    /// <summary>How far they rise with each step, in tiles.</summary>
    private const float Rise = 1f / 32f;

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private SpriteSystem _sprites = default!;
    [Dependency] private WGCathedralAshSystem _ash = default!;
    [Dependency] private WGPilgrimVisualsSystem _visuals = default!;

    private readonly List<(Vector2 At, float Distance)> _walking = new();
    private readonly List<Vector2> _staves = new();
    private long _beat;

    /// <inheritdoc/>
    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);
        if (_player.LocalEntity is not { } me || !TryComp(me, out TransformComponent? mine))
            return;

        var now = _timing.CurTime;
        var beat = (long) Math.Floor(now.TotalSeconds / Beat);
        var falls = beat != _beat;
        _beat = beat;
        _walking.Clear();
        _staves.Clear();

        var here = _transform.GetWorldPosition(mine);
        var into = (float) (now.TotalSeconds / Beat - beat);
        var pilgrims = EntityQueryEnumerator<WGPilgrimComponent, SpriteComponent, PhysicsComponent, TransformComponent>();
        while (pilgrims.MoveNext(out var uid, out var pilgrim, out var sprite, out var physics, out var xform))
        {
            if (xform.MapID != mine.MapID)
                continue;

            var walks = physics.LinearVelocity.LengthSquared() > 0.6f;
            _sprites.SetOffset((uid, sprite), _visuals.Offset(pilgrim) + new Vector2(0f, walks ? Rise * MathF.Sin(MathF.PI * into) : 0f));
            if (!walks || !falls)
                continue;

            var at = _transform.GetWorldPosition(xform);
            var distance = (at - here).Length();
            if (distance < Reach)
                _walking.Add((at, distance));
            if (pilgrim.Stave && beat % 4 == 0)
                _staves.Add(at);
        }

        if (_staves.Count > 0)
            Tap(mine.MapID, _staves, beat);

        if (falls && _walking.Count > 0 && CompOrNull<WGCathedralLayerComponent>(mine.MapUid)?.Held(now) != true)
            Tread(mine.MapID, beat);
    }

    /// <summary>The beadles' staves on the road, all of them at once, heard from further off than their steps.</summary>
    private void Tap(MapId map, List<Vector2> at, long beat)
    {
        var middle = Vector2.Zero;
        foreach (var stave in at)
        {
            middle += stave / at.Count;
        }

        var param = AudioParams.Default.WithVolume(1f).WithMaxDistance(20f).WithReferenceDistance(4f);
        _audio.PlayStatic(new SoundPathSpecifier($"/Audio/_WG/Cathedral/Shard/tap_{beat / 4 % 3 + 1}.ogg"), Filter.Local(),
            new EntityCoordinates(_maps.GetMapOrInvalid(map), middle), false, param);
        _ash.Jump(new MapCoordinates(middle, map), 1f);
    }

    /// <summary>One footfall for everybody who walks near the listener.</summary>
    private void Tread(MapId map, long beat)
    {
        _walking.Sort((a, b) => a.Distance.CompareTo(b.Distance));
        var alone = 0;
        while (_walking.Count > 0 && alone < MostAlone)
        {
            var first = _walking[0].At;
            var middle = Vector2.Zero;
            var count = 0;
            for (var i = _walking.Count - 1; i >= 0; i--)
            {
                if ((_walking[i].At - first).Length() > Together)
                    continue;

                middle += _walking[i].At;
                count++;
                _walking.RemoveAt(i);
            }

            // Left and right by the clock, for every one of them.
            var take = beat % 8 + 1;
            var many = count >= Many;
            var path = many ? $"/Audio/_WG/Cathedral/Shard/file_{take}.ogg" : $"/Audio/_WG/Cathedral/Shard/foot_{take}.ogg";
            var param = AudioParams.Default.WithVolume(many ? -5f : -7f + Math.Min(3f, count)).WithMaxDistance(Reach + 2f).WithReferenceDistance(2.5f);
            _audio.PlayStatic(new SoundPathSpecifier(path), Filter.Local(), new EntityCoordinates(_maps.GetMapOrInvalid(map), middle / count), false, param);
            // Until they are on the screen the ash keeps coming up along that edge of it.
            if (many)
                _ash.Jump(new MapCoordinates(middle / count, map), 1f, low: true);
            alone++;
        }
    }
}
