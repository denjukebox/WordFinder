using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Business.Grouper;

public class Grouper : IGrouper
{
    public ProcessSet<TGroup> GetProcessSet<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        IEnumerable<LineResult> lineResult,
        int? targetLength = null
    )
    {
        targetLength = targetLength ?? lineResult.Max(x => x.Length);
        var toMatch = lineResult.Where(x => x.Length == targetLength).ToList();
        var groups = groupStrategy.GetGroups(lineResult.Where(x => !toMatch.Contains(x))).ToList();
        return new ProcessSet<TGroup>(toMatch, groups);
    }

    public IEnumerable<IResultGroup> GetMatchesInGroups<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        IEnumerable<LineResult> toMatchResults,
        IEnumerable<TGroup> groups
    )
    {
        return toMatchResults
            .Select(toMatch => GetGroupMatches(groupStrategy, toMatch, groups))
            .ToList();
    }

    public async Task<IEnumerable<IResultGroup>> GetMatchesInGroupsAsync<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        IEnumerable<LineResult> toMatchResults,
        IEnumerable<TGroup> groups
    )
    {
        var tasks = toMatchResults.Select(toMatch =>
            Task.Run(() => GetGroupMatches(groupStrategy, toMatch, groups))
        );

        var matches = await Task.WhenAll(tasks);
        return matches;
    }

    private static IResultGroup GetGroupMatches<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        LineResult toMatch,
        IEnumerable<TGroup> groups
    )
    {
        var resultMatches = new List<LineResult>();
        while (groupStrategy.HasMatch(resultMatches, toMatch))
        {
            var currentMatch = string.Join("", resultMatches.Select(x => x.FullText));
            var possibleMatch = groupStrategy.GetMatch(groups, toMatch, currentMatch);
            if (possibleMatch == default)
            {
                return groupStrategy.MakeGroup(resultMatches, toMatch, false);
            }

            resultMatches.Add(possibleMatch);
        }

        return groupStrategy.MakeGroup(resultMatches, toMatch, true);
    }
}
