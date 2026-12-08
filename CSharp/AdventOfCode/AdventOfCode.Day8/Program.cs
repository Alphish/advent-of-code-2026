using AdventOfCode.Common;

namespace AdventOfCode.Day8;

internal class Program
{
    static void Main()
    {
        FindPassword("example.txt", 0);
        FindPassword("input.txt", 0);
        FindPassword("example.txt", 100000000000000);
        FindPassword("input.txt", 100000000000000);
    }

    private static void FindPassword(string inputFilename, long offset)
    {
        var input = InputReader.ReadLines(inputFilename);
        var seed = input[0].Substring("Seed: ".Length);
        var start = int.Parse(input[1].Substring("Password start: ".Length)) - 1;
        var length = int.Parse(input[2].Substring("Password length: ".Length));

        var password = CalculatePassword(seed, start + offset, length);
        Console.WriteLine($"The password for {inputFilename} is: {password}");
    }

    private static string CalculatePassword(string seed, long start, int length)
    {
        var passwordChars = new char[length];
        for (var i = 0; i < length; i++)
        {
            var index = GetPasswordLetterIndex(start + i, seed.Length);
            passwordChars[i] = seed[(int)index];
        }
        return new string(passwordChars);
    }

    private static long GetPasswordLetterIndex(long index, int seedLength)
    {
        // Note: the password letters after the seed can be arranged in a triangle of sorts
        // Like so:
        // 0
        // 21
        // 432
        // 6543
        // 87654
        // etc.
        // 
        // Each row starts with index equal twice to the row index
        // and then the index decreases by 1 for each additional column
        // so to find index when having row and column, one can use 2*R-C formula

        while (index >= seedLength)
        {
            var triangleIndex = index - seedLength;

            var delta = 1 + 8 * (double)triangleIndex;
            var rowIndexFrac = (-1 + Math.Sqrt(delta)) / 2;
            var rowIndex = (long)Math.Floor(rowIndexFrac);

            var rowStartIndex = rowIndex * (rowIndex + 1) / 2;
            var columnIndex = triangleIndex - rowStartIndex;

            index = 2 * rowIndex - columnIndex;
        }
        return index;
    }
}
