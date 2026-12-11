namespace AdventOfCode.Day11;

public class DomainPachinkoExit(long worth, DomainRange range)
{
    public long Worth { get; } = worth;
    public DomainRange Range { get; } = range;

    public static IEnumerable<DomainPachinkoExit> CombineEntries(IReadOnlyList<DomainPachinkoEntry> entries)
    {
        if (entries.Count == 1)
        {
            var entry = entries.First();
            yield return new DomainPachinkoExit(entry.Worth, entry.OutputRange);
            yield break;
        }

        var outputRanges = entries.Select(entry => entry.OutputRange).ToList();
        var rangesWithMin = outputRanges.Where(range => range.MinValue.HasValue).ToList();
        var rangesWithMax = outputRanges.Where(range => range.MaxValue.HasValue).ToList();

        var minValues = rangesWithMin.Select(range => range.MinValue)
            .Concat(rangesWithMax.Select(range => range.MaxValue + 1))
            .Distinct()
            .Order()
            .ToList();
        var maxValues = rangesWithMax.Select(range => range.MaxValue)
            .Concat(rangesWithMin.Select(range => range.MinValue - 1))
            .Distinct()
            .Order()
            .ToList();

        var exitRanges = new List<DomainRange>();
        exitRanges.Add(new DomainRange(null, maxValues.First()));
        for (var i = 0; i < minValues.Count - 1; i++)
        {
            exitRanges.Add(new DomainRange(minValues[i], maxValues[i + 1]));
        }
        exitRanges.Add(new DomainRange(minValues.Last(), null));

        foreach (var range in exitRanges)
        {
            var worth = 0L;
            foreach (var entry in entries)
            {
                if (range.ContainedIn(entry.OutputRange))
                    worth += entry.Worth;
            }

            if (worth > 0)
                yield return new DomainPachinkoExit(worth, range);
        }
    }

    public override string ToString()
    {
        return $"{Range}={Worth}";
    }
}
