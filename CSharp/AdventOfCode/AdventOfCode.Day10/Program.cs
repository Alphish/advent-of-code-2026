using AdventOfCode.Common;

namespace AdventOfCode.Day10;

internal class Program
{
    static void Main()
    {
        FindLakeProduct("example.txt", false);
        FindLakeProduct("input.txt", false);
        FindLakeProduct("example.txt", true);
        FindLakeProduct("input.txt", true);
    }

    private static void FindLakeProduct(string inputFilename, bool broadcast)
    {
        var input = InputReader.ReadCharTable(inputFilename);
        var lake = new CrystalLake(input);
        var distanceProduct = broadcast ? lake.CalculateBroadcastDistanceProduct() : lake.CalculateIndividualDistanceProduct();
        Console.WriteLine($"The known distance product for {inputFilename} is: {distanceProduct}");
        Console.WriteLine();
    }
}
