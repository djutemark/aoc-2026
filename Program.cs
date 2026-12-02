var a = new Args(args);

IDay day = a.Day switch
{
    1 => new Day1(),
    2 => new Day2(),
    _ => throw new Exception("day not implemented"),
};

if (a.RunExamples)
{
    day.Examples(a.Challenge);
}
else
{
    var solution = a.Challenge switch
    {
        Challenge.First => day.First(a.Input),
        Challenge.Second => day.Second(a.Input),
        _ => throw new Exception("unkown challenge"),
    };

    Console.WriteLine($"solution: {solution}");
}
