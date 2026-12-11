namespace AdventOfCode.Day11;

public class DomainPachinkoEntry
{
    public long Amount { get; }
    public bool IsShift { get; }
    public long Worth { get; }
    public DomainRange InputRange { get; }
    public DomainRange OutputRange { get; }

    public DomainPachinkoEntry(long amount, bool isShift, long worth, DomainRange inputRange)
    {
        Amount = amount;
        IsShift = isShift;
        Worth = worth;
        InputRange = inputRange;
        OutputRange = Apply(inputRange);
    }

    private long? Apply(long? value)
    {
        if (value == null)
            return null;

        return IsShift ? value + Amount : Amount - value;
    }

    private DomainRange Apply(DomainRange source)
    {
        var minValue = Apply(IsShift ? source.MinValue : source.MaxValue);
        var maxValue = Apply(IsShift ? source.MaxValue : source.MinValue);
        return new DomainRange(minValue, maxValue);
    }

    public IEnumerable<DomainPachinkoEntry> SplitBy(DomainPachinkoExit[] exits)
    {
        foreach (var exit in exits)
        {
            var overlap = exit.Range.Intersect(InputRange);
            if (overlap.IsValid)
                yield return new DomainPachinkoEntry(Amount, IsShift, Worth * exit.Worth, overlap);
        }
    }
}
