using AdventOfCode.Common;

namespace AdventOfCode.Day9;

internal class Program
{
    static void Main()
    {
        FindKnownCost("example1.txt");
        FindKnownCost("example2.txt");
        FindKnownCost("example3.txt");
        FindKnownCost("input.txt", print: false);
    }

    private static void FindKnownCost(string inputFilename, bool print = true)
    {
        var input = InputReader.ReadCharTable(inputFilename);

        var board = new Mainboard(input);
        board.SolveSome();
        if (print)
            board.Print();

        Console.WriteLine($"The known cost for {inputFilename} is: {board.CalculateCost()}");
    }
}
