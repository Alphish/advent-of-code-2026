using AdventOfCode.Common;

namespace AdventOfCode.Day3;

internal class Program
{
    static void Main()
    {
        string[] regularSquaresInputs = [
            "example1a.txt", "example1b.txt", "example1c.txt", "example1d.txt",
            "example2a.txt", "example2b.txt", "example2c.txt", "example2d.txt",
            "example3a.txt", "example3b.txt",
            "input.txt"
            ];

        foreach (var inputFilename in regularSquaresInputs)
        {
            CountRegularSquares(inputFilename);
        }

        string[] allSquaresInputs = [
            "example4a.txt", "example4b.txt", "example4c.txt", "example4d.txt",
            "example5a.txt", "example5b.txt",
            "example6a.txt", "example6b.txt",
            "input.txt"
            ];

        foreach (var inputFilename in allSquaresInputs)
        {
            CountAllSquares(inputFilename);
        }
    }

    private static void CountRegularSquares(string inputFilename)
    {
        var lines = InputReader.ReadLines(inputFilename);
        var treeGrid = new TreeGrid(lines);
        var squaresCount = treeGrid.CountRegularSquares();
        Console.WriteLine($"Regular squares count for {inputFilename}: {squaresCount}");
    }

    private static void CountAllSquares(string inputFilename)
    {
        var lines = InputReader.ReadLines(inputFilename);
        var treeGrid = new TreeGrid(lines);
        var squaresCount = treeGrid.CountRegularSquares() + treeGrid.CountIrregularSquares();
        Console.WriteLine($"Total squares count for {inputFilename}: {squaresCount}");
    }
}
