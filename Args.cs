using System.Diagnostics.CodeAnalysis;

enum Challenge
{
    First,
    Second,
}

record struct ArgsInput(string[] Input);
record struct ArgsExample;

readonly union ArgsData(ArgsInput, ArgsExample);

readonly struct Args
{
    public required int Day { get; init; }
    public required Challenge Challenge { get; init; }
    public required ArgsData Data { get; init; }

    [SetsRequiredMembers]
    public Args(List<string> args)
    {
        var dayIndex = args.IndexOf("-d");
        Day = int.Parse(args[dayIndex + 1]);

        var challengeIndex = args.IndexOf("-c");
        Challenge = args[challengeIndex + 1] switch
        {
            "1" or "f" or "first" => Challenge.First,
            "2" or "s" or "second" => Challenge.Second,
            _ => throw new Exception("unknown argument for challenge"),
        };

        if (args.IndexOf("-e") != -1)
        {
            Data = new ArgsExample();
        }
        else
        {
            var inputPath = $"./input/{Day}";
            Data = new ArgsInput
            {
                Input = File.ReadLines(inputPath).ToArray(),
            };
        }
    }
}
