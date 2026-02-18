using WordFinder.Business.Streams;
using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Business;

public class WordMatchingService(IWordReader reader, IGrouper grouper) : IWordMatchingService
{
    public IStreamProvider OpenLocalFile(string? path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            throw new FileNotFoundException("File not found");
        }

        return new FileStreamProvider(path, FileMode.Open);
    }

    public async Task<IEnumerable<LineResult>> ReadLines(IStreamProvider streamProvider)
    {
        if (streamProvider == null)
        {
            throw new ArgumentNullException(
                nameof(streamProvider),
                "The input is not initialized."
            );
        }

        var stream = streamProvider.GetStream();
        if (stream == null)
        {
            throw new ArgumentNullException(nameof(stream), "The stream is not initialized.");
        }

        return await reader.ReadAllLinesAsync(stream);
    }

    public IEnumerable<IResultGroup> GetItemGroups<TGroupStrategy, TGroup>(
        IEnumerable<LineResult> lineResult,
        int? targetLength = null
    )
        where TGroupStrategy : IGroupMatchStrategy<TGroup>, new()
    {
        if (!lineResult.Any())
        {
            return [];
        }

        var groupStrategy = new TGroupStrategy();
        var processSet = grouper.GetProcessSet(groupStrategy, lineResult, targetLength);
        return grouper.GetMatchesInGroups(groupStrategy, processSet.ToMatch, processSet.Groups);
    }

    public async Task<IEnumerable<IResultGroup>> GetItemGroupsAsync<TGroupStrategy, TGroup>(
        IEnumerable<LineResult> lineResult,
        int? targetLength = null
    )
        where TGroupStrategy : IGroupMatchStrategy<TGroup>, new()
    {
        if (!lineResult.Any())
        {
            return [];
        }

        var groupStrategy = new TGroupStrategy();
        var processSet = grouper.GetProcessSet(groupStrategy, lineResult, targetLength);
        return await grouper.GetMatchesInGroupsAsync(
            groupStrategy,
            processSet.ToMatch,
            processSet.Groups
        );
    }
}
