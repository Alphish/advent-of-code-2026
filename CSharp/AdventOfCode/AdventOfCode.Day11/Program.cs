using AdventOfCode.Common;

namespace AdventOfCode.Day11;

internal class Program
{
    static void Main()
    {
        FindPiOutput("example.txt", 2026);
        FindPiOutput("input.txt", 2026);
        FindPiInputs("example.txt", 2026);
        FindPiInputs("input.txt", 2026);
    }

    private static void FindPiOutput(string inputFilename, int init)
    {
        var input = InputReader.ReadLines(inputFilename);
        var assembler = new PiAssembler(input);
        Console.WriteLine($"The pi for {inputFilename} is: {assembler.Calculate(init)}");
    }

    private static void FindPiInputs(string inputFilename, int init)
    {
        var input = InputReader.ReadLines(inputFilename);
        var assembler = new PiAssembler(input);
        Console.WriteLine($"The pi inputs count for {inputFilename} is: {assembler.Uncalculate(init)}");
    }
}
