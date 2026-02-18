using WordFinder.Models;

namespace WordFinder.Interfaces;

public interface IWordReader
{
    Task<IEnumerable<LineResult>> ReadAllLinesAsync(Stream fileStream);
}
