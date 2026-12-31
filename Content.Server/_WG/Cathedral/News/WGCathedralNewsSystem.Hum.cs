using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Nave;
using Content.Shared._WG.Lattice;
using Content.Shared.Chat.Prototypes;
using Content.Shared.Interaction.Events;
using Content.Shared.Sound.Components;
using Content.Shared.Speech.Muting;
using Content.Shared.Whistle;
using Content.Server._WG.FarCall;
using Content.Server.Chat.Systems;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Cathedral.News;

/// <summary>There is a part where you join in: whoever hums while the tune is theirs has said the right thing.</summary>
public sealed partial class WGCathedralNewsSystem
{
    private static readonly ProtoId<EmotePrototype> Hum = "WGHum";

    /// <summary>What is as loud as a scream.</summary>
    private static readonly HashSet<ProtoId<EmotePrototype>> Screams = new() { "Scream", "Howl", "Awoo" };

    private void OnEmote(Entity<WGCathedralVisitorComponent> ent, ref EmoteEvent args)
    {
        if (Screams.Contains(args.Emote.ID))
            Shrill(ent);

        _uncanny.GiveBack(ent, args.Emote.ID);
        // From somebody without a voice any sign they make on their turn is a hum.
        if (args.Emote.ID == Hum || args.Emote.Category == EmoteCategory.Hands && HasComp<MutedComponent>(ent))
            ComesIn(ent);
    }

    /// <summary>A scream, or a whistle blown: once in as long as a word counts.</summary>
    private void Shrill(Entity<WGCathedralVisitorComponent> ent, float reach = WGSuspicion.ScreamReach)
    {
        var now = _timing.CurTime;
        if (now < ent.Comp.Spoke + WordEvery)
            return;

        ent.Comp.Spoke = now;
        Heard(ent, WGSuspicion.Scream, reach);
    }

    /// <summary>A call that carries across a stretch of ground is a scream from as far off as a shot, and is heard again across the world.</summary>
    private void OnFarCalled(ref WGFarCalledEvent args)
    {
        if (!TryComp<WGCathedralVisitorComponent>(args.Caller, out var visitor))
            return;

        Shrill((args.Caller, visitor), WGSuspicion.ShotReach);
        if (args.Sound is { } sound)
            _canon.Repeat(_transform.GetMapCoordinates(args.Caller), sound, 0f);
    }

    /// <summary>A horn or a squeaky toy is a word said aloud, and a whistle a scream, as anything is on the stroke. Both are heard again across the world.</summary>
    private void OnUsed(UseInHandEvent args)
    {
        if (!TryComp<WGCathedralVisitorComponent>(args.User, out var visitor) || !_hands.TryGetActiveItem(args.User, out var item)
            || CompOrNull<EmitSoundOnUseComponent>(item)?.Sound is not { } sound)
            return;

        // Pens, paper and matches make a sound in the hand, and none lying there.
        var whistle = HasComp<WhistleComponent>(item);
        if (!whistle && !HasComp<EmitSoundOnActivateComponent>(item))
            return;

        if (whistle || _stroke.Held && !visitor.Quiet)
            Shrill((args.User, visitor));
        else
            Aloud((args.User, visitor));

        _canon.Repeat(_transform.GetMapCoordinates(args.User), sound, 0f);
    }

    /// <summary>A visitor makes themselves heard in a voice that isn't their own: it counts as a word said aloud, once in a while.</summary>
    public void Aloud(Entity<WGCathedralVisitorComponent> ent, float? reach = null)
    {
        var now = _timing.CurTime;
        if (now < ent.Comp.Spoke + WordEvery)
            return;

        ent.Comp.Spoke = now;
        Heard(ent, _feasts.On?.Word ?? WGSuspicion.Word, reach ?? _feasts.On?.WordReach ?? WGSuspicion.WordReach);
    }

    /// <summary>Has a visitor come in with their part, by voice or on an instrument. False if it isn't theirs now; once in a breath it counts.</summary>
    public bool ComesIn(Entity<WGCathedralVisitorComponent> ent)
    {
        var now = _timing.CurTime;
        var breath = WGCathedralBreath.Count(now);
        if (CompOrNull<WGCathedralPlaceComponent>(ent)?.Part is not { } part || WGCathedralBreath.Turn(now) != part)
            return false;

        if (ent.Comp.Hummed == breath)
            return true;

        ent.Comp.Hummed = breath;
        if (TryComp<WGNaveVisitorComponent>(ent, out var here))
        {
            here.Hummed = breath;
            Dirty(ent, here);
        }

        Heard(ent, RightAnswer, WGSuspicion.WordReach);
        _drift.Add(ent, AnswerDrift, WGDriftFlavour.Unmooring);
        var ev = new WGHummedEvent(ent);
        RaiseLocalEvent(ref ev);
        return true;
    }
}

/// <summary>Raised broadcast when a visitor to the Shard comes in with their own part, on their turn.</summary>
[ByRefEvent]
public readonly record struct WGHummedEvent(EntityUid Mob);
