using System.Diagnostics.CodeAnalysis;

class Day3 : IDay
{
    readonly struct ExampleData
    {
        public required string[] Map { get; init; }
        public required int NumberOfSquares { get; init; }
    }

    [method: SetsRequiredMembers]
    readonly struct Position(int x, int y)
    {
        public required readonly int X { get; init; } = x;
        public required readonly int Y { get; init; } = y;

        public string AsString => $"({X}, {Y})";

        public static Position operator +(Position left, Position right) => new Position(left.X + right.X, left.Y + right.Y);

        public static Position operator -(Position left, Position right) => new(left.X - right.X, left.Y - right.Y);

        public static Position operator *(Position left, int scalar) => new(left.X * scalar, left.Y * scalar);

        public bool IsWithinSquareWithSide(int side) => X >= 0 && X < side && Y >= 0 && Y < side;
    }

    readonly struct Square
    {
        public readonly Position C0;
        public readonly Position C1;
        public readonly Position C2;
        public readonly Position C3;

        public Square(Position c0, Position c1, Position c2, Position c3)
        {
            C0 = c0;
            C1 = c1;
            C2 = c2;
            C3 = c3;
        }

        public Square Sorted()
        {
            var corners = new Position[] { C0, C1, C2, C3 };
            corners.Sort((a, b) =>
            {
                if (a.X != b.X)
                {
                    return b.X - a.X;
                }

                return b.Y - a.Y;
            });

            return new Square(corners[0], corners[1], corners[2], corners[3]);
        }

        public override string ToString()
        {
            return $"{{{C0.AsString}, {C1.AsString}, {C2.AsString}, {C3.AsString}}}";
        }
    }

