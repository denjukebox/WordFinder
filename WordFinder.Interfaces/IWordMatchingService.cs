using WordFinder.Models;

namespace WordFinder.Interfaces;

public interface IWordMatchingService
{
    IStreamProvider OpenLocalFile(string? path);

    Task<IEnumerable<LineResult>> ReadLines(IStreamProvider streamProvider);

    IEnumerable<IResultGroup> GetItemGroups<TGroupStrategy, TGroup>(
        IEnumerable<LineResult> lineResult,
        int? targetLength = null
    )
        where TGroupStrategy : IGroupMatchStrategy<TGroup>, new();

    Task<IEnumerable<IResultGroup>> GetItemGroupsAsync<TGroupStrategy, TGroup>(
        IEnumerable<LineResult> lineResult,
        int? targetLength = null
    )
        where TGroupStrategy : IGroupMatchStrategy<TGroup>, new();
}
