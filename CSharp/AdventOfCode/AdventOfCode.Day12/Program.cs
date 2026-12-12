using AdventOfCode.Common;

namespace AdventOfCode.Day12;

internal class Program
{
    static void Main()
    {
        FindRecursivePath("example.txt");
        FindRecursivePath("input.txt");

        ReportSuccess();
    }

    private static void FindRecursivePath(string inputFilename)
    {
        var schematic = BuildFrom(inputFilename);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"Read schematic for {inputFilename}, {schematic.Rooms.Count} rooms total");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        for (var i = 0; i < 8; i++)
        {
            foreach (var room in schematic.Rooms)
                room.ResolveRecursiveGraph(i);
        }

        var troom = schematic.RoomsBySymbol['T']!;
        var tgraph = troom.ResolveRecursiveGraph(8);
        var bestPathLength = tgraph.FindBestPath();
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"Best path length for {inputFilename}: {bestPathLength}");
        Console.WriteLine();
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

    private static void ReportSuccess()
    {

        var text = "ALL SUPPLIES DELIVERED!";
        ConsoleColor[] colors = [ConsoleColor.White, ConsoleColor.DarkGreen, ConsoleColor.Red];

        for (var i = 0; i < text.Length; i++)
        {
            Console.ForegroundColor = colors[i % colors.Length];
            Console.Write(text[i]);
        }

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write(" o7");

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Gray;
    }
}
