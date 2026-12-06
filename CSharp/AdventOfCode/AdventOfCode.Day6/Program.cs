using AdventOfCode.Common;

namespace AdventOfCode.Day6;

internal class Program
{
    static void Main()
    {
        FindReorientedCell("example.txt", 7, 11, 20, 10, 22, 12, 20);
        FindReorientedCell("input.txt", 2026, 47, 30, 29, 59, 56, 35);
    }

    private static void FindReorientedCell(string inputFilename, int foundCell, int id1c, int id1r, int id2c, int id2r, int id3c, int id3r)
    {
        var input = InputReader.ReadLines(inputFilename);
        var grid = new LightsGrid(input);
        Console.WriteLine($"The middle ID of {inputFilename} is: {grid.CellIds[grid.SideLength / 2][grid.SideLength / 2]}");

        grid.Reorient(id1c, id1r, id2c, id2r, id3c, id3r);
        Console.WriteLine($"The position of 1 is {grid.IdPositions[1].Column},{grid.IdPositions[1].Row}");
        Console.WriteLine($"The position of 2 is {grid.IdPositions[2].Column},{grid.IdPositions[2].Row}");
        Console.WriteLine($"The position of 3 is {grid.IdPositions[3].Column},{grid.IdPositions[3].Row}");
        Console.WriteLine($"The position of ID {foundCell} is {grid.IdPositions[foundCell].Column},{grid.IdPositions[foundCell].Row}");
    }
}
