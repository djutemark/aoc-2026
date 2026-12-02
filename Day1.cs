class Day1
{
    public string Solve(string[] input)
    {
        Dictionary<int, int> bucketWithCount = new();

        foreach (var line in input)
        {
            var id = int.Parse(line);

            bucketWithCount[id] = (bucketWithCount.GetValueOrDefault(id, 0)) + 1;
        }

        var ids = bucketWithCount.Keys.ToArray();
        ids.Sort((a, b) => bucketWithCount[b] - bucketWithCount[a]);

        var firstThreeIds = ids.Take(3).ToArray();

        var result = firstThreeIds.Aggregate(1, (current, next) => current * next);

        return $"the first three ids are: {string.Join(", ", firstThreeIds)}, which multiplied together becomes: {result}";
    }
}
