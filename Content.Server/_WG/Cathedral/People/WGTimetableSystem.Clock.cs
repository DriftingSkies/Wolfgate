using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Chapels;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.People;
using Content.Shared.Ghost;
using Robust.Shared.Map;

namespace Content.Server._WG.Cathedral.People;

/// <summary>What time it is for those who walk by the timetable: they can be late, stand still, or walk on where a bell should have been.</summary>
public sealed partial class WGTimetableSystem
{
    /// <summary>How much slower they walk after a stroke that nobody rang for, until their lines have caught up.</summary>
    private const double Slower = 0.1;

    /// <summary>How far into the turn everyone is at a time, strokes left out.</summary>
    public static double Walked(WGTimetableComponent table, TimeSpan when)
    {
        if (table.Stopped is { } stopped)
            return stopped;

        const double stroke = WGCathedralBreath.Length - WGCathedralBreath.Stroke;
        var t = WGCathedralBreath.At(when);
        var ahead = (WGCathedralBreath.Count(when) - table.NoBell) switch
        {
            0 => Math.Max(0, t - WGCathedralBreath.Stroke),
            1 => Math.Max(0, stroke - t * Slower),
            _ => 0,
        };
        return (WGTimetableLine.Walked(when) + ahead + WGTimetableLine.Moving - table.Late) % WGTimetableLine.Moving;
    }

    /// <summary>Where a line is at a time.</summary>
    public WGTimetablePlace Where(WGTimetableComponent table, int line, TimeSpan when)
    {
        return table.Table!.Lines[line].WhereWalked(Walked(table, when));
    }

    /// <summary>Where somebody would be at a time who is as late as they are now.</summary>
    private WGTimetablePlace Where(WGTimetableComponent table, WGTimetableWalkerComponent walker, TimeSpan when)
    {
        return table.Table!.Lines[walker.Line].WhereWalked((Walked(table, when) - walker.Behind + WGTimetableLine.Moving) % WGTimetableLine.Moving);
    }

    /// <summary>Has everyone go down on their knees where they are. From then on all of them are late by as long.</summary>
    public void Kneel(Entity<WGTimetableComponent> ground, TimeSpan time)
    {
        var now = _timing.CurTime;
        ground.Comp.Stopped ??= Walked(ground.Comp, now);
        ground.Comp.KneelUntil = now + time;
    }

    /// <summary>Minds the table's own time: a stroke that nobody rings for, and the end of a stop.</summary>
    private void Keep(WGTimetableComponent table, TimeSpan now)
    {
        if (WGCathedralBreath.At(now) >= WGCathedralBreath.Stroke - 0.5 && !_chapels.Kept(WGCathedralChapelKind.Belfry))
            table.NoBell = WGCathedralBreath.Count(now);

        if (table.Stopped is not { } stopped || table.Still || now < table.KneelUntil)
            return;

        table.Stopped = null;
        table.Late = 0;
        table.Late = (Walked(table, now) - stopped + WGTimetableLine.Moving) % WGTimetableLine.Moving;
    }

    /// <summary>With no chapel left to the Choir they stand in the road with their eyes open.</summary>
    private void OnStill(ref WGCathedralStillEvent args)
    {
        if (!TryComp<WGTimetableComponent>(args.Ground, out var table) || table.Table == null)
            return;

        table.Still = args.Still;
        if (args.Still)
            table.Stopped ??= Walked(table, _timing.CurTime);
        SetAwake((args.Ground, table), args.Still);
    }

    /// <summary>
    /// Has whoever is nearest to a place leave their line for good and do something else. Null if there is nobody within
    /// so many tiles who is in their place or whom nobody would see come.
    /// </summary>
    /// <param name="ground">The ground.</param>
    /// <param name="from">The place, from the middle of the church.</param>
    /// <param name="within">Tiles.</param>
    public EntityUid? TakeNear(Entity<WGTimetableComponent> ground, Vector2 from, float within)
    {
        if (ground.Comp.Table is not { } table || !TryComp<WGCathedralLayerComponent>(ground, out var layer))
            return null;

        var now = _timing.CurTime;
        var walked = Walked(ground, now);
        var near = Enumerable.Range(0, table.Beadles)
            .Where(line => !ground.Comp.Gone[line])
            .Select(line => (Line: line, Place: table.Lines[line].WhereWalked(walked)))
            .Where(one => one.Place.Doing != WGDoing.Home && (one.Place.At - from).Length() < within)
            .OrderBy(one => (one.Place.At - from).LengthSquared());
        foreach (var (line, place) in near)
        {
            var body = ground.Comp.Bodies[line];
            if (body is { } known && !TerminatingOrDeleted(known) && Transform(known).MapUid == ground.Owner)
            {
                if (!TryComp<WGTimetableWalkerComponent>(known, out var there) || there.Lost)
                    continue;
            }
            // Carried off, or in the crypts: whoever has them there would see them go.
            else if (body is { } gone && !TerminatingOrDeleted(gone) && Transform(gone).MapUid != ground.Comp.Away)
            {
                continue;
            }
            else
            {
                if (Nearest(place.At, ghosts: false) < Unseen)
                    continue;

                body = Bring(ground, line, new EntityCoordinates(ground, layer.Centre + place.At));
            }

            if (body is not { } uid || !TryComp<WGTimetableWalkerComponent>(uid, out var walker))
                continue;

            Lose((uid, walker));
            Release((uid, walker));
            SetEyes(uid, ground.Comp.Awake);
            return uid;
        }

        return null;
    }

    /// <summary>Whether a player is within so many tiles of a place on any level of the Shard.</summary>
    public bool Seen(MapCoordinates at, float range)
    {
        foreach (var (_, mob) in _world.Visitors())
        {
            var here = _transform.GetMapCoordinates(mob);
            if (here.MapId == at.MapId && (here.Position - at.Position).Length() <= range && !HasComp<GhostComponent>(mob))
                return true;
        }

        return false;
    }
}
