using System.Text;

class Day2 : IDay
{
    const int MAX_ITERATIONS = 10_000;

    const string WAYPOINTS = "roygbv";

    int DistanceToTarget(int startPos, char target)
    {
        int numMoves = 0;

        int i = 0;
        for (i = 0; i < MAX_ITERATIONS; i++)
        {
            numMoves += 1;

            var waypointsPosition = (startPos + numMoves) % WAYPOINTS.Length;

            if (WAYPOINTS[waypointsPosition] == target)
            {
                return numMoves;
            }
        }

        throw new Exception("max iterations occurred");
    }

    string RunProgram(string input)
    {
        var totalMoves = 0;

        foreach (char nextTarget in input)
        {
            var waypointsPosition = totalMoves % WAYPOINTS.Length;

            totalMoves += DistanceToTarget(totalMoves, nextTarget);
        }

        return $"total distance traveled: {totalMoves}";
    }

    struct Challenge2Data
    {
        public required string Program { get; init; }
        public string? Rearranged { get; init; }
        public required int ExpectedDistance { get; init; }
    }

    public void Examples(Challenge challenge)
    {
        if (challenge == Challenge.First)
        {

            // A robot with program roygbv would travel a total distance of 11.
            const string program1 = "roygbv";
            const int program1distace = 11;
            // A robot with program vbgyor would travel a total distance of 30.
            const string program2 = "vbgyor";
            const int program2distace = 30;
            // A robot with program vvvvvv would travel a total distance of 35.
            const string program3 = "vvvvvv";
            const int program3distace = 35;

            var program1result = RunProgram(program1);
            Console.WriteLine($"1: {program1result}, expected: {program1distace}");

            var program2result = RunProgram(program2);
            Console.WriteLine($"2: {program2result}, expected: {program2distace}");

            var program3result = RunProgram(program3);
            Console.WriteLine($"3: {program3result}, expected: {program3distace}");
        }
        else
        {
            var programs = new Challenge2Data[] {
                // The program rybryb could be rearranged into rrbbyy, giving a total distance of 32.
                new Challenge2Data {
                    Program = "rybryb",
                    Rearranged = "rrbbyy",
                    ExpectedDistance = 32,
                },
                // The program vrvbvg could be rearranged into rvvvbg, a total distance of 33.
                new Challenge2Data {
                    Program = "vrvbvg",
                    Rearranged = "rvvvbg",
                    ExpectedDistance = 33,
                },
                // The program groovyyoyo could be rearranged for a total distance of 55.
                new Challenge2Data {
                    Program = "groovyyoyo",
                    Rearranged = null,
                    ExpectedDistance = 55,
                },
                
                // The program roygbvroygbvroygbv could be rearranged for a total distance of 103.
                new Challenge2Data {
                    Program = "roygbvroygbvroygbv",
                    Rearranged = null,
                    ExpectedDistance = 103,
                },
            };

            foreach (var program in programs)
            {
                var rearranged = Rearrange(program.Program);
                StringBuilder s = new();

                s.Append(@$"Rearranged ""{program.Program}"" into ""{rearranged}""");
                if (program.Rearranged != null)
                {
                    s.Append(@$" (example gave ""{program.Rearranged}"")");
                }
                s.AppendLine();

                var distance = RunProgram(rearranged);
                s.Append($"Which after the program ran resulted in a {distance} (example gave {program.ExpectedDistance})");

                Console.WriteLine(s.ToString());
            }
        }
    }

    struct ColorDistance
    {
        public required Char Color { get; init; }
        public required int Distance { get; init; }
    }

    // static Dictionary<char, ColorDistance[]> ColorBestDistances = new();

    ColorDistance[] BestColorsAtPosition(char colorPosition)
    {
        // red (r), orange (o), yellow (y), green (g), blue (b), and violet (v) => roygbv
        const string colors = "roygbv";

        var startPosition = WAYPOINTS.IndexOf(colorPosition);

        Dictionary<char, int> colorDistances = new();

        foreach (var c in colors)
        {
            colorDistances[c] = DistanceToTarget(startPosition, c);
        }

        var colorsByBestDistance = colorDistances.Keys.ToArray();
        colorsByBestDistance.Sort((a, b) => colorDistances[b] - colorDistances[a]);

        return colorsByBestDistance.Select(color => new ColorDistance
        {
            Color = color,
            Distance = colorDistances[color],
        }).ToArray();
    }

    private string Rearrange(string program)
    {
        // Whenever the robot is about to move, it should always get the instruction
        // that would cause it to move the furthest. So, if the robot is at an orange
        // waypoint, it would be best if the robot's next instruction were 
        // o (for distance 6); if there aren't any o instructions left,
        // the next-best instruction would be r (for distance 5), and so on.

        string rearranged = "";

        var remainingProgram = program.ToCharArray().ToList();
        var currentPos = 0;

        // I realize that the resulting rearranged program must have the same length
        // as the original, since we neither add nor remove characters.
        for (int i = 0; i < program.Length; i++)
        {
            var bestColors = BestColorsAtPosition(WAYPOINTS[currentPos % WAYPOINTS.Length]);
            ColorDistance? chosen = null;

            foreach (var cd in bestColors)
            {
                var index = remainingProgram.IndexOf(cd.Color);

                if (index != -1)
                {
                    remainingProgram.RemoveAt(index);
                    chosen = cd;
                    break;
                }
            }

            if (chosen == null) throw new NullReferenceException();

            rearranged += chosen.Value.Color;
            currentPos += chosen.Value.Distance;
        }

        return rearranged;
    }

    public string First(string[] input)
    {
        return RunProgram(input[0]);
    }

    public string Second(string[] input)
    {
        var rearranged = Rearrange(input.First());

        return RunProgram(rearranged);
    }
}

