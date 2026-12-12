using AdventOfCode.Common;

namespace AdventOfCode.Day12;

internal class Program
{
    static void Main()
    {
        FindRecursivePath("example.txt");
        FindRecursivePath("input.txt");
    }

    private static void FindRecursivePath(string inputFilename)
    {
        var schematic = BuildFrom(inputFilename);
        Console.WriteLine($"Read schematic for {inputFilename}, {schematic.Rooms.Count} rooms total");

        for (var i = 0; i < 8; i++)
        {
            foreach (var room in schematic.Rooms)
                room.ResolveRecursiveGraph(i);
        }

        var troom = schematic.RoomsBySymbol['T']!;
        var tgraph = troom.ResolveRecursiveGraph(8);
        var bestPathLength = tgraph.FindBestPath();
        Console.WriteLine($"Best path length for {inputFilename}: {bestPathLength}");
    }

    private static WorkshopSchematic BuildFrom(string inputFilename)
    {
        var lines = InputReader.ReadLines(inputFilename);
        var builder = new WorkshopBuilder();
        foreach (var line in lines)
        {
            builder.ProcessLine(line);
        }
        builder.CompleteRoom(); // complete any leftover room, if any
        return builder.Schematic;
    }
}
