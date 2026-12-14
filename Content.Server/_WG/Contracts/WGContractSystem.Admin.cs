using System.Linq;
using Content.Shared._WG.Contracts;
using Content.Shared.Database;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Server._WG.Contracts;

/// <summary>
/// What admins can change by hand, from the contracts window and the console: standing, favours, stories and offers.
/// Every change is logged. Setting a value needs the character's stored standing read first, so it lands on the real
/// figure; moving it by an amount does not, as the change merges with the stored row when it arrives.
/// </summary>
public sealed partial class WGContractSystem
{
    /// <summary>Every character in the round with a player.</summary>
    public IEnumerable<WGContractHolder> HoldersInRound()
    {
        foreach (var session in _players.Sessions)
        {
            if (session.AttachedEntity is { } mob && HolderOf(mob) is { } holder)
                yield return holder;
        }
    }

    /// <summary>The player's name for a character, if they are connected; else their user id.</summary>
    public string PlayerName(WGContractHolder holder) => SessionOf(holder)?.Name ?? holder.User.ToString();

    /// <summary>How far a character is through each story they have started or been granted.</summary>
    public IReadOnlyDictionary<string, int> StoriesOf(WGContractHolder holder)
    {
        return _stories.TryGetValue(holder, out var stories) ? stories : new Dictionary<string, int>();
    }

