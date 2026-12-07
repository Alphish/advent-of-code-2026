using AdventOfCode.Common;

namespace AdventOfCode.Day7;

internal class Program
{
    static void Main()
    {
        FindShovelCoords("example.txt");
        FindShovelCoords("input.txt");
    }

    private static void FindShovelCoords(string inputFilename)
    {
        var input = InputReader.ReadLines(inputFilename);
        var locationsMap = new LocationsMap();
        foreach (var entry in input)
        {
            locationsMap.ProcessInput(entry);
        }
        locationsMap.ResolveDependencies();

        var (shovelX, shovelY) = locationsMap.Locations["SHOVEL"];
        Console.WriteLine($"The shovel from {inputFilename} is at {shovelX},{shovelY}");
        if (locationsMap.Locations.TryGetValue("X", out var xCoords))
            Console.WriteLine($"The quantum uncertainty from {inputFilename} is at {xCoords.X},{xCoords.Y}");
    }
}
