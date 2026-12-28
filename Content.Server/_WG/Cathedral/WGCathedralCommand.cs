using System.Linq;
using System.Numerics;
using Content.Server._WG.Cathedral.Crypts;
using Content.Server._WG.Cathedral.Feasts;
using Content.Server._WG.Cathedral.Land;
using Content.Server._WG.Cathedral.Memory;
using Content.Server._WG.Cathedral.Nave;
using Content.Server._WG.Cathedral.News;
using Content.Server._WG.Cathedral.Rooms;
using Content.Server._WG.Cathedral.Strange;
using Content.Server._WG.Cathedral.World;
using Content.Server._WG.Folding;
using Content.Server._WG.Planets;
using Content.Server.Administration;
using Content.Shared._WG.Cathedral.Feasts;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared.Administration;
using Robust.Shared.Console;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Server._WG.Cathedral;

/// <summary><c>wgcathedral</c>: shows and changes the state of the Monolithian Shard.</summary>
[AdminCommand(AdminFlags.Fun)]
public sealed partial class WGCathedralCommand : LocalizedEntityCommands
{
    private static readonly string[] Actions = { "status", "build", "goto", "gate", "rise", "sink", "feast", "alarm", "memory", "box", "book", "walk", "wall", "fold" };

    /// <summary>Outside the great doors, from the middle of the church.</summary>
    private static readonly Vector2 Doors = new(0.5f, -51.5f);

    /// <summary>The middle of the steeple's top deck.</summary>
    private static readonly Vector2 Hatch = new(0.5f, 11.5f);

    /// <summary>What `goto` knows by name besides the chapels and the plan's own places.</summary>
    private const string Crypts = "Crypts", Steeple = "Steeple", Road = "Road", Convoy = "Convoy";

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private WGCathedralAlarmSystem _alarm = default!;
    [Dependency] private WGOpenBookSystem _book = default!;
    [Dependency] private WGCathedralFeastSystem _feasts = default!;
    [Dependency] private WGCathedralMemorySystem _memory = default!;
    [Dependency] private WGCathedralPewSystem _pews = default!;
    [Dependency] private WGCathedralSystem _cathedral = default!;
    [Dependency] private WGCathedralWorldSystem _worlds = default!;
    [Dependency] private WGConvoySystem _convoy = default!;
    [Dependency] private WGKeptWalkSystem _walks = default!;
    [Dependency] private WGCryptBoxSystem _boxes = default!;
    [Dependency] private WGFoldSystem _fold = default!;

    public override string Command => "wgcathedral";

