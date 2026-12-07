using AdventOfCode.Common;

namespace AdventOfCode.Day6;

internal class Program
{
    static void Main()
    {
        FindMiddleId("example.txt");
        FindMiddleId("input.txt");
    }

    private static void FindMiddleId(string inputFilename)
    {
        var input = InputReader.ReadLines(inputFilename);
        var grid = new LightsGrid(input);
        Console.WriteLine($"The middle ID of {inputFilename} is: {grid.CellIds[grid.SideLength / 2][grid.SideLength / 2]}");
    }
}
