namespace WordFinder.Models;

public readonly record struct LineResult(string FullText)
{
    public int Length { get; } = FullText.Length;
    public char FirstChar { get; } = FullText[0];
    public int ByteCount { get; } = FullText.Select(x => (int)x).Sum();
}
