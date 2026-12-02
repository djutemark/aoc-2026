class Day1 : IDay
{
    string Solve(string[] input, Challenge challenge)
    {
        Dictionary<int, int> bucketWithCount = new();

        foreach (var line in input)
        {
            var id = int.Parse(line);

            bucketWithCount[id] = (bucketWithCount.GetValueOrDefault(id, 0)) + 1;
        }

        var ids = bucketWithCount.Keys.ToArray();
        ids.Sort((a, b) =>
        {
            int result;

            if (challenge == Challenge.First)
            {
                result = bucketWithCount[b] - bucketWithCount[a];
            }
            else
            {
                result = bucketWithCount[a] - bucketWithCount[b];
            }

            return result;
        });

        var firstThreeIds = ids.Take(3).ToArray();

        var result = firstThreeIds.Aggregate(1, (current, next) => current * next);

        return $"the first three ids are: {string.Join(", ", firstThreeIds)}, which multiplied together becomes: {result}";
    }

    static readonly string[] input = new[] {
        "57",
        "57",
        "55",
        "57",
        "76",
        "78",
        "57",
        "45",
        "43",
        "78",
        "43",
        "76",
        "43",
        "78",
        "57",
        "45",
        "57",
        "76",
        "43",
        "43",
        "76",
    };

    public void Examples(Challenge challenge)
    {
        Solve(input, Challenge.First);
    }

    public string First(string[] input)
    {
        return Solve(input, Challenge.First);
    }

    public string Second(string[] input)
    {
        return Solve(input, Challenge.Second);
    }
}
