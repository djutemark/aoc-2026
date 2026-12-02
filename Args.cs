enum Challenge
{
    First,
    Second,
}

struct Args
{
    public int Day { get; init; }
    public Challenge Challenge { get; init; }
    public string[] Input { get; init; }
    public bool RunExamples { get; init; }

    public Args(string[] args)
    {
        Day = 2;
        Challenge = Challenge.Second;
        RunExamples = false;

        var inputPath = "./input/2";

        Input = System.IO.File.ReadLines(inputPath).ToArray();
    }
}
