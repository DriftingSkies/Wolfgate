namespace Content.Client._WG.Contracts;

/// <summary>The groups of offers the board's rail shows or hides.</summary>
public enum WGContractGroup
{
    Station,
    Space,
    Planet,
    Story,
    Goal,
}

/// <summary>The offer filters and the chart or list choice, kept for the session and shared by every board and the PDA app.</summary>
public static class WGContractFilters
{
    public static readonly HashSet<WGContractGroup> HiddenGroups = new();
    public static readonly HashSet<string> HiddenBands = new();
    public static readonly HashSet<string> HiddenCareers = new();
    public static readonly HashSet<int> HiddenTiers = new();

    /// <summary>The one contractor whose work is shown, or null for every one.</summary>
    public static string? Contractor;

    /// <summary>Whether only offers the viewer can sign now are shown.</summary>
    public static bool CanTake;

    /// <summary>Whether only work that needs no ship is shown.</summary>
    public static bool OnFoot;

    /// <summary>Whether the board shows its chart, as it does at first.</summary>
    public static bool BoardChart = true;

    /// <summary>Whether the PDA app shows its chart; it opens on the list.</summary>
    public static bool PdaChart;

    /// <summary>Shows everything again, as a fresh client does.</summary>
    public static void Reset()
    {
        HiddenGroups.Clear();
        HiddenBands.Clear();
        HiddenCareers.Clear();
        HiddenTiers.Clear();
        Contractor = null;
        CanTake = false;
        OnFoot = false;
        BoardChart = true;
        PdaChart = false;
    }
}
