namespace AdventOfCode.Day11;

public class DomainRange(long? minValue, long? maxValue)
{
    public long? MinValue { get; } = minValue;
    public long? MaxValue { get; } = maxValue;

    public bool IsValid => !MinValue.HasValue || !MaxValue.HasValue || MinValue.Value <= MaxValue.Value;

    public static DomainRange FullRange { get; } = new DomainRange(null, null);

    public bool Contains(long value)
    {
        if (MinValue.HasValue && value < MinValue)
            return false;

        if (MaxValue.HasValue && value > MaxValue)
            return false;

        return true;
    }

    public bool ContainedIn(DomainRange outer)
    {
        var leftInside = MinValue == null ? outer.MinValue == null : outer.Contains(MinValue.Value);
        var rightInside = MaxValue == null ? outer.MaxValue == null : outer.Contains(MaxValue.Value);

        if (leftInside != rightInside)
            throw new InvalidOperationException($"Expected the range to be either contained or outside, but it wasn't.");

        return leftInside;
    }

    public DomainRange Intersect(DomainRange other)
    {
        long? minValue = MinValue.HasValue && other.MinValue.HasValue
            ? Math.Max(MinValue.Value, other.MinValue.Value)
            : MinValue ?? other.MinValue;

        long? maxValue = MaxValue.HasValue && other.MaxValue.HasValue
            ? Math.Min(MaxValue.Value, other.MaxValue.Value)
            : MaxValue ?? other.MaxValue;

        return new DomainRange(minValue, maxValue);
    }

    public override string ToString()
    {
        return $"{MinValue?.ToString() ?? "*"}:{MaxValue?.ToString() ?? "*"}";
    }
}
