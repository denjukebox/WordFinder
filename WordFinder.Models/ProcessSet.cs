namespace WordFinder.Models;

public record struct ProcessSet<TGroup>(
    IEnumerable<LineResult> ToMatch,
    IEnumerable<TGroup> Groups
);
