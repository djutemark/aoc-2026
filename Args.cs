enum Challenge
{
    First,
    Second,
}

class Args
{
    public readonly int Day;
    public readonly Challenge Challenge;
    public readonly string InputPath;

    public Args(string[] args)
    {
        Day = 1;
        Challenge = Challenge.First;
        InputPath = "./input/1";
    }

    public string[] Input()
    {
        return System.IO.File.ReadLines(InputPath).ToArray();
    }
}
