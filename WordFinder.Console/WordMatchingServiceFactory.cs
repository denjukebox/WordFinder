using WordFinder.Business;
using WordFinder.Interfaces;

namespace WordFinder.Console;

public static class WordMatchingServiceFactory
{
    private static IWordMatchingService? _instance;

    public static IWordMatchingService GetService<TWordReader, TGrouper>(bool singleton = true)
        where TWordReader : class, IWordReader, new()
        where TGrouper : class, IGrouper, new()
    {
        if (singleton)
        {
            return new WordMatchingService(new TWordReader(), new TGrouper());
        }

        _instance ??= new WordMatchingService(new TWordReader(), new TGrouper());
        return _instance;
    }
}