    /// <summary>Sets a character's standing with a contractor. Returns why not, or null once set.</summary>
    public string? AdminSetStanding(WGContractHolder holder, string contractor, int points, string admin)
    {
        if (!_proto.HasIndex<WGContractorPrototype>(contractor))
            return Loc.GetString("wg-contract-admin-unknown-contractor", ("id", contractor));

        if (!_loaded.Contains(holder))
        {
            EnsureLoaded(holder);
            return Loc.GetString("wg-contract-admin-loading", ("character", holder.Character));
        }

        var table = Table;
        var change = Math.Clamp(points, table.Min, table.Max) - Standing(holder, contractor);
        AddStanding(holder, contractor, change, Loc.GetString("wg-contract-ledger-admin"), keepRun: true);
        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium,
            $"{admin} set {holder.Character} ({holder.User})'s standing with {contractor} to {Standing(holder, contractor)}");
        return null;
    }

    /// <summary>Moves a character's standing with a contractor. Returns why not, or null once moved.</summary>
    public string? AdminAddStanding(WGContractHolder holder, string contractor, int points, string admin)
    {
        if (!_proto.HasIndex<WGContractorPrototype>(contractor))
            return Loc.GetString("wg-contract-admin-unknown-contractor", ("id", contractor));

        // No move needs more than the table's whole span, and a larger one would overflow the sum.
        var span = Table.Max - Table.Min;
        points = Math.Clamp(points, -span, span);
        AddStanding(holder, contractor, points, Loc.GetString("wg-contract-ledger-admin"), keepRun: true);
        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium,
            $"{admin} moved {holder.Character} ({holder.User})'s standing with {contractor} by {points}");
        return null;
    }

    /// <summary>Sets how many favours a contractor owes a character, up to the most held. Returns why not, or null once set.</summary>
    public string? AdminSetFavours(WGContractHolder holder, string contractor, int count, string admin)
    {
        if (!_proto.HasIndex<WGContractorPrototype>(contractor))
            return Loc.GetString("wg-contract-admin-unknown-contractor", ("id", contractor));

        if (!_loaded.Contains(holder))
        {
            EnsureLoaded(holder);
            return Loc.GetString("wg-contract-admin-loading", ("character", holder.Character));
        }

        _favours.GetOrNew(holder)[contractor] = Math.Clamp(count, 0, Table.MaxFavours);
        SaveStanding(holder, contractor);
        _dirty = true;
        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium,
            $"{admin} set the favours {contractor} owes {holder.Character} ({holder.User}) to {Favours(holder, contractor)}");
        return null;
    }

    /// <summary>
    /// Sets how many chapters of a story a character has finished; 0 grants an admin's story. Returns why not, or null
    /// once set.
    /// </summary>
    public string? AdminSetStory(WGContractHolder holder, string story, int chapters, string admin)
    {
        if (!_proto.TryIndex<WGContractStoryPrototype>(story, out var proto) || proto.Sector)
            return Loc.GetString("wg-contract-admin-unknown-story", ("id", story));

        if (!_storiesLoaded.Contains(holder))
        {
            EnsureLoaded(holder);
            return Loc.GetString("wg-contract-admin-loading", ("character", holder.Character));
        }

        SetStoryChapters(holder, story, Math.Clamp(chapters, 0, proto.Chapters.Count));
        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium,
            $"{admin} set {holder.Character} ({holder.User}) to {StoryChapters(holder, story)} chapters of story {story}");
        return null;
    }

    /// <summary>Posts an offer from a template now, kept for one character if given; null if the round can't give it.</summary>
    public WGContract? PostOffer(ProtoId<WGContractPrototype> id, WGContractHolder? reserved)
    {
        if (PostOffer(id) is not { } offer)
            return null;

        if (reserved is { } holder)
        {
            offer.ReservedFor = holder.User;
            offer.ReservedCharacter = holder.Character;
        }

        return offer;
    }

    /// <summary>
    /// Posts offers from a template with an admin's own title, briefing, pay and time, for an event run live; blanks and
    /// zeros keep the template's. Kept for one character if given. Returns those it could post.
    /// </summary>
    public List<WGContract> PostCustom(ProtoId<WGContractPrototype> id, WGContractCustomOffer custom, WGContractHolder? reserved = null)
    {
        var posted = new List<WGContract>();
        for (var i = 0; i < Math.Clamp(custom.Copies, 1, MaxCustomCopies); i++)
        {
            if (PostOffer(id, reserved) is not { } offer)
                break;

            if (custom.Title?.Trim() is { Length: > 0 } title)
                offer.CustomTitle = title[..Math.Min(title.Length, MaxCustomTitle)];
            if (custom.Briefing?.Trim() is { Length: > 0 } briefing)
                offer.CustomBriefing = briefing[..Math.Min(briefing.Length, MaxCustomBriefing)];
            if (custom.Reward > 0)
                offer.Reward = Math.Min(custom.Reward, MaxCustomReward);
            if (custom.Minutes > 0)
                offer.Duration = TimeSpan.FromMinutes(custom.Minutes);

            // An event's offer waits for its takers rather than going stale with the rest, or being swapped away.
            offer.Deadline = _timing.CurTime + ChapterLifetime;
            offer.AdminPosted = true;
            posted.Add(offer);
        }

        _dirty = true;
        return posted;
    }

    private const int MaxCustomCopies = 10;

    /// <summary>Kept well below what the pay's bonuses and depth could carry past an int.</summary>
    private const int MaxCustomReward = 10_000_000;
    private const int MaxCustomTitle = 80;
    private const int MaxCustomBriefing = 1000;

    /// <summary>Takes an offer off the board. False if it isn't an offer waiting there.</summary>
    public bool Withdraw(int id)
    {
        if (!_contracts.TryGetValue(id, out var offer) || offer.Status != WGContractStatus.Offered)
            return false;

        ReleaseHeld(offer);
        _contracts.Remove(id);
        _dirty = true;
        return true;
    }

    /// <summary>A template's title with its blanks shown as such, for lists of templates.</summary>
    public string TemplateTitle(WGContractPrototype template)
    {
        const string blank = "…";
        return Loc.GetString(template.Title,
            ("contractor", Loc.GetString(_proto.Index(template.Contractor).Name)), ("home", blank), ("origin", blank),
            ("destination", blank), ("count", 0), ("goods", blank), ("target", blank), ("km", blank), ("world", blank),
            ("site", blank), ("place", blank));
    }
}

/// <summary>What an admin writes for an offer of their own: blanks and zeros keep the template's.</summary>
public readonly record struct WGContractCustomOffer(string? Title, string? Briefing, int Reward, int Minutes, int Copies = 1);
