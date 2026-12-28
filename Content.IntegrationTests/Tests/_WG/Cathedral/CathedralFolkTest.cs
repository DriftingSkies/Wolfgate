#nullable enable
using System;
using System.Linq;
using Content.Client._WG.Cathedral.People;
using Content.Server._WG.Cathedral.People;
using Content.Shared._WG.Cathedral.People;
using Content.Shared.Humanoid;
using Content.Shared.Humanoid.Prototypes;
using Content.Shared.Inventory;
using Robust.Client.GameObjects;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.Cathedral;

/// <summary>The people of the Shard are drawn from the game's own bodies and clothes, and those beside each other aren't alike.</summary>
[TestFixture]
[TestOf(typeof(WGFolkSystem))]
public sealed class CathedralFolkTest
{
    private static readonly ProtoId<WGFolkSetPrototype> Shard = "WGFolkShard";

    /// <summary>Everybody can be made in all of their clothes, whole, and without a picture that isn't there.</summary>
    [Test]
    public async Task EverybodyIsMade()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        var client = pair.Client;
        var proto = client.ProtoMan;
        await client.WaitAssertion(() =>
        {
            var folk = client.System<WGFolkSystem>();
            var sprites = client.System<SpriteSystem>();
            var set = proto.Index(Shard);
            Assert.Multiple(() =>
            {
                for (var i = 0; i < set.Folk.Count; i++)
                {
                    foreach (var dress in Enum.GetValues<WGFolkDress>())
                    {
                        var who = $"{set.Folk[i]}, {dress}";
                        if (folk.Draw(Shard, i, dress) is not { } made)
                        {
                            Assert.Fail($"{who} can't be made.");
                            continue;
                        }

                        var sprite = client.EntMan.GetComponent<SpriteComponent>(made);
                        var seen = sprite.AllLayers.Where(layer => layer.Visible && layer.RsiState.IsValid).ToList();
                        Assert.That(seen, Has.Count.GreaterThan(5), $"{who} is hardly there.");
                        Assert.That(seen.All(layer => layer.ActualRsi?.TryGetState(layer.RsiState, out _) == true), Is.True, $"{who} has a picture that doesn't exist.");
                        Assert.That(seen.Any(layer => layer.ActualRsi!.Path.ToString().Contains("/Clothing/robe_")), Is.EqualTo(dress == WGFolkDress.Robe), who);
                        Assert.That(seen.Count(layer => layer.RsiState.Name == "thin-equipped-HELMET"),
                            Is.EqualTo(dress == WGFolkDress.Robe && !proto.Index(set.Folk[i]).Bare ? 1 : 0), $"There is no face in the hood of {who}.");
                        // One wide marking would make all of them wide.
                        var bounds = sprites.GetLocalBounds((made, sprite));
                        Assert.That(bounds.Width, Is.LessThanOrEqualTo(1.01f), $"{who} is too wide.");
                        Assert.That(bounds.Height, Is.LessThanOrEqualTo(1.01f), $"{who} is too tall.");
                    }
                }
            });
        });

        // Nobody looks at the Shard, so none of them is kept.
        await pair.RunTicksSync(5);
        await client.WaitAssertion(() =>
        {
            Assert.That(client.EntMan.EntityQuery<MetaDataComponent>(true).Count(meta => meta.EntityPrototype?.ID == "clientsideclone"), Is.Zero);
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>Whoever walks the roads is one of them as well, with the voice their seed says and in their own robe.</summary>
    [Test]
    public async Task WalkersAreFolk()
    {
        await using var pair = await PoolManager.GetServerClient();
        var map = await pair.CreateTestMap();
        var server = pair.Server;
        var proto = server.ProtoMan;
        await server.WaitAssertion(() =>
        {
            var table = server.System<WGTimetableSystem>();
            var ground = new Entity<WGTimetableComponent>(map.MapUid, server.EntMan.AddComponent<WGTimetableComponent>(map.MapUid));
            var set = proto.Index(Shard);
            Assert.Multiple(() =>
            {
                for (var seed = 0; seed < 12; seed++)
                {
                    int? number = seed < 8 ? null : seed * 4;
                    var body = table.MakePilgrim(ground, seed, map.GridCoords, number: number);
                    var who = server.EntMan.GetComponent<WGFolkComponent>(body);
                    var folk = proto.Index(set.Folk[who.Number]);
                    var looks = server.EntMan.GetComponent<HumanoidAppearanceComponent>(body);
                    Assert.That(who.As, Is.EqualTo(WGFolkAs.Body));
                    Assert.That(looks.Species, Is.EqualTo(proto.Index(folk.Profile).Profile.Species), folk.ID);
                    if (number is { } asked)
                        Assert.That(who.Number, Is.EqualTo(asked));
                    else
                        Assert.That(looks.Sex, Is.EqualTo(WGTimetableSystem.SexOf(seed)), folk.ID);

                    Assert.That(server.System<InventorySystem>().TryGetSlotEntity(body, "outerClothing", out var robe), folk.ID);
                    Assert.That(server.EntMan.GetComponent<MetaDataComponent>(robe!.Value).EntityPrototype?.ID,
                        Is.EqualTo(proto.Index(folk.Robe).Equipment["outerClothing"].Id), folk.ID);
                    server.EntMan.DeleteEntity(body);
                }
            });
            server.EntMan.RemoveComponent<WGTimetableComponent>(map.MapUid);
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>Whoever sits beside, before or behind somebody in the nave, or stands about them in the close, isn't like them.</summary>
    [Test]
    public async Task NoTwoTogetherAreAlike()
    {
        await using var pair = await PoolManager.GetServerClient();
        var proto = pair.Server.ProtoMan;
        await pair.Server.WaitAssertion(() =>
        {
            var set = proto.Index(Shard);
            var folk = set.Folk.Select(id => proto.Index(id)).ToList();
            ProtoId<SpeciesPrototype> Kind(int i) => proto.Index(folk[WGFolk.Of(i, folk.Count)].Profile).Profile.Species;
            Assert.That(folk, Has.Count.GreaterThanOrEqualTo(48));
            Assert.That(folk.Select(who => who.ID).Distinct().Count(), Is.EqualTo(folk.Count));
            Assert.Multiple(() =>
            {
                for (var i = 0; i < folk.Count; i++)
                {
                    foreach (var apart in new[] { 1, 7, 10 })
                    {
                        var other = folk[WGFolk.Of(i + apart, folk.Count)];
                        Assert.That(folk[i].Robe != other.Robe || Kind(i) != Kind(i + apart), Is.True, $"{folk[i].ID} and {other.ID} are {apart} places apart and look alike.");
                    }
                }
            });
        });
        await pair.CleanReturnAsync();
    }
}
