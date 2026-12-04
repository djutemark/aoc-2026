var a = new Args([.. args]);

IDay day = a.Day switch
{
    1 => new Day1(),
    2 => new Day2(),
    3 => new Day3(),
    4 => new Day4(),
    _ => throw new Exception("day not implemented"),
};

if (a.Data is ArgsExample)
{
    day.Examples(a.Challenge);
}
else if (a.Data is ArgsInput argsInput)
{
    var solution = a.Challenge switch
    {
        Challenge.First => day.First(argsInput.Input),
        Challenge.Second => day.Second(argsInput.Input),
        _ => throw new Exception("unkown challenge"),
    };

    Console.WriteLine($"solution: {solution}");
}
