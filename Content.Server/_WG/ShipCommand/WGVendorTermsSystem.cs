using System.Linq;
using Content.Server.VendingMachines;
using Content.Shared._WG.ShipCommand;
using Content.Shared.VendingMachines;
using Robust.Server.GameObjects;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._WG.ShipCommand;

/// <summary>
/// Tells a vending menu what its viewer pays: each item quoted for them through <see cref="WGShipServiceSystem.Quote"/>,
/// so a rank's rate, a surcharge or a chit in hand shows in the list before they buy, and why.
/// </summary>
public sealed class WGVendorTermsSystem : EntitySystem
{
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private UserInterfaceSystem _ui = default!;
    [Dependency] private VendingMachineSystem _vending = default!;
    [Dependency] private WGShipServiceSystem _services = default!;
    [Dependency] private IGameTiming _timing = default!;

    /// <summary>How soon one viewer may ask the same machine again; each ask quotes its whole stock.</summary>
    private static readonly TimeSpan RequestCooldown = TimeSpan.FromSeconds(0.2);

    /// <summary>When each viewer last asked each machine.</summary>
    private readonly Dictionary<(EntityUid Vendor, EntityUid Viewer), TimeSpan> _lastAsked = new();

    /// <summary>Asks that came too soon, answered once the cooldown is over so the menu ends on the latest terms.</summary>
    private readonly HashSet<(EntityUid Vendor, EntityUid Viewer)> _waiting = new();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<VendingMachineComponent, WGVendorTermsRequestMessage>(OnRequest);
    }

    private void OnRequest(Entity<VendingMachineComponent> ent, ref WGVendorTermsRequestMessage args)
    {
        // A client can ask as often as it likes, and every ask prices the whole machine: answer at most five times a
        // second, the latest ask once the cooldown is over.
        var now = _timing.CurTime;
        var key = (ent.Owner, args.Actor);
        if (_lastAsked.TryGetValue(key, out var last) && now - last < RequestCooldown)
        {
            _waiting.Add(key);
            return;
        }

        Answer(key, now);
    }

    public override void Update(float frameTime)
    {
        if (_waiting.Count == 0)
            return;

        var now = _timing.CurTime;
        foreach (var key in _waiting.ToArray())
        {
            if (_lastAsked.TryGetValue(key, out var last) && now - last < RequestCooldown)
                continue;

            _waiting.Remove(key);
            if (!TerminatingOrDeleted(key.Vendor) && !TerminatingOrDeleted(key.Viewer) && TryComp<VendingMachineComponent>(key.Vendor, out var vending)
                && _ui.IsUiOpen(key.Vendor, VendingMachineUiKey.Key, key.Viewer))
                Answer((key.Vendor, key.Viewer), now, vending);
        }
    }

    /// <summary>Sends a viewer what they pay at a machine, and notes when.</summary>
    private void Answer((EntityUid Vendor, EntityUid Viewer) key, TimeSpan now, VendingMachineComponent? vending = null)
    {
        if (!Resolve(key.Vendor, ref vending))
            return;

        if (_lastAsked.Count > 512)
            _lastAsked.Clear();
        _lastAsked[key] = now;
        _ui.ServerSendUiMessage(key.Vendor, VendingMachineUiKey.Key, Terms((key.Vendor, vending), key.Viewer), key.Viewer);
    }

    /// <summary>
    /// What a customer pays at a vending machine: the items whose price for them differs from the list, and why; or
    /// that the machine won't serve them.
    /// </summary>
    public WGVendorTermsMessage Terms(Entity<VendingMachineComponent> vendor, EntityUid customer)
    {
        var prices = new Dictionary<string, int>();
        if (_services.Refuses(vendor, customer, WGShipServiceKind.Vending, out var refusal))
            return new WGVendorTermsMessage(prices, refusal);

        string? rule = null;
        if (vendor.Comp.RequiresCash)
        {
            foreach (var entry in _vending.GetAllInventory(vendor, vendor.Comp))
            {
                if (!_proto.TryIndex<EntityPrototype>(entry.ID, out var proto))
                    continue;

                var list = _vending.WgListPrice(vendor, proto, vendor.Comp);
                var price = _services.Quote(vendor, customer, WGShipServiceKind.Vending, list, out var why);
                if (price == list)
                    continue;

                prices[entry.ID] = price;
                rule ??= why;
            }
        }

        // A commanded ship's free service is named by its switch, not the key the service log keeps.
        rule = rule switch
        {
            "owner" => Loc.GetString("wg-ship-console-switch-ownerservedfree"),
            "admins" => Loc.GetString("wg-ship-console-switch-adminsservedfree"),
            _ => rule,
        };

        return new WGVendorTermsMessage(prices, rule == null ? null : Loc.GetString("wg-ship-service-menu-notice", ("rule", rule)));
    }
}
