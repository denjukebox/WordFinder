using System.Text;
using WordFinder.Business.MatchStrategy;
using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Business.Tests;

public class WordMatchingServiceTests
{
    private readonly WordMatchingService _service = new WordMatchingService(
        new TestWordReader(),
        new TestGrouper()
    );

    [Test]
    public async Task ReadLines()
    {
        var text = $"firstline{Environment.NewLine}secondline";
        var streamProvider = new TestStreamProvider(text);

        var expected = new[] { new LineResult("firstline"), new LineResult("secondline") };

        var result = await _service.ReadLines(streamProvider);

        Assert.That(result, Is.EquivalentTo(expected));
    }

    [Test]
    public async Task GetItemGroups()
    {
        var input = new[] { new LineResult("firstline"), new LineResult("secondline") };
        var result = await _service.GetItemGroupsAsync<
            CharacterGroupMatchStrategy,
            CharacterMatchGroup
        >(input);

        foreach (var group in result)
        {
            Assert.That(group.Source.FullText, Is.EquivalentTo(group.Items.First().FullText));
        }
    }

    private class TestStreamProvider(string streamText) : IStreamProvider
    {
        public Stream GetStream()
        {
            return new MemoryStream(Encoding.UTF8.GetBytes(streamText));
        }
    }

    private class TestWordReader : IWordReader
    {
        public async Task<IEnumerable<LineResult>> ReadAllLinesAsync(Stream fileStream)
        {
            var reader = new StreamReader(fileStream);
            var line = await reader.ReadToEndAsync();
            var lines = line.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            return lines.Select(x => new LineResult(x));
        }
    }

    private class TestGrouper : IGrouper
    {
        public ProcessSet<TGroup> GetProcessSet<TGroup>(
            IGroupMatchStrategy<TGroup> groupStrategy,
            IEnumerable<LineResult> lineResult,
            int? targetLength = null
        )
        {
            return new ProcessSet<TGroup>(lineResult, Array.Empty<TGroup>());
        }

        public IEnumerable<IResultGroup> GetMatchesInGroups<TGroup>(
            IGroupMatchStrategy<TGroup> groupStrategy,
            IEnumerable<LineResult> toMatchResults,
            IEnumerable<TGroup> characterGroups
        )
        {
            return toMatchResults.Select(x =>
                (IResultGroup)
                    new CharacterResultGroup(toMatchResults, toMatchResults.FirstOrDefault(), true)
            );
        }

        public Task<IEnumerable<IResultGroup>> GetMatchesInGroupsAsync<TGroup>(
            IGroupMatchStrategy<TGroup> groupStrategy,
            IEnumerable<LineResult> toMatchResults,
            IEnumerable<TGroup> characterGroups
        )
        {
            return Task.FromResult<IEnumerable<IResultGroup>>([
                new CharacterResultGroup(toMatchResults, toMatchResults.FirstOrDefault(), true),
            ]);
        }
    }
}