    static int CountSquares(string[] map, bool checkRotated)
    {
        var rowLength = map[0].Length;
        var numRows = map.Length;

        var squares = new List<Square>();

        // Find two squares followed by each other
        // Then see if there's another row with that exact count
        for (int rowIndex = 0; rowIndex < numRows; rowIndex++)
        {
            var row = map[rowIndex];

            for (int startPositionIndex = 0; startPositionIndex < rowLength; startPositionIndex++)
            {
                if (row[startPositionIndex] == '#')
                {
                    for (int nextPositionIndex = startPositionIndex + 1; nextPositionIndex < rowLength; nextPositionIndex++)
                    {
                        if (row[nextPositionIndex] == '#')
                        {
                            var positionDelta = nextPositionIndex - startPositionIndex;

                            var nextRowIndex = rowIndex + positionDelta;
                            if (nextRowIndex >= numRows) continue;

                            var nextRow = map[nextRowIndex];

                            if (nextRow[startPositionIndex] == '#' && nextRow[nextPositionIndex] == '#')
                            {
                                squares.Add(new Square(new(startPositionIndex, rowIndex), new(nextPositionIndex, rowIndex), new(startPositionIndex, nextRowIndex), new(nextPositionIndex, nextRowIndex)));
                            }
                        }
                    }

                    if (checkRotated)
                    {
                        //    (x1, y1) => (y2, x1)
                        // => (y1, x2)    (x2, y2)
                        // Abs(x1 - y1) = Abs(x2 - y2)

                        var topLeft = new Position(startPositionIndex, rowIndex);

                        for (var y2 = rowIndex + 1; y2 < numRows; y2++)
                        {
                            for (var x2 = 0; x2 < rowLength; x2++)
                            {
                                var lowerRight = new Position(x2, y2);

                                if (lowerRight.IsWithinSquareWithSide(numRows) && map[lowerRight.Y][lowerRight.X] == '#')
                                {
                                    var d = lowerRight - topLeft;

                                    for (int i = 0; i < 2; i++)
                                    {
                                        var modifier = i == 0 ? 1 : -1;

                                        var perpendicular = new Position(-d.Y, d.X) * modifier;

                                        var topRight = topLeft + perpendicular;
                                        var lowerLeft = lowerRight + perpendicular;

                                        // Console.WriteLine($"topRight = {topRight.AsString} => within square ? {topRight.IsWithinSquareWithSide(rowLength)}");
                                        // Console.WriteLine($"lowerLeft = {lowerLeft.AsString} => within square ? {lowerLeft.IsWithinSquareWithSide(rowLength)}");

                                        if (topRight.IsWithinSquareWithSide(rowLength) && map[topRight.Y][topRight.X] == '#' && lowerLeft.IsWithinSquareWithSide(rowLength) && map[lowerLeft.Y][lowerLeft.X] == '#')
                                        {
                                            squares.Add(new(new(topLeft.X, topLeft.Y), new(topRight.X, topRight.Y), new(lowerLeft.X, lowerLeft.Y), new(lowerRight.X, lowerRight.Y)));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        var uniqueSquares = squares.DistinctBy(square => square.Sorted().ToString());

        // foreach (var square in uniqueSquares)
        // {
        //     Console.WriteLine($"Found unique Square {square.ToString()}");
        // }


        return uniqueSquares.Count();
    }


    public void Examples(Challenge challenge)
    {
        List<ExampleData> exampleData = challenge == Challenge.First ? [
                new() {
                    Map = [
                        "#...#",
                        ".....",
                        ".....",
                        ".....",
                        "#...#"
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        ".#..#",
                        ".....",
                        ".....",
                        ".#..#",
                        "....."
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        ".....",
                        ".....",
                        ".##..",
                        ".##..",
                        "....."
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        "#.###",
                        ".##.#",
                        "##.##",
                        ".#.#.",
                        ".##.#"
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        "#..#",
                        ".##.",
                        ".##.",
                        "#..#",
                    ],
                    NumberOfSquares = 2,
                },
                new() {
                    Map = [
                        "#...#",
                        ".....",
                        "..#.#",
                        ".....",
                        "#.#.#",
                    ],
                    NumberOfSquares = 2,
                },
                new() {
                    Map = [
                        "#...#..",
                        ".......",
                        "..#...#",
                        ".......",
                        "#...#..",
                        ".......",
                        "..#...#",
                    ],
                    NumberOfSquares = 2,
                },
                new() {
                    Map = [
                        ".##..",
                        ".##.#",
                        ".....",
                        "#.##.",
                        "..##.",
                    ],
                    NumberOfSquares = 2,
                },
                new() {
                    Map = [
                        "#.#.#",
                        ".....",
                        "#.#.#",
                        ".....",
                        "#.#.#",
                    ],
                    NumberOfSquares = 5,
                },
                new() {
                    Map = [
                        "#####",
                        "#####",
                        "#####",
                        "#####",
                        "#####",
                    ],
                    NumberOfSquares = 30,
                },
            ] : [
                new() {
                    Map = [
                        "#...#",
                        ".....",
                        ".....",
                        ".....",
                        "#...#"
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        ".#...",
                        "....#",
                        ".....",
                        "#....",
                        "...#."
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        "..#..",
                        ".....",
                        "#...#",
                        ".....",
                        "..#.."
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        "....#..",
                        ".......",
                        "#......",
                        ".......",
                        "......#",
                        ".......",
                        "..#...."
                    ],
                    NumberOfSquares = 1,
                },
                new() {
                    Map = [
                        "#..#..#",
                        ".......",
                        ".......",
                        "#..#..#",
                        ".......",
                        ".......",
                        "#..#..#"
                    ],
                    NumberOfSquares = 6,
                },
                new() {
                    Map = [
                        "..#....",
                        "....#..",
                        ".#....#",
                        "...#...",
                        "#....#.",
                        "..#....",
                        "....#.."
                    ],
                    NumberOfSquares = 6,
                },
                new() {
                    Map = [
                        "#.###",
                        ".##.#",
                        "##.##",
                        ".#.#.",
                        ".##.#",
                    ],
                    NumberOfSquares = 5,
                },
                new() {
                    Map = [
                        "#######",
                        "#######",
                        "#######",
                        "#######",
                        "#######",
                        "#######",
                        "#######",
                    ],
                    NumberOfSquares = 196,
                },
            ];

        for (int i = 0; i < exampleData.Count; i++)
        {
            var example = exampleData[i];

            var countedSquares = CountSquares(example.Map, challenge == Challenge.Second);

            if (countedSquares == example.NumberOfSquares)
            {
                Console.WriteLine($"Example {i} was counted correctly");
            }
            else
            {
                Console.WriteLine($"Example {i} counted {countedSquares}, but wanted {example.NumberOfSquares}");
            }
        }
    }

    public string First(string[] input)
    {
        return $"Number of squeares found: {CountSquares(input, false)}";
    }

    public string Second(string[] input)
    {
        return $"Number of squeares found: {CountSquares(input, true)}";
    }
}
