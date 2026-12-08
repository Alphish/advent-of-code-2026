using AdventOfCode.Common;

namespace AdventOfCode.Day8;

internal class Program
{
    static void Main()
    {
        FindPassword("example.txt");
        FindPassword("input.txt");
    }

    private static void FindPassword(string inputFilename)
    {
        var input = InputReader.ReadLines(inputFilename);
        var seed = input[0].Substring("Seed: ".Length);
        var start = int.Parse(input[1].Substring("Password start: ".Length)) - 1;
        var length = int.Parse(input[2].Substring("Password length: ".Length));

        var password = CalculatePassword(seed, start, length);
        Console.WriteLine($"The password for {inputFilename} is: {password}");
    }

    private static string CalculatePassword(string seed, int start, int length)
    {
        var current = seed;
        var end = start + length;
        var n = 1;

        while (current.Length < end)
        {
            var slice = current.Substring(n - 1, n);
            current += new string(slice.Reverse().ToArray());
            n += 1;
        }

        return current.Substring(start, length);
    }
}
