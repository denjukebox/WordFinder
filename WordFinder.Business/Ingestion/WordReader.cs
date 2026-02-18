using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Business.Ingestion;

public class WordReader : IWordReader
{
    public async Task<IEnumerable<LineResult>> ReadAllLinesAsync(Stream fileStream)
    {
        if (fileStream == null)
        {
            throw new NullReferenceException("No filestream given");
        }

        using var streamReader = new StreamReader(fileStream);

        var readingResults = new List<LineResult>();
        while (await streamReader.ReadLineAsync() is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            readingResults.Add(new LineResult(line));
        }

        return readingResults;
    }
}
