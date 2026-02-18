using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Business.MatchStrategy;

public class CharacterGroupMatchStrategy : IGroupMatchStrategy<CharacterMatchGroup>
{
    public virtual LineResult GetMatch(
        IEnumerable<CharacterMatchGroup> groups,
        LineResult toMatch,
        string currentMatch
    )
    {
        var remainingLength = toMatch.Length - currentMatch.Length;
        var offsetCharacter = toMatch.FullText[currentMatch.Length];

        var characterGroupMatch = groups.FirstOrDefault(x => x.FirstCharacter == offsetCharacter);
        if (characterGroupMatch == default)
        {
            return default;
        }

        var fullTextMatch = characterGroupMatch
            .Items.Where(x => x.Length <= remainingLength)
            .FirstOrDefault(x =>
                string.Compare(
                    currentMatch + x.FullText,
                    toMatch.FullText[..(currentMatch.Length + x.FullText.Length)],
                    StringComparison.OrdinalIgnoreCase
                ) == 0
            );

        return fullTextMatch;
    }

    public IResultGroup MakeGroup(IEnumerable<LineResult> items, LineResult source, bool isComplete)
    {
        return new CharacterResultGroup(items, source, isComplete);
    }

    public bool HasMatch(IEnumerable<LineResult> matches, LineResult toMatch)
    {
        return toMatch.Length != matches.Sum(x => x.Length);
    }

    public virtual IEnumerable<CharacterMatchGroup> GetGroups(
        IEnumerable<LineResult> items,
        bool preferLongest = true
    )
    {
        var groups = items.GroupBy(x => x.FirstChar);
        return groups
            .Select(group => new CharacterMatchGroup(
                group.Key,
                preferLongest
                    ? group.OrderByDescending(line => line.Length)
                    : group.OrderBy(line => line.Length)
            ))
            .ToList();
    }
}
