using System;
using System.Linq;
using System.Numerics;
using Content.Shared._WG.Cathedral.Strange;
using NUnit.Framework;
using Robust.Shared.Maths;

namespace Content.Tests._WG.Cathedral;

[TestFixture, TestOf(typeof(WGLongRoad)), TestOf(typeof(WGCandleField))]
public sealed class WGCathedralStrangeTest
{
    private static readonly Vector2 Third = new(11f, 19f);
    private const float From = 84f;

    /// <summary>Whoever runs never gets out of it, whichever way they go. Whoever walks does, and so does one who begins to walk.</summary>
    [Test]
    public void OnlyWalkingEndsIt([Values(1f, -1f)] float way, [Values(0.25f, 0.5f, 0.9f)] float step)
    {
        var length = Third.Length();
        var along = way > 0 ? 0f : length * 3f;
        var held = false;
        var turns = 0;

        // It doesn't take anybody before they are in the middle.
        for (var i = 0; i < 4000; i++)
        {
            along += way * step;
            held = WGLongRoad.Holds(held, true, along, length);
            var turn = held ? WGLongRoad.Turn(along, length) : 0;
            if (turn != 0)
                turns++;
            Assert.That(turn, Is.Not.EqualTo(way), "It puts them on, not back.");
            along += turn * length;
            Assert.That(along, Is.InRange(0f, length * 3f), "They ran out of it.");
        }

        Assert.That(turns, Is.EqualTo(4000 * step / length).Within(2.5f));
        for (var i = 0; i < 400 && along is > 0f and < 62f; i++)
        {
            along += way * 0.25f;
            held = WGLongRoad.Holds(held, false, along, length);
        }

        Assert.That(held, Is.False);
        Assert.That(way > 0 ? along > length * 2.8f : along <= 0f, Is.True, "Walking doesn't end it.");

        // One who walked past the end and then runs is let be.
        Assert.That(WGLongRoad.Holds(WGLongRoad.Holds(true, false, length * 2f + 1f, length), true, length * 2f + 2f, length), Is.False);
    }

    [Test]
    public void KnowsWhereItIs()
    {
        var on = Vector2.Normalize(Third);
        var side = new Vector2(-on.Y, on.X);
        var (along, off) = WGLongRoad.Where(on * (From + 12f) + side * 3f, Third, From);
        Assert.That(along, Is.EqualTo(12f).Within(0.01f));
        Assert.That(off, Is.EqualTo(3f).Within(0.01f));
        Assert.That(WGLongRoad.Where(-on * (From + 12f), Third, From).Along, Is.LessThan(0f), "The road across from it is one too.");

        // A place named by thirds is where it says it is.
        var back = WGLongRoad.Where(WGLongRoad.At(new Vector2i((int) Third.X, (int) Third.Y), 1.5f, 2f), Third, WGLongRoad.From);
        Assert.That(back.Along, Is.EqualTo(Third.Length() * 1.5f).Within(0.01f));
        Assert.That(back.Off, Is.EqualTo(2f).Within(0.01f));
    }

    [Test]
    public void CandlesStandInRings()
    {
        var all = Enumerable.Range(0, WGCandleField.Places).Select(WGCandleField.At).ToArray();
        for (var i = 0; i < all.Length; i++)
        {
            Assert.That(all[i].Length(), Is.InRange(2.8f, 9.6f));
            for (var j = 0; j < i; j++)
                Assert.That((all[i] - all[j]).Length(), Is.GreaterThan(0.8f), $"{j} and {i} stand in one another.");
        }

        Assert.That(all[0].Length(), Is.LessThan(all[^1].Length() - 5f), "The first to come aren't the nearest.");
    }

    [Test]
    public void FlamesPoint()
    {
        Assert.Multiple(() =>
        {
            Assert.That(WGCandleField.Way(new Vector2(40f, 0f)), Is.EqualTo(0));
            Assert.That(WGCandleField.Way(new Vector2(0f, 40f)), Is.EqualTo(4));
            Assert.That(WGCandleField.Way(new Vector2(-40f, 0.1f)), Is.EqualTo(8));
            Assert.That(WGCandleField.Way(new Vector2(0f, -40f)), Is.EqualTo(12));
            Assert.That(WGCandleField.Way(new Vector2(40f, -1f)), Is.EqualTo(0));
            Assert.That(WGCandleField.Way(Vector2.Zero), Is.EqualTo(WGCandleField.Upright));
            Assert.That(WGCandleField.Step(15, 1), Is.EqualTo(0), "It goes the long way round.");
            Assert.That(WGCandleField.Step(1, 15), Is.EqualTo(0));
            Assert.That(WGCandleField.Step(3, WGCandleField.Upright), Is.EqualTo(WGCandleField.Upright));
            Assert.That(WGCandleField.Step(WGCandleField.Unlit, 5), Is.EqualTo(5));
        });
    }
}
