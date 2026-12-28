using Content.Shared._WG.Cathedral.People;

namespace Content.Server._WG.Cathedral.People;

/// <summary>Two people of the timetable passing each other, the same two at the same second of every turn.</summary>
/// <param name="At">Seconds into the turn, strokes left out.</param>
/// <param name="Caller">Who calls: their line's number in the table.</param>
/// <param name="Answerer">Who answers.</param>
public readonly record struct WGTimetableMeet(double At, int Caller, int Answerer);

/// <summary>Everyone who walks the Shard's roads and when, for as long as the world is there.</summary>
public sealed class WGCathedralTimetable
{
    /// <summary>The squads of beadles there are lines for, and how many walk in each.</summary>
    public const int Squads = 18, SquadSize = 5;

    /// <summary>The packs of hounds there are lines for, and how many run in each. They are numbered on from the squads.</summary>
    public const int Packs = 2, PackSize = 4;

    /// <summary>One line for each person: those who walk alone and in twos, then the files, then the beadles, then the hounds.</summary>
    public required WGTimetableLine[] Lines { get; init; }

    /// <summary>The first beadle's line. From there on they go by squads, whoever carries the lantern first.</summary>
    public required int Beadles { get; init; }

    /// <summary>The first hound's line.</summary>
    public int Hounds => Beadles + Squads * SquadSize;

    /// <summary>Lines nobody walks, one of them for each visitor.</summary>
    public required WGTimetableLine[] Kept { get; init; }

    /// <summary>Everyone's meetings, by the time of the turn.</summary>
    public required WGTimetableMeet[] Meets { get; init; }

    /// <summary>The squad or pack whose line this is, or -1.</summary>
    public int SquadOf(int line) => line < Beadles ? -1 : line < Hounds ? (line - Beadles) / SquadSize : Squads + (line - Hounds) / PackSize;

    /// <summary>The first line of a squad, its lantern bearer's, or of a pack; the others' follow it.</summary>
    public int LineOf(int squad) => squad < Squads ? Beadles + squad * SquadSize : Hounds + (squad - Squads) * PackSize;

    /// <summary>Whether a squad's number is that of a pack.</summary>
    public static bool IsPack(int squad) => squad >= Squads;
}
