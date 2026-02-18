namespace WordFinder.Models;

public interface IMatchGroup;

public readonly record struct CharacterMatchGroup(
    char FirstCharacter,
    params IEnumerable<LineResult> Items
) : IMatchGroup;

public readonly record struct ByteMatchGroup(int ByteCount, params IEnumerable<LineResult> Items)
    : IMatchGroup;
