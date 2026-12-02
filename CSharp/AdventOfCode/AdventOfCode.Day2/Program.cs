using AdventOfCode.Common;

namespace AdventOfCode.Day2;

internal class Program
{
    static string Waypoints { get; }
    static int[] WaypointPositions { get; }
    static char[] OptimalOrder { get; }

    static Program()
    {
        Waypoints = "roygbv";

        WaypointPositions = Enumerable.Repeat(int.MaxValue, 128).ToArray();
        for (var i = 0; i < Waypoints.Length; i++)
        {
            char waypointChar = Waypoints[i];
            WaypointPositions[waypointChar] = i;
        }

        OptimalOrder = new char[Waypoints.Length];

        // start with the first character, which is max distance apart from the starting position
        OptimalOrder[0] = Waypoints[0];

        // follow up with other characters in reverse, which are max distance apart from the previous position
        for (var i = 1; i < OptimalOrder.Length; i++)
        {
            OptimalOrder[i] = Waypoints[^i];
        }
    }

    static void Main()
    {
        CalculateVerbatimTravelDistance("example1.txt");
        CalculateVerbatimTravelDistance("example2.txt");
        CalculateVerbatimTravelDistance("example3.txt");
        CalculateVerbatimTravelDistance("input.txt");

        CalculateOptimalTravelDistance("example4.txt");
        CalculateOptimalTravelDistance("example5.txt");
        CalculateOptimalTravelDistance("example6.txt");
        CalculateOptimalTravelDistance("input.txt");
    }

    private static void CalculateVerbatimTravelDistance(string inputFilename)
    {
        var inputs = InputReader.ReadChars(inputFilename);
        var distance = 0;
        var position = 0;
        foreach (var input in inputs)
        {
            var newPosition = WaypointPositions[input];
            var addedDistance = newPosition - position;
            if (addedDistance <= 0)
                addedDistance += Waypoints.Length;

            distance += addedDistance;
            position = newPosition;
        }

        Console.WriteLine($"Verbatim travel distance for {inputFilename}: {distance}");
    }

    private static void CalculateOptimalTravelDistance(string inputFilename)
    {
        var inputs = InputReader.ReadChars(inputFilename);

        var counts = Enumerable.Repeat(0, 128).ToArray();
        foreach (var input in inputs)
        {
            counts[input] += 1;
        }

        var distance = 0;
        var previousPosition = 0;
        foreach (var nextCharacter in OptimalOrder)
        {
            if (counts[nextCharacter] == 0)
                continue;

            var nextPosition = WaypointPositions[nextCharacter];
            var firstAddedDistance = nextPosition - previousPosition;
            if (firstAddedDistance <= 0)
                firstAddedDistance += Waypoints.Length;

            // going from the previous colour to the new colour
            distance += firstAddedDistance;

            // going from the next instance of the same colour remaining N-1 times
            distance += Waypoints.Length * (counts[nextCharacter] - 1);

            previousPosition = nextPosition;
        }

        Console.WriteLine($"Optimal travel distance for {inputFilename}: {distance}");
    }
}
