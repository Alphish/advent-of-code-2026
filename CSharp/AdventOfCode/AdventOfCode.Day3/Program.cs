using AdventOfCode.Common;

namespace AdventOfCode.Day3;

internal class Program
{
    static void Main()
    {
        string[] countSquaresInputs = [
            "example1a.txt", "example1b.txt", "example1c.txt", "example1d.txt",
            "example2a.txt", "example2b.txt", "example2c.txt", "example2d.txt",
            "example3a.txt", "example3b.txt",
            "input.txt"
            ];

        foreach (var inputFilename in countSquaresInputs)
        {
            CountSquares(inputFilename);
        }
    }

    private static void CountSquares(string inputFilename)
    {
        var lines = InputReader.ReadLines(inputFilename);
        var treeGrid = new TreeGrid(lines);
        var squaresCount = treeGrid.CountSquares();
        Console.WriteLine($"Squares count for {inputFilename}: {squaresCount}");
    }
}
