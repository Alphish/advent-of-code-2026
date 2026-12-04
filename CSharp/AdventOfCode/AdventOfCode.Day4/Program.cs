using AdventOfCode.Common;

namespace AdventOfCode.Day4;

internal class Program
{
    static void Main()
    {
        CountAllBarcodeInstructions("example.txt");
        CountAllBarcodeInstructions("input.txt");
    }

    private static void CountAllBarcodeInstructions(string inputFilename)
    {
        var barcodes = InputReader.ReadLines(inputFilename);
        var totalCount = barcodes.Sum(CountBarcodeInstructions);
        Console.WriteLine($"Total instructions count for {inputFilename}: {totalCount}");
    }

    private static int CountBarcodeInstructions(string barcode)
    {
        var letterPositions = barcode
            .Select((letter, i) => KeyValuePair.Create(i, letter))
            .Where(kvp => kvp.Value != '?')
            .ToList();

        if (letterPositions.Count <= 1)
            return 1; // if there is only one or zero letters, just print the single letter

        var distinctCount = letterPositions.Select(kvp => kvp.Value).Distinct().Count();
        if (distinctCount == 1)
            return 1; // if only one significant letter occurs, just use this single letter

        var maxLength = letterPositions.Last().Key + 1; // anything after the last letter can be a repeat of everything before

        for (var testCount = distinctCount; testCount < maxLength; testCount++)
        {
            if (CheckInstructionCount(letterPositions, testCount))
                return testCount;
        }
        return maxLength;
    }

    private static bool CheckInstructionCount(List<KeyValuePair<int, char>> letterPositions, int count)
    {
        var moduloLetters = Enumerable.Repeat('?', count).ToArray();
        foreach (var letterPosition in letterPositions)
        {
            var moduloPosition = letterPosition.Key % count;
            if (moduloLetters[moduloPosition] == '?')
                moduloLetters[moduloPosition] = letterPosition.Value;
            else if (moduloLetters[moduloPosition] != letterPosition.Value)
                return false;
        }
        return true;
    }
}
