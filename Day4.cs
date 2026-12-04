class Day4 : IDay
{
    bool CheckFulfillsBarcode(string barcode, string candidate)
    {
        var numRequiredRepeats = 1 + barcode.Length / candidate.Length;

        var repeatedCandidate = string.Empty;
        for (int i = 0; i < numRequiredRepeats; i++) repeatedCandidate += candidate;

        var delta = repeatedCandidate.Length - barcode.Length;

        for (int repeatedCharStartIdx = 0; repeatedCharStartIdx < delta; repeatedCharStartIdx++)
        {
            bool mismatch = false;

            for (int repeatedCharIdx = repeatedCharStartIdx, barcodeIdx = 0; mismatch == false && repeatedCharIdx < repeatedCharStartIdx + barcode.Length; repeatedCharIdx++, barcodeIdx++)
            {
                var barcodeChar = barcode[barcodeIdx];

                if (barcodeChar == '?') continue;

                mismatch = barcodeChar != repeatedCandidate[repeatedCharIdx];
            }

            if (!mismatch) return true;
        }

        return false;
    }

    const string CHARSET = "roygbv";

    string ShortestInstruction(string barcode)
    {
        // Input: A graph G and a starting vertex root of G
        // Output: Goal state. The parent links trace the shortest path back to root
        //
        //  1  procedure BFS(G, root) is
        //  2      let Q be a queue
        //  3      label root as explored
        //  4      Q.enqueue(root)
        //  5      while Q is not empty do
        //  6          v := Q.dequeue()
        //  7          if v is the goal then
        //  8              return v
        //  9          for all edges from v to w in G.adjacentEdges(v) do
        // 10              if w is not labeled as explored then
        // 11                  label w as explored
        // 12                  w.parent := v
        // 13                  Q.enqueue(w)

        int failsafe = 0;
        const int FAILSAFE_MAX_ITERATIONS = 1_000_000;

        var q = new Queue<string>();
        foreach (var c in CHARSET) q.Enqueue(c.ToString());

        while (q.Count != 0)
        {
            var potentialInstructions = q.Dequeue();

            if (CheckFulfillsBarcode(barcode, potentialInstructions))
            {
                return potentialInstructions;
            }

            foreach (var c in CHARSET) q.Enqueue(potentialInstructions + c.ToString());

            if (failsafe++ > FAILSAFE_MAX_ITERATIONS) break;
        }

        throw new Exception($"nothing found after {FAILSAFE_MAX_ITERATIONS} iterations");
    }

    readonly struct ExampleData
    {
        public string Barcode { get; init; }
        public string Answer { get; init; }
    }

    public void Examples(Challenge challenge)
    {
        var exampleInput = new List<ExampleData>() {
            new() {
                Barcode = "rgbrgbrgbr",
                Answer = "rgb",
            },
            new() {
                Barcode = "?rv",
                Answer = "vr",
            },
            new() {
                Barcode = "o??v???y",
                Answer = "ovyvo",
            },
            new() {
                Barcode = "??bg?v??",
                Answer = "bvbg",
            },
            new() {
                Barcode = "??b?????",
                Answer = "b",
            },
            new() {
                Barcode = "???",
                Answer = "r",
            },
        };

        var totalNumberOfInstructionsUsed = 0;
        foreach (var example in exampleInput)
        {
            var shortestInstruction = ShortestInstruction(example.Barcode);
            totalNumberOfInstructionsUsed += shortestInstruction.Length;

            var isCorrectText = shortestInstruction == example.Answer ? "correct" : "incorrect";

            Console.WriteLine(@$"Barcode ""{example.Barcode}"" {isCorrectText} found shortest instruction ""{shortestInstruction}"" (length: {shortestInstruction.Length}) | wanted length {example.Answer.Length}");
        }

        var totalNumberOfInstructionsExpected = exampleInput.Aggregate(0, (current, next) => current + next.Answer.Length);

        Console.WriteLine($"In total {totalNumberOfInstructionsUsed} instructions were used, expected {totalNumberOfInstructionsExpected}");
    }

    public string First(string[] input)
    {
        var totalNumberOfInstructionsUsed = 0;

        foreach (var barcode in input)
        {
            totalNumberOfInstructionsUsed += ShortestInstruction(barcode).Length;
        }

        return $"Total number of instructions used: {totalNumberOfInstructionsUsed}";
    }

    public string Second(string[] input)
    {
        var barcode = string.Join("", input);

        var totalNumberOfInstructionsUsed = ShortestInstruction(barcode).Length;

        return $"Total number of instructions used: {totalNumberOfInstructionsUsed}";
    }
}
