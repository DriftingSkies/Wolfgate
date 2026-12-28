using System;
using System.Numerics;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.World;
using NUnit.Framework;
using Robust.Shared.Maths;

namespace Content.Tests._WG.Cathedral;

/// <summary>The Shard's disc: the shadow that tells the time, and how it comes and goes.</summary>
[TestFixture]
[TestOf(typeof(WGCathedralOrbit))]
public sealed class WGCathedralOrbitTest
{
    /// <summary>Wherever its star stands, the steeple's shadow lies across chapel n at stroke n, as it does on the ground.</summary>
    [Test]
    public void TheShadowLiesOnTheRightChapel([Values(0f, 1f, 2.5f, 4f, 5.5f)] float bearing)
    {
        var body = WGCathedralOrbit.OnBody(WGCathedralOrbit.Sun(new Angle(bearing).ToVec()));
        for (var breath = 0; breath < 200; breath += 7)
        {
            var now = TimeSpan.FromSeconds(breath * WGCathedralBreath.Length + WGCathedralBreath.Stroke);
            var turn = WGCathedralOrbit.Turn(now, body);
            // A thing on the ground at a longitude is seen at that and the turn; the shadow points away from the sun.
            var ground = WGCathedralOrbit.OnGround(body, turn);
            var shadow = Math.Atan2(-ground.X, -ground.Z);
            var chapel = WGCathedralOrbit.ChapelAt(WGCathedralBreath.Over(now, WGCathedralBreath.Round));
            Assert.That(Math.Abs(Angle.ShortestDistance(shadow, chapel).Theta), Is.LessThan(0.01), $"Breath {breath}");
        }
    }

    /// <summary>It turns a sixth of the way round to a breath and never jumps, hours into a round too.</summary>
    [Test]
    public void ItTurnsAtOnePace([Values(0, 40000)] int from)
    {
        var body = WGCathedralOrbit.OnBody(WGCathedralOrbit.Sun(Vector2.One));
        var last = WGCathedralOrbit.Turn(TimeSpan.FromSeconds(from), body);
        for (var second = 1; second < 900; second++)
        {
            var turn = WGCathedralOrbit.Turn(TimeSpan.FromSeconds(from + second), body);
            Assert.That(turn, Is.InRange(0f, MathF.Tau));
            Assert.That(Angle.ShortestDistance(last, turn).Theta, Is.EqualTo(Math.Tau / 432).Within(1e-3));
            last = turn;
        }
    }

    /// <summary>The steeple comes first and the ring last, it leaves the way it came, and it is never seen to breathe by halves.</summary>
    [Test]
    public void ItComesAndGoes()
    {
        var rose = TimeSpan.FromSeconds(10 * WGCathedralBreath.Length + WGCathedralBreath.Stroke);
        var goes = rose + TimeSpan.FromSeconds(20 * WGCathedralBreath.Length - WGCathedralOrbit.Leaves);
        WGCathedralPose At(double seconds) => WGCathedralOrbit.Pose(rose + TimeSpan.FromSeconds(seconds), rose, goes, false);

        Assert.That(At(0), Is.EqualTo(new WGCathedralPose(0f, 0f, 0f, 0f, 1f)));
        Assert.That(At(6.4).Tip, Is.EqualTo(1f));
        Assert.That(At(6.4).Laid, Is.Zero);
        Assert.That(At(27).Ring, Is.Zero);
        Assert.That(At(40), Is.EqualTo(new WGCathedralPose(1f, 1f, 1f, 1f, 1f)));

        // Whenever it starts or stops holding its breath, the breath is one that stands shut.
        var still = 1f;
        for (var second = 0.0; second < 20 * WGCathedralBreath.Length; second += 0.5)
        {
            var pose = At(second);
            if (!pose.Still.Equals(still))
                Assert.That(WGCathedralBreath.Open(WGCathedralBreath.At(rose + TimeSpan.FromSeconds(second))), Is.LessThan(0.001f), $"At {second} s");
            still = pose.Still;
        }

        var end = 20 * WGCathedralBreath.Length;
        Assert.That(At(end), Is.EqualTo(new WGCathedralPose(0f, 0f, 0f, 0f, 1f)));
        Assert.That(At(end - 30).Laid, Is.EqualTo(At(20).Laid).Within(0.001f));

        // In the pocket the steeple is left hanging.
        var left = WGCathedralOrbit.Pose(goes + TimeSpan.FromMinutes(5), null, goes, true);
        Assert.That(left, Is.EqualTo(new WGCathedralPose(1f, 1f, 0f, 0f, 1f)));
    }

    [Test]
    public void AChapelsLampBurnsLowerAsItLosesItsParts()
    {
        Assert.That(WGCathedralOrbit.Lamp(WGChapelState.Broken, 1f), Is.Zero);
        Assert.That(WGCathedralOrbit.Lamp(WGChapelState.Stands, 0f), Is.EqualTo(0.4f));
        Assert.That(WGCathedralOrbit.Lamp(WGChapelState.Stands, 1f), Is.EqualTo(1f));
        Assert.That(WGCathedralOrbit.Lamp(WGChapelState.Turned, 0.2f), Is.EqualTo(2f));
    }
}
