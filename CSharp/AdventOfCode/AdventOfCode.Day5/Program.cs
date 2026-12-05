using AdventOfCode.Common;

namespace AdventOfCode.Day5;

internal class Program
{
    static void Main()
    {
        CalculateTotalNumbersSum("example.txt", maxPresses: 3, maxDisplay: 4);
        CalculateTotalNumbersSum("input.txt", maxPresses: 3, maxDisplay: 4);
        CalculateTotalNumbersSum("example.txt", maxPresses: int.MaxValue, maxDisplay: 4);
        CalculateTotalNumbersSum("input.txt", maxPresses: int.MaxValue, maxDisplay: 4);
    }

    private static void CalculateTotalNumbersSum(string inputFilename, int maxPresses, int maxDisplay)
    {
        var input = InputReader.ReadText(inputFilename);

        var microwave = new FancyMicrowave(input);
        var explorer = new MicrowaveExplorer(microwave);
        explorer.ExploreUpTo(maxPresses, maxDisplay, "0");

        var foundNodes = explorer.FoundNumbers.Values.OrderBy(node => node.ActualNumber).ToList();

        /*
        Console.WriteLine($"Numbers found for {inputFilename}...");
        foreach (var node in foundNodes)
        {
            Console.WriteLine($"  {node.Number}: {node.ButtonSequence}");
        }
        */

        Console.WriteLine($"Numbers total for {inputFilename}: {foundNodes.Sum(node => node.ActualNumber)}");
        Console.WriteLine("");
    }
}
