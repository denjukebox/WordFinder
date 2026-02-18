using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Business.MatchStrategy;

public class ByteGroupMatchStrategy : IGroupMatchStrategy<ByteMatchGroup>
{
    public LineResult GetMatch(
        IEnumerable<ByteMatchGroup> groups,
        LineResult toMatch,
        string currentMatch
    )
    {
        var currentByteCount = currentMatch.Select(x => (int)x).Sum();
        var remainingByteCount = toMatch.ByteCount - currentByteCount;

        return groups
                .Where(x => x.ByteCount <= remainingByteCount)
                .OrderBy(x => Guid.NewGuid())
                .FirstOrDefault()
                .Items?.OrderBy(x => Guid.NewGuid())
                .FirstOrDefault()
            ?? default(LineResult);
    }

    public bool HasMatch(IEnumerable<LineResult> matches, LineResult toMatch)
    {
        return toMatch.ByteCount != matches.Sum(match => match.ByteCount);
    }

    public IResultGroup MakeGroup(IEnumerable<LineResult> items, LineResult source, bool isComplete)
    {
        return new ByteResultGroup(items, source, isComplete);
    }

    public IEnumerable<ByteMatchGroup> GetGroups(
        IEnumerable<LineResult> items,
        bool preferLongest = true
    )
    {
        var groups = items.GroupBy(x => x.ByteCount);
        return groups.Select(group => new ByteMatchGroup(
            group.Key,
            preferLongest
                ? group.OrderByDescending(line => line.ByteCount)
                : group.OrderBy(line => line.ByteCount)
        ));
    }
}
