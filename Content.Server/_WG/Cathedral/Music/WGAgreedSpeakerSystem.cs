using Content.Server._WG.Boombox;
using Content.Server._WG.Cathedral.Chapels;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.World;
using Content.Shared._WG.Boombox;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Music;
using Robust.Shared.Timing;

namespace Content.Server._WG.Cathedral.Music;

/// <summary>A boombox on the Shard is a noise until the bell. After it, it sings with the rest, and off the world it goes on where it was.</summary>
public sealed partial class WGAgreedSpeakerSystem : EntitySystem
{
    /// <summary>What a second of it is worth to the garrison.</summary>
    private const float Loud = 10f;

    private static readonly TimeSpan Every = TimeSpan.FromSeconds(1);

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private WGBoomboxSystem _boxes = default!;
    [Dependency] private WGCathedralChapelSystem _chapels = default!;
    [Dependency] private WGCathedralGarrisonSystem _garrison = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;

    private readonly List<Entity<WGBoomboxComponent>> _all = new();
    private TimeSpan _next;
    private double _t;

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;
        var t = WGCathedralBreath.At(now);
        var rang = _t < WGCathedralBreath.Stroke && t >= WGCathedralBreath.Stroke && _chapels.Kept(WGCathedralChapelKind.Belfry);
        _t = t;
        if (!rang && now < _next)
            return;

        _next = WGCathedralTurns.Next(now, Every);
        _all.Clear();
        var boxes = EntityQueryEnumerator<WGBoomboxComponent>();
        while (boxes.MoveNext(out var uid, out var box))
        {
            if (box.Held || _boxes.IsPlaying(uid))
                _all.Add((uid, box));
        }

        foreach (var box in _all)
        {
            if (!_world.OnWorld(Transform(box).MapUid))
            {
                RemComp<WGAgreedSpeakerComponent>(box);
                _boxes.LetGo(box);
                continue;
            }

            // Somebody has put something else on.
            if (!box.Comp.Held)
                RemComp<WGAgreedSpeakerComponent>(box);
            if (!_boxes.IsPlaying(box))
                continue;

            if (rang)
            {
                _boxes.Hold(box);
                EnsureComp<WGAgreedSpeakerComponent>(box);
            }
            else
                _garrison.Noise(box, Loud);
        }
    }
}
