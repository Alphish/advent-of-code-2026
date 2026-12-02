using AdventOfCode.Common;

namespace AdventOfCode.Day2;

internal class Program
{
    static void Main(string[] args)
    {
        SolvePart1("example1.txt");
        SolvePart1("example2.txt");
        SolvePart1("example3.txt");
        SolvePart1("input.txt");
    }

    private static void SolvePart1(string inputFilename)
    {
        var inputs = InputReader.ReadChars(inputFilename);

        var waypoints = "roygbv";
        var waypointPositions = Enumerable.Repeat(int.MaxValue, 128).ToArray();
        for (var i = 0; i < waypoints.Length; i++)
        {
            char waypointChar = waypoints[i];
            waypointPositions[waypointChar] = i;
        }

        var distance = 0;
        var position = 0;
        foreach (var input in inputs)
        {
            var newPosition = waypointPositions[input];
            var addedDistance = newPosition - position;
            if (addedDistance <= 0)
                addedDistance += waypoints.Length;

            distance += addedDistance;
            position = newPosition;
        }

        Console.WriteLine($"Total distance for {inputFilename}: {distance}");
    }
}
