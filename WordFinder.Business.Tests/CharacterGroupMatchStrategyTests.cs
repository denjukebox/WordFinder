using WordFinder.Business.MatchStrategy;
using WordFinder.Models;

namespace WordFinder.Business.Tests;

public class CharacterGroupMatchStrategyTests
{
    private readonly CharacterGroupMatchStrategy _strategy = new CharacterGroupMatchStrategy();

    [Test]
    public void GetMatch_DoubleMatch()
    {
        var groups = new[]
        {
            new CharacterMatchGroup('a', new LineResult("aba"), new LineResult("alt")),
            new CharacterMatchGroup('b', new LineResult("bra"), new LineResult("bow")),
            new CharacterMatchGroup('C', new LineResult("cro"), new LineResult("ove")),
        };

        var toMatch = new LineResult("altbow");

        var altResult = _strategy.GetMatch(groups, toMatch, string.Empty);
        Assert.That(groups[0].Items.ElementAt(1), Is.EqualTo(altResult));

        var bowResult = _strategy.GetMatch(groups, toMatch, "alt");
        Assert.That(groups[1].Items.ElementAt(1), Is.EqualTo(bowResult));
    }
}
