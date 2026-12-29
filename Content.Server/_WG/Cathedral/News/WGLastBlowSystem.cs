using Content.Server._WG.Cathedral.Hounds;
using Content.Server._WG.Numob;
using Content.Shared._WG.Cathedral.People;
using Content.Shared.Damage;
using Content.Shared.Mobs;

namespace Content.Server._WG.Cathedral.News;

/// <summary>Who hurt one of the Shard's people last.</summary>
[RegisterComponent, Access(typeof(WGLastBlowSystem))]
public sealed partial class WGLastBlowComponent : Component
{
    [ViewVariables]
    public EntityUid By;
}

/// <summary>Keeps who hurt each of the Shard's people last. What they die of in the end, some time after they went down, names nobody.</summary>
public sealed partial class WGLastBlowSystem : EntitySystem
{
    [Dependency] private NumobSystem _numob = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGPilgrimComponent, DamageChangedEvent>(OnPilgrimHurt);
        SubscribeLocalEvent<WGHoundComponent, DamageChangedEvent>(OnHoundHurt);
    }

    private void OnPilgrimHurt(Entity<WGPilgrimComponent> ent, ref DamageChangedEvent args) => Note(ent, args);

    private void OnHoundHurt(Entity<WGHoundComponent> ent, ref DamageChangedEvent args) => Note(ent, args);

    private void Note(EntityUid uid, DamageChangedEvent args)
    {
        // A laser names the gun, and this whoever holds it.
        if (args.DamageIncreased && _numob.TryAttacker(uid, args.Origin, out var by))
            EnsureComp<WGLastBlowComponent>(uid).By = by;
    }

    /// <summary>Whose doing it is that somebody is down or dead.</summary>
    public EntityUid? Whose(MobStateChangedEvent args) => CompOrNull<WGLastBlowComponent>(args.Target)?.By ?? args.Origin;
}
