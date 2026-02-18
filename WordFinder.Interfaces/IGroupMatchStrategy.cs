using WordFinder.Models;

namespace WordFinder.Interfaces;

public interface IGroupMatchStrategy { }

public interface IGroupMatchStrategy<TGroup> : IGroupMatchStrategy
{
    IResultGroup MakeGroup(IEnumerable<LineResult> items, LineResult source, bool isComplete);
    bool HasMatch(IEnumerable<LineResult> matches, LineResult toMatch);
    IEnumerable<TGroup> GetGroups(IEnumerable<LineResult> items, bool preferLongest = true);
    LineResult GetMatch(IEnumerable<TGroup> groups, LineResult toMatch, string currentMatch);
}
