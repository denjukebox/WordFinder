namespace WordFinder.Console;

public readonly record struct Argument(string Param, object Value);

internal static class ArgumentExtensions
{
    public static T? GetArgument<T>(
        this IEnumerable<Argument> args,
        string key,
        T defaultValue = default
    )
    {
        var arg = args.FirstOrDefault(x => x.Param == key);
        return arg != default ? (T?)arg.Value : defaultValue;
    }

    public static IEnumerable<Argument> ArgumentParsing(this string[] args)
    {
        // check that param count even
        try
        {
            var argsList = new List<Argument>();
            for (var i = 0; i < args.Length; )
            {
                switch (args[i])
                {
                    case "--help":
                        argsList.Add(new Argument(args[i].Remove(0, 2), true));
                        i += 1;
                        break;
                    case "--file":
                    case "--strategy":
                        argsList.Add(new Argument(args[i].Remove(0, 2), args[i + 1]));
                        i += 2;
                        break;
                    case "--length":
                        argsList.Add(new Argument(args[i].Remove(0, 2), int.Parse(args[i + 1])));
                        i += 2;
                        break;
                    case "--async":
                        argsList.Add(new Argument(args[i].Remove(0, 2), bool.Parse(args[i + 1])));
                        i += 2;
                        break;
                    case "--showOnly":
                        argsList.Add(new Argument(args[i].Remove(0, 2), bool.Parse(args[i + 1])));
                        i += 2;
                        break;
                }
            }

            return argsList;
        }
        catch (Exception e)
        {
            System.Console.WriteLine("Failed to parse arguments: {0}", e.Message);
            return [];
        }
    }
}
