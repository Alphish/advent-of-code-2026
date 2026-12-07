using AdventOfCode.Common;

namespace AdventOfCode.Day5;

internal class Program
{
    static void Main()
    {
        CalculateTotalNumbersSum("example.txt");
        CalculateTotalNumbersSum("input.txt");
    }

    private static void CalculateTotalNumbersSum(string inputFilename)
    {
        var input = InputReader.ReadText(inputFilename);

        var microwave = new FancyMicrowave(input);
        var explorer = new MicrowaveExplorer(microwave);
        explorer.ExploreUpTo(3, "0");

        Console.WriteLine($"Numbers found for {inputFilename}...");
        var foundNodes = explorer.FoundNumbers.Values.OrderBy(node => node.ActualNumber).ToList();
        foreach (var node in foundNodes)
        {
            Console.WriteLine($"  {node.Number}: {node.ButtonSequence}");
        }

        Console.WriteLine($"Numbers total: {foundNodes.Sum(node => node.ActualNumber)}");
        Console.WriteLine("");
    }
}
