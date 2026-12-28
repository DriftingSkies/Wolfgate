using Content.Server._WG.Cathedral.World;
using Content.Server._WG.Numob;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Robust.Shared.Map;
using Robust.Shared.Player;

namespace Content.Server._WG.Cathedral.Laws;

/// <summary>
/// What is heard on the Shard shakes the ash that lies on it, so that whoever hears something also sees from where. Each
/// client draws it.
/// </summary>
public sealed partial class WGCathedralAshSystem : EntitySystem
{
    /// <summary>Tiles from which a shot shakes it, and one with a silencer.</summary>
    private const float Shot = 60f, QuietShot = 15f;

    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private WGCathedralWorldSystem _world = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MobGunHeardEvent>(OnShot);
    }

    private void OnShot(ref MobGunHeardEvent args)
    {
        if (!TerminatingOrDeleted(args.User) && HasComp<WGCathedralLayerComponent>(Transform(args.User).MapUid))
            Jump(Transform(args.User).Coordinates, WGAshJump.Knock, args.Quiet ? QuietShot : Shot);
    }

    /// <summary>Has the ash jump where something is heard, for everyone within so many tiles of it.</summary>
    public void Jump(EntityCoordinates at, WGAshJump how, float reach)
    {
        var from = _transform.ToMapCoordinates(at);
        var hears = Filter.Empty();
        foreach (var (session, mob) in _world.Visitors())
        {
            var here = _transform.GetMapCoordinates(mob);
            if (how == WGAshJump.Falls || here.MapId == from.MapId && (here.Position - from.Position).Length() <= reach)
                hears.AddPlayer(session);
        }

        if (hears.Count > 0)
            RaiseNetworkEvent(new WGAshJumpEvent(GetNetCoordinates(at), how), hears);
    }
}
