using AdventOfCode.Common;

namespace AdventOfCode.Day1;

internal class Program
{
    static void Main()
    {
        var inputs = InputReader.ReadIntegers("input.txt");

        var counts = new Dictionary<int, int>();
        foreach (var input in inputs)
        {
            if (counts.TryGetValue(input, out var currentCount))
                counts[input]++;
            else
                counts[input] = 1;
        }

        var orderedCounts = counts.OrderByDescending(kvp => kvp.Value).ToList();
        foreach (var inputCountPair in orderedCounts)
        {
            Console.WriteLine($"{inputCountPair.Key} appears {inputCountPair.Value} times");
        }

        var top3Product = orderedCounts.Take(3).Aggregate(1, (previous, current) => previous * current.Key);
        Console.WriteLine($"The top 3 product is: {top3Product}");

        var bottom3Product = orderedCounts.Skip(orderedCounts.Count - 3).Aggregate(1, (previous, current) => previous * current.Key);
        Console.WriteLine($"The bottom 3 product is: {bottom3Product}");
    }
}
