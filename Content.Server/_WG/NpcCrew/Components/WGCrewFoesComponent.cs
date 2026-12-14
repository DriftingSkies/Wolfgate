namespace Content.Server._WG.NpcCrew.Components;

/// <summary>
/// On a ship whose crew fights only certain NPCs, such as a contractor's escort wing: its gunners, pilots and captain
/// take on no ship but one crewed by these NPC factions, and never a ship with a player aboard, whoever fires first.
/// </summary>
[RegisterComponent]
public sealed partial class WGCrewFoesComponent : Component
{
    [ViewVariables]
    public HashSet<string> Factions = new();
}
