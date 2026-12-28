using Content.Server.Shuttles.Components;
using Content.Server._WG.Rests;
using Content.Shared._WG.CCVar;
using Content.Shared._WG.Cathedral.People;
using Content.Shared._WG.Lattice;

namespace Content.Server._WG.Cathedral.World;

/// <summary>Who may pass the Shard's gate. Anyone may leave by the way back; only the Choir's own hand flies a ship in.</summary>
public sealed partial class WGCathedralWorldSystem
{
    private const string ChoirFaction = "WGChoir";

    private void OnRiftAttempt(Entity<WGCathedralRiftComponent> ent, ref WGRiftAttemptEvent args)
    {
        if (ChoirAtHelm(args.Group))
            return;

        args.Cancelled = true;
        args.Reason = "wg-cathedral-world-refused";
    }

    /// <summary>The first ship through has the world made: its ground is there by the time she reaches it.</summary>
    private void OnRiftCarried(Entity<WGCathedralRiftComponent> ent, ref WGRiftCarriedEvent args)
    {
        // Where planets have no surfaces there is nothing to form, and the pocket is only sky.
        if (_config.GetCVar(PlanetCVars.PlanetNetworks) && TryComp<WGCathedralWorldComponent>(ent.Comp.Gate, out var world))
            EnsureGround((ent.Comp.Gate, world));
    }

    /// <summary>Whether somebody of the Choir, awake and alive, is flying any hull of a group.</summary>
    public bool ChoirAtHelm(HashSet<EntityUid> group)
    {
        var consoles = EntityQueryEnumerator<ShuttleConsoleComponent, TransformComponent>();
        while (consoles.MoveNext(out _, out var console, out var xform))
        {
            if (xform.GridUid is not { } grid || !group.Contains(grid))
                continue;

            foreach (var pilot in console.SubscribedPilots)
            {
                if (_mobs.IsAlive(pilot) && IsChoir(pilot))
                    return true;
            }
        }

        return false;
    }

    /// <summary>Whether someone is of the Choir: a member, or one of the Old.</summary>
    public bool IsChoir(EntityUid mob)
    {
        return HasComp<WGChoirMemberComponent>(mob) || _factions.IsMember(mob, ChoirFaction);
    }

    /// <summary>Whether someone is one of the Shard's own, who nobody there wonders about: of the Choir, or somebody who came back as a pilgrim.</summary>
    public bool Belongs(EntityUid mob)
    {
        return HasComp<WGPilgrimComponent>(mob) || IsChoir(mob);
    }
}
