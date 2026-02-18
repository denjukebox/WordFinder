// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.Reflection;
using WordFinder.Business.Grouper;
using WordFinder.Business.Ingestion;
using WordFinder.Business.MatchStrategy;
using WordFinder.Interfaces;
using WordFinder.Models;

namespace WordFinder.Console;

internal static class Program
{
    private static readonly Stopwatch StopWatch = new();

    private static readonly IWordMatchingService MatchingService =
        WordMatchingServiceFactory.GetService<WordReader, Grouper>();

    public static async Task Main(string[] args)
    {
        var parameters = args.ArgumentParsing().ToList();
        if (parameters.GetArgument("help", false))
        {
            System.Console.WriteLine(
                "Usage: --help --file \"filepath\" --strategy \"groupingStrategy\" --async \"bool\" --length \"int\"  --showOnly \"bool\" "
            );
            return;
        }

        var targetLength = parameters.GetArgument<int?>("length");
        var async = parameters.GetArgument("async", true);
        var file = parameters.GetArgument<string>(
            "file",
            $"{Environment.CurrentDirectory}/input.txt"
        );
        // Also try a different weird sorter, ByteCountGroupMatchStrategy
        var matchStrategy = parameters.GetArgument<string>(
            "strategy",
            nameof(CharacterGroupMatchStrategy)
        );

        System.Console.WriteLine("Processing");
        StopWatch.Start();
        var streamProvider = MatchingService.OpenLocalFile(file);
        var lineResults = await MatchingService.ReadLines(streamProvider);
        var result = await ExecuteMatching(async, matchStrategy, lineResults, targetLength);
        StopWatch.Stop();
        System.Console.WriteLine("Done!");

        var showOnly = parameters.GetArgument<bool?>("showOnly");
        PrintResults(result.ToList(), StopWatch, showOnly);
    }

    private static async Task<IEnumerable<IResultGroup>> ExecuteMatching(
        bool async,
        string? groupingStrategy,
        IEnumerable<LineResult> lineResults,
        int? targetLength
    )
    {
        var groupStrats = Assembly
            .GetAssembly(typeof(WordFinder.Business.Assembly))
            ?.GetTypes()
            .Where(x => typeof(IGroupMatchStrategy).IsAssignableFrom(x))
            .ToList();
        if (groupStrats == null || !groupStrats.Any())
        {
            throw new ArgumentException($"No GroupingStrategies not found");
        }

        var groupStrategy = groupStrats.FirstOrDefault(x =>
            x.Name.Equals(groupingStrategy, StringComparison.InvariantCultureIgnoreCase)
        );
        if (groupStrategy == null)
        {
            throw new ArgumentException($"Strategy {groupingStrategy} not found");
        }

        var getItemGroupsMethod = typeof(IWordMatchingService).GetMethod(
            async
                ? nameof(IWordMatchingService.GetItemGroupsAsync)
                : nameof(IWordMatchingService.GetItemGroups),
            BindingFlags.Public | BindingFlags.Instance
        );
        if (getItemGroupsMethod == null)
        {
            return [];
        }

        var groupType = groupStrategy.GetInterfaces()[0].GetGenericArguments()[0];

        var typedGetItemGroupsMethod = getItemGroupsMethod.MakeGenericMethod(
            groupStrategy,
            groupType
        );

        var methodResult = typedGetItemGroupsMethod.Invoke(
            MatchingService,
            [lineResults, targetLength]
        );
        if (methodResult == null)
        {
            return [];
        }

        if (!async)
        {
            return (IEnumerable<IResultGroup>)methodResult;
        }

        var task = (Task<IEnumerable<IResultGroup>>)methodResult;
        await task.ConfigureAwait(false);
        return task.Result;
    }

    private static void PrintResults(
        List<IResultGroup> matches,
        Stopwatch stopWatch,
        bool? showOnly
    )
    {
        foreach (
            var match in matches
                .OrderByDescending(x => x.IsComplete)
                .Where(x => showOnly == null || x.IsComplete == showOnly)
        )
        {
            System.Console.WriteLine(match);
        }

        System.Console.WriteLine(
            $"Completed work in {stopWatch.Elapsed}, matches: {matches.Count(x => x.IsComplete)} out of {matches.Count}"
        );
        stopWatch.Reset();
    }
}