    /// <summary>Takes a name off the Wall of Names.</summary>
    private async void Unwrite(IConsoleShell shell, string name)
    {
        try
        {
            if (!await _cathedral.IsOnTheWall(name))
            {
                shell.WriteError(Loc.GetString("cmd-wgcathedral-wall-none", ("name", name)));
                return;
            }

            _cathedral.CameHome(name);
            shell.WriteLine(Loc.GetString("cmd-wgcathedral-wall-removed", ("name", name)));
        }
        catch (Exception e)
        {
            shell.WriteError(e.Message);
        }
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        return args.Length switch
        {
            1 => CompletionResult.FromHintOptions(Actions, Loc.GetString("cmd-wgcathedral-action")),
            2 when args[0] == "feast" => CompletionResult.FromHintOptions(_proto.EnumeratePrototypes<WGCathedralFeastPrototype>().Select(feast => feast.ID),
                Loc.GetString("cmd-wgcathedral-feast-help")),
            2 when args[0] == "alarm" => CompletionResult.FromHintOptions(new[] { "off" }, Loc.GetString("cmd-wgcathedral-alarm-help")),
            2 when args[0] == "memory" => CompletionResult.FromHint(Loc.GetString("cmd-wgcathedral-memory-help")),
            2 when args[0] == "box" => CompletionResult.FromHintOptions(new[] { "clear" }, Loc.GetString("cmd-wgcathedral-box-help")),
            2 when args[0] == "wall" => CompletionResult.FromHintOptions(new[] { "remove" }, Loc.GetString("cmd-wgcathedral-wall-help")),
            2 when args[0] == "fold" => CompletionResult.FromHintOptions(new[] { "on", "off" }, Loc.GetString("cmd-wgcathedral-fold-help")),
            2 when args[0] == "goto" => CompletionResult.FromHintOptions(
                Enum.GetNames<WGCathedralChapelKind>().Concat(Enum.GetNames<WGCathedralSiteKind>()).Append(Crypts).Append(Steeple).Append(Road).Append(Convoy),
                Loc.GetString("cmd-wgcathedral-place")),
            _ => CompletionResult.Empty,
        };
    }

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length == 0 || !Actions.Contains(args[0]))
        {
            shell.WriteError(Loc.GetString("cmd-wgcathedral-help"));
            return;
        }

        if (args[0] == "gate")
        {
            PlaceGate(shell);
            return;
        }

        if (args[0] == "memory")
        {
            Memory(shell, args);
            return;
        }

        if (args[0] == "walk")
        {
            shell.WriteLine(Loc.GetString(_walks.Begin() ? "cmd-wgcathedral-walk" : "cmd-wgcathedral-cannot"));
            return;
        }

        if (args[0] == "fold")
        {
            if (args.Length > 1 && args[1] is "on" or "off")
                _fold.SetEnabled(args[1] == "on");

            Folded(shell);
            return;
        }

        if (args[0] == "book")
        {
            if (args.Length > 1 && args[1] == "clear")
            {
                shell.WriteLine(Loc.GetString("cmd-wgcathedral-book-cleared", ("count", _book.Clear())));
                return;
            }

            foreach (var line in _book.Read())
            {
                shell.WriteLine(line);
            }

            shell.WriteLine(Loc.GetString("cmd-wgcathedral-book-help"));
            return;
        }

        if (args[0] == "wall")
        {
            if (args.Length > 2 && args[1] == "remove")
                Unwrite(shell, string.Join(' ', args[2..]));
            else
                shell.WriteError(Loc.GetString("cmd-wgcathedral-wall-help"));
            return;
        }

        if (args[0] == "box")
        {
            if (args.Length > 2 && args[1] == "clear")
                shell.WriteLine(Loc.GetString("cmd-wgcathedral-box-cleared", ("count", _boxes.Clear(string.Join(' ', args[2..])))));
            else
                shell.WriteError(Loc.GetString("cmd-wgcathedral-box-help"));
            return;
        }

        if (!_worlds.TryGetWorld(out var found))
        {
            shell.WriteError(Loc.GetString("cmd-wgcathedral-none"));
            return;
        }

        var world = found.Value;
        switch (args[0])
        {
            case "status":
                Status(shell, world);
                break;
            case "build":
                shell.WriteLine(Loc.GetString(_worlds.EnsureGround(world) ? "cmd-wgcathedral-building" : "cmd-wgcathedral-cannot"));
                break;
            case "goto":
                Go(shell, args);
                break;
            case "rise":
                Vector2? at = null;
                if (args.Length == 3 && float.TryParse(args[1], out var x) && float.TryParse(args[2], out var y))
                    at = new Vector2(x, y);
                shell.WriteLine(Loc.GetString(_worlds.TollNow(at) ? "cmd-wgcathedral-tolling" : "cmd-wgcathedral-cannot"));
                break;
            case "feast":
                Feast(shell, world, args);
                break;
            case "alarm":
                Alarm(shell, args);
                break;
            case "sink":
                var minutes = args.Length > 1 && float.TryParse(args[1], out var asked) ? Math.Max(0f, asked) : 1f;
                shell.WriteLine(Loc.GetString(_worlds.Hurry(TimeSpan.FromMinutes(minutes)) ? "cmd-wgcathedral-sinking" : "cmd-wgcathedral-cannot"));
                break;
        }
    }

    /// <summary>Says how much of it is put away because nobody is near.</summary>
    private void Folded(IConsoleShell shell)
    {
        var (standing, away) = (0, 0);
        if (_worlds.TryGetGround(out var ground))
        {
            foreach (var level in WGCathedralLandSystem.Levels(ground.Value))
            {
                var count = _fold.Count(level);
                (standing, away) = (standing + count.Standing, away + count.Away);
            }
        }

        shell.WriteLine(Loc.GetString("cmd-wgcathedral-fold", ("on", _fold.Enabled ? "on" : "off"), ("away", away), ("all", standing + away)));
    }

    /// <summary>Rings the alarm for where whoever asks for it stands, or has it over with.</summary>
    private void Alarm(IConsoleShell shell, string[] args)
    {
        if (args.Length > 1 && args[1] == "off")
        {
            _alarm.Still();
            shell.WriteLine(Loc.GetString("cmd-wgcathedral-alarm-off"));
            return;
        }

        if (!_worlds.TryGetGround(out var ground))
        {
            shell.WriteError(Loc.GetString("cmd-wgcathedral-unbuilt"));
            return;
        }

        var saw = shell.Player?.AttachedEntity is { } me && EntityManager.GetComponent<TransformComponent>(me).MapUid == ground.Value.Owner
            ? _transform.GetWorldPosition(me)
            : ground.Value.Comp.Origin;
        shell.WriteLine(Loc.GetString(_alarm.Ring(saw, anyway: true) ? "cmd-wgcathedral-alarm-rung" : "cmd-wgcathedral-cannot"));
    }

    /// <summary>Has it keep a feast now, or none, and the next rising the same.</summary>
    private void Feast(IConsoleShell shell, Entity<WGCathedralWorldComponent> world, string[] args)
    {
        ProtoId<WGCathedralFeastPrototype>? feast = args.Length > 1 && _proto.HasIndex<WGCathedralFeastPrototype>(args[1]) ? args[1] : null;
        _worlds.AskFor(world, feast);
        _feasts.Keep(feast);
        shell.WriteLine(_feasts.On is { } on ? Loc.GetString("cmd-wgcathedral-feast", ("feast", Loc.GetString(on.Name))) : Loc.GetString("cmd-wgcathedral-feast-none"));
    }

    /// <summary>Says what it has of the last round, or has it forget every one.</summary>
    private void Memory(IConsoleShell shell, string[] args)
    {
        if (args.Length > 1 && args[1] == "clear")
        {
            _memory.Clear();
            shell.WriteLine(Loc.GetString("cmd-wgcathedral-memory-cleared"));
            return;
        }

        shell.WriteLine(_memory.Last is { } last
            ? Loc.GetString("cmd-wgcathedral-memory", ("marks", string.Join(", ", last.Write().Select(mark => $"{mark.Kind} {mark.Value}"))))
            : Loc.GetString("cmd-wgcathedral-memory-none"));
    }

    /// <summary>Opens the gate now, in the sector the admin is in, instead of when its Rests have settled.</summary>
    private void PlaceGate(IConsoleShell shell)
    {
        if (_worlds.TryGetWorld(out _) || shell.Player?.AttachedEntity is not { } mob
            || EntityManager.GetComponent<TransformComponent>(mob).MapUid is not { } map)
        {
            shell.WriteError(Loc.GetString("cmd-wgcathedral-cannot"));
            return;
        }

        var gate = _worlds.PlaceGate(map);
        shell.WriteLine(Loc.GetString("cmd-wgcathedral-gate", ("position", _transform.GetWorldPosition(gate).ToString())));
    }

    private void Go(IConsoleShell shell, string[] args)
    {
        if (shell.Player?.AttachedEntity is not { } mob || !_worlds.TryGetGround(out var ground) || ground.Value.Comp.Plan is not { } plan)
        {
            shell.WriteError(Loc.GetString("cmd-wgcathedral-unbuilt"));
            return;
        }

        var land = ground.Value.Comp;
        EntityUid? level = ground.Value;
        var to = Doors;
        if (args.Length == 3 && float.TryParse(args[1], out var east) && float.TryParse(args[2], out var north))
            to = new Vector2(east, north);
        else if (args.Length is 2 or 3)
        {
            var middle = new Vector2(0.5f, 0.5f);
            var number = args.Length == 3 && int.TryParse(args[2], out var asked) ? asked : 1;
            if (args[1] == Crypts)
                (level, to) = (land.Below, plan.RoundRoom + middle);
            else if (args[1] == Steeple && land.Decks.Count > 0)
                (level, to) = (land.Decks[land.Decks.Keys.Max()], Hatch);
            else if (args[1] == Road)
                to = plan.Roads[0].Line[plan.Roads[0].Line.Length / 4];
            else if (args[1] == Convoy && _convoy.Line.Count >= number && number > 0)
                to = Beside(_convoy.Line[number - 1]) - land.Origin;
            else if (Enum.TryParse(args[1], out WGCathedralChapelKind kind) && plan.Chapels.FirstOrNull(chapel => chapel.Kind == kind) is { } found)
                to = found.Centre + middle;
            else if (Enum.TryParse(args[1], out WGCathedralSiteKind site) && Nth(plan.Sites, site, number) is { } place)
                to = place.Heart + middle;
            // Beside the foot of the stair, or whoever comes goes straight up it.
            else if (Enum.TryParse(args[1], out site) && Nth(plan.CryptSites, site, number) is { } room)
                (level, to) = (land.Below, room.Heart + middle + Vector2.UnitX);
            else
                level = null;
        }

        if (level == null)
        {
            shell.WriteError(Loc.GetString("cmd-wgcathedral-nowhere"));
            return;
        }

        _transform.SetCoordinates(mob, new EntityCoordinates(level.Value, land.Origin + to));
    }

    /// <summary>On the ground, two tiles to the east of a hull.</summary>
    private Vector2 Beside(Entity<MapGridComponent> ship)
    {
        var hull = _transform.GetWorldMatrix(ship).TransformBox(ship.Comp.LocalAABB);
        return new Vector2(hull.Right + 2f, hull.Center.Y);
    }

    /// <summary>The first, second or third of the places of one kind, in the order of their maps.</summary>
    private static WGCathedralSite? Nth(IEnumerable<WGCathedralSite> sites, WGCathedralSiteKind kind, int number)
    {
        return sites.Where(site => site.Kind == kind).OrderBy(site => site.Map?.ID).Skip(number - 1).FirstOrNull();
    }

    private void Status(IConsoleShell shell, Entity<WGCathedralWorldComponent> world)
    {
        var now = _timing.CurTime;
        shell.WriteLine(Loc.GetString("cmd-wgcathedral-status",
            ("phase", world.Comp.Phase.ToString()),
            ("next", ((int) (world.Comp.Next - now).TotalSeconds).ToString()),
            ("rises", world.Comp.Rises),
            ("gate", _transform.GetWorldPosition(world).ToString()),
            ("ground", Loc.GetString(world.Comp.Network == null ? "cmd-wgcathedral-ground-none"
                : _worlds.GroundReady(world) ? "cmd-wgcathedral-ground-ready" : "cmd-wgcathedral-ground-forming"))));
        if (world.Comp.Spot is { } spot)
            shell.WriteLine(Loc.GetString("cmd-wgcathedral-spot", ("position", spot.ToString())));
        shell.WriteLine(Loc.GetString("cmd-wgcathedral-breath", ("at", ((int) WGCathedralBreath.At(now)).ToString()),
            ("visitors", _worlds.Visitors().Count())));
        if (_feasts.On is { } feast)
            shell.WriteLine(Loc.GetString("cmd-wgcathedral-feast-status", ("feast", Loc.GetString(feast.Name))));
        if (_pews.TryGet(out var nave))
            shell.WriteLine(Loc.GetString("cmd-wgcathedral-pews", ("count", nave.Value.Comp.Count), ("seats", nave.Value.Comp.Seats.Count)));
        Folded(shell);
    }
}
