using WordFinder.Models;

namespace WordFinder.Interfaces;

public interface IGrouper
{
    ProcessSet<TGroup> GetProcessSet<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        IEnumerable<LineResult> lineResult,
        int? targetLength = null
    );

    IEnumerable<IResultGroup> GetMatchesInGroups<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        IEnumerable<LineResult> toMatchResults,
        IEnumerable<TGroup> characterGroups
    );

    Task<IEnumerable<IResultGroup>> GetMatchesInGroupsAsync<TGroup>(
        IGroupMatchStrategy<TGroup> groupStrategy,
        IEnumerable<LineResult> toMatchResults,
        IEnumerable<TGroup> characterGroups
    );
}
