using AdventOfCode.Common;

namespace AdventOfCode.Day10;

internal class Program
{
    static void Main()
    {
        FindLakeProduct("example.txt");
        FindLakeProduct("input.txt");
    }

    private static void FindLakeProduct(string inputFilename)
    {
        var input = InputReader.ReadCharTable(inputFilename);
        var lake = new CrystalLake(input);
        var distanceProduct = lake.CalculateDistanceProduct();
        Console.WriteLine($"The known distance product for {inputFilename} is: {distanceProduct}");
        Console.WriteLine();
    }
}
