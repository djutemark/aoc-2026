class Day4 : IDay
{
    enum Instruction
    {
        Unknown,
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet,
    }

    static Instruction ParseInstruction(char instruction)
    {
        return instruction switch
        {
            'r' => Instruction.Red,
            'o' => Instruction.Orange,
            'g' => Instruction.Green,
            'y' => Instruction.Yellow,
            'b' => Instruction.Blue,
            'v' => Instruction.Violet,
            '?' => Instruction.Unknown,
            _ => throw new Exception($"cannot parse {instruction} into an instruction"),
        };
    }

    static Instruction[] ParseInstructions(string instructions)
    {
        return [.. instructions.Select(ParseInstruction)];
    }

    static bool CheckFulfillsBarcode(Instruction[] barcode, Instruction[] candidate)
    {
        var numRequiredRepeats = 1 + barcode.Length / candidate.Length;

        var repeatedCandidateCount = numRequiredRepeats * candidate.Length;

        var repeatedCandidate = new Instruction[repeatedCandidateCount];

        for (int i = 0; i < repeatedCandidateCount; i++)
        {
            repeatedCandidate[i] = candidate[i % candidate.Length];
        }

        var delta = repeatedCandidate.Length - barcode.Length;

        for (int repeatedCharStartIdx = 0; repeatedCharStartIdx < delta; repeatedCharStartIdx++)
        {
            bool mismatch = false;

            for (int repeatedCharIdx = repeatedCharStartIdx, barcodeIdx = 0; mismatch == false && repeatedCharIdx < repeatedCharStartIdx + barcode.Length; repeatedCharIdx++, barcodeIdx++)
            {
                var barcodeChar = barcode[barcodeIdx];

                if (barcodeChar == Instruction.Unknown) continue;

                mismatch = barcodeChar != repeatedCandidate[repeatedCharIdx];
            }

            if (!mismatch) return true;
        }

        return false;
    }

    static bool CheckFulfillsPartialBarcode(Instruction[] barcode, Instruction[] candidate)
    {
        var candidateDoubled = new Instruction[candidate.Length * 2];

        for (int i = 0; i < candidateDoubled.Length; i++)
        {
            candidateDoubled[i] = candidate[i % candidate.Length];
        }

        for (int subcandidateStartIdx = 0; subcandidateStartIdx < candidate.Length; subcandidateStartIdx++)
        {
            int subcandidateEndIdx = subcandidateStartIdx + candidate.Length;

            for (int i = 0; i < barcode.Length; i++)
            {
                bool matchedLast = true;

                for (int j = subcandidateStartIdx, bj = 0; j < subcandidateEndIdx && matchedLast; j++, bj++)
                {
                    var barchodeCharToTest = barcode[bj];
                    var candidateCharToTest = candidateDoubled[j];

                    matchedLast = barchodeCharToTest == candidateCharToTest || barchodeCharToTest == Instruction.Unknown;
                }

                if (matchedLast)
                {
                    return true;
                }
            }
        }

        return false;
    }

    const string CHARSET = "roygbv";

    static Instruction[] ShortestInstruction(Instruction[] barcode)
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

        var q = new Queue<Instruction[]>(barcode.Length * 6); // 6 = number of different instructions
        foreach (var c in CHARSET) q.Enqueue([ParseInstruction(c)]);

        while (q.Count != 0 && failsafe++ < FAILSAFE_MAX_ITERATIONS)
        {
            var potentialInstructions = q.Dequeue();

            if (CheckFulfillsBarcode(barcode, potentialInstructions))
            {
                bool fulfillsPartialBarcode = CheckFulfillsPartialBarcode(barcode, potentialInstructions);

                if (CheckFulfillsPartialBarcode(barcode, potentialInstructions) && fulfillsPartialBarcode)
                {
                    return potentialInstructions;
                }
            }

            foreach (var c in CHARSET) q.Enqueue([.. potentialInstructions, ParseInstruction(c)]);
        }

        throw new Exception($"nothing found after {FAILSAFE_MAX_ITERATIONS} iterations");
    }

    readonly struct ExampleData
    {
        public Instruction[] Barcode { get; init; }
        public Instruction[] Answer { get; init; }
    }

    public void Examples(Challenge challenge)
    {
        var exampleInput = new List<ExampleData>() {
            // new() {
            //     Barcode = ParseInstructions("rgbrgbrgbr"),
            //     Answer = ParseInstructions("rgb"),
            // },
            // new() {
            //     Barcode = ParseInstructions("?rv"),
            //     Answer = ParseInstructions("vr"),
            // },
            // new() {
            //     Barcode = ParseInstructions("o??v???y"),
            //     Answer = ParseInstructions("ovyvo"),
            // },
            // new() {
            //     Barcode = ParseInstructions("??bg?v??"),
            //     Answer = ParseInstructions("bvbg"),
            // },
            // new() {
            //     Barcode = ParseInstructions("??b?????"),
            //     Answer = ParseInstructions("b"),
            // },
            // new() {
            //     Barcode = ParseInstructions("???"),
            //     Answer = ParseInstructions("r"),
            // },
            new() {
                Barcode = ParseInstructions("r?vo?go"),
                Answer = ParseInstructions("rrvorgo"),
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
            totalNumberOfInstructionsUsed += ShortestInstruction(ParseInstructions(barcode)).Length;
        }

        return $"Total number of instructions used: {totalNumberOfInstructionsUsed}";
    }

    public string Second(string[] input)
    {
        var barcode = input.Aggregate<string, Instruction[]>([], (current, next) => [.. current, .. ParseInstructions(next)]);

        var totalNumberOfInstructionsUsed = ShortestInstruction(barcode).Length;

        return $"Total number of instructions used: {totalNumberOfInstructionsUsed}";
    }
}
