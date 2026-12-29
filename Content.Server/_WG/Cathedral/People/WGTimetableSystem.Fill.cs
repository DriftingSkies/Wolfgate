using Content.Shared._WG.Cathedral.World;

namespace Content.Server._WG.Cathedral.People;

/// <summary>Somebody else walks the lines of the dead, once the world is under.</summary>
public sealed partial class WGTimetableSystem
{
    /// <summary>How often one line gets somebody new.</summary>
    private static readonly TimeSpan FillsEvery = TimeSpan.FromSeconds(20);

    /// <summary>Beadles and hounds come first. Nobody takes the place of a visitor who has stayed.</summary>
    private void Fill(Entity<WGTimetableComponent> ground, TimeSpan now)
    {
        if (now < ground.Comp.NextFill || !_world.TryGetWorld(out var world) || world.Value.Comp.Phase != WGCathedralPhase.Under)
            return;

        ground.Comp.NextFill = now + FillsEvery;
        var table = ground.Comp.Table!;
        for (var i = 0; i < table.Stays; i++)
        {
            var line = (table.Beadles + i) % table.Stays;
            if (!ground.Comp.Gone[line] || !IsOut(ground.Comp, table.SquadOf(line)))
                continue;

            (ground.Comp.Gone[line], ground.Comp.Bodies[line]) = (false, null);
            return;
        }
    }

    /// <summary>Whether a squad has been mustered or a pack let out. Pilgrims, who have neither, always are.</summary>
    private static bool IsOut(WGTimetableComponent table, int squad)
    {
        return squad < 0 || (WGCathedralTimetable.IsPack(squad) ? table.Packs.Contains(squad - WGCathedralTimetable.Squads) : squad < table.Mustered);
    }
}
