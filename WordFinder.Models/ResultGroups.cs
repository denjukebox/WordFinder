namespace WordFinder.Models;

public interface IResultGroup
{
    bool IsComplete { get; init; }
    LineResult Source { get; init; }
    IEnumerable<LineResult> Items { get; init; }
};

public readonly record struct CharacterResultGroup(
    IEnumerable<LineResult> Items,
    LineResult Source,
    bool IsComplete
) : IResultGroup
{
    public override string ToString()
    {
        var fullTextItems = Items.Select(x => $"[{x.FullText}]");
        return $"{string.Join("+", fullTextItems)} = [{Source.FullText}] (Complete: {IsComplete})";
    }
}

public readonly record struct ByteResultGroup(
    IEnumerable<LineResult> Items,
    LineResult Source,
    bool IsComplete
) : IResultGroup
{
    public override string ToString()
    {
        var byteCountItems = Items.Select(x => $"[{x.ByteCount}]");
        var totalText = string.Join("", Items.Select(x => x.FullText));
        return $"{string.Join("+", byteCountItems)} = [{Source.ByteCount}] [{totalText}]:[{Source.FullText}] (Complete: {IsComplete})";
    }
}
