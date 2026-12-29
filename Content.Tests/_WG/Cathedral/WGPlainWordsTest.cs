using Content.Server._WG.Cathedral.Laws;
using NUnit.Framework;

namespace Content.Tests._WG.Cathedral;

/// <summary>What can still be made out of somebody's words after their accent.</summary>
[TestFixture]
[TestOf(typeof(WGPlainWordsSystem))]
public sealed class WGPlainWordsTest
{
    [TestCase("It is kept.", "It isss kept.", true)]
    [TestCase("There is always room.", "Zere izz alwayzz room.", true)]
    [TestCase("It is kept.", "it is kept", true)]
    [TestCase("It is kept.", "Mmmf mf mmf.", false)]
    [TestCase("Whoever came before.", "...", false)]
    [TestCase("Nothing that was mine.", "It goes round.", false)]
    [TestCase("", "It goes round.", false)]
    public void ItCanBeMadeOut(string meant, string heard, bool can)
    {
        Assert.That(WGPlainWordsSystem.CanBeMadeOut(meant, heard), Is.EqualTo(can));
    }
}
