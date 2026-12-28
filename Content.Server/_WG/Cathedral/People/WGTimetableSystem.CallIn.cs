using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.People;
using Robust.Shared.Map;

namespace Content.Server._WG.Cathedral.People;

/// <summary>Has the Shard's people go home and stay there for a while: what is left on the roads isn't one of them.</summary>
public sealed partial class WGTimetableSystem
{
    /// <summary>Seconds of the turn between two looks at where somebody lives.</summary>
    private const int HomeEvery = 3;

    /// <summary>Whether everybody has been called in.</summary>
    public bool CalledIn(WGTimetableComponent table) => _timing.CurTime < table.CalledIn;

    /// <summary>Calls everybody in until so late, or lets them out again if that is now.</summary>
    public void CallIn(Entity<WGTimetableComponent> ground, TimeSpan until)
    {
        ground.Comp.CalledIn = until;
        // They look about them at once.
        ground.Comp.NextLook = TimeSpan.Zero;
    }

    /// <summary>One line while everybody is called in: whoever is on the road turns for home, and goes in once they are there.</summary>
    /// <returns>Whether that is all there is to do for it.</returns>
    private bool KeepIn(Entity<WGTimetableComponent> ground, WGCathedralLayerComponent layer, int line, TimeSpan now)
    {
        if (now >= ground.Comp.CalledIn || line >= ground.Comp.Table!.Beadles)
            return false;

        if (ground.Comp.Bodies[line] is not { } body)
            return true;

        if (TerminatingOrDeleted(body) || Transform(body).MapUid != ground.Owner || !TryComp<WGTimetableWalkerComponent>(body, out var walker) || walker.Led)
            return TerminatingOrDeleted(body) ? false : true;

        if (!walker.Lost)
        {
            Lose((body, walker));
            // It isn't trouble: they needn't calm down first.
            walker.Troubled = now - CalmFor;
        }

        var at = _transform.GetWorldPosition(body) - layer.Centre;
        var home = walker.FallIn is { } door && door.TryDistance(EntityManager, _transform, Transform(body).Coordinates, out var left) && left < 1.5f;
        if (Nearest(at) <= Near && (!home || OnScreen(at)) || !_mobs.IsAlive(body) || _senses.InContact(body))
            return true;

        Settle((body, walker));
        PutAway(ground, body);
        return true;
    }

    /// <summary>Whether a place is on any player's screen, whichever way round they have it.</summary>
    private bool OnScreen(Vector2 at)
    {
        foreach (var (_, player, ghost) in _near)
        {
            var off = player - at;
            if (!ghost && Math.Max(Math.Abs(off.X), Math.Abs(off.Y)) <= WGCathedralEyesSystem.Across + 1f)
                return true;
        }

        return false;
    }

    /// <summary>Has somebody who has been called in make for their own door.</summary>
    private void GoHome(Entity<WGTimetableWalkerComponent> ent, Vector2 at, WGCathedralLayerComponent layer, WGTimetableComponent table)
    {
        if (ent.Comp.FallIn != null)
            return;

        var spot = HomeOf(ent.Comp.Ground, table, ent.Comp.Line, at) ?? at;
        ent.Comp.FallIn = new EntityCoordinates(ent.Comp.Ground, layer.Centre + spot);
        ent.Comp.FallInAt = table.CalledIn;
        ent.Comp.Revision++;
    }

    /// <summary>Where somebody lives, from the middle of the church: the door their line goes in by, or else the nearest village.</summary>
    private Vector2? HomeOf(EntityUid ground, WGTimetableComponent table, int line, Vector2 at)
    {
        for (var walked = 0; walked < WGTimetableLine.Turn; walked += HomeEvery)
        {
            var place = table.Table!.Lines[line].WhereWalked(walked);
            if (place.Doing == WGDoing.Home)
                return place.At;
        }

        return CompOrNull<WGCathedralLandComponent>(ground)?.Plan?.Sites.Where(site => site.Kind == WGCathedralSiteKind.Village)
            .OrderBy(site => ((Vector2) site.Heart - at).LengthSquared()).Select(site => (Vector2?) site.Heart).FirstOrDefault();
    }
}
