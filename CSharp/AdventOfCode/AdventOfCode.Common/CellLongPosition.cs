namespace AdventOfCode.Common;

public record struct CellLongPosition(long Row, long Column)
{
    public CellLongPosition Right => new CellLongPosition(Row, Column + 1);
    public CellLongPosition Up => new CellLongPosition(Row - 1, Column);
    public CellLongPosition Left => new CellLongPosition(Row, Column - 1);
    public CellLongPosition Down => new CellLongPosition(Row + 1, Column);

    public CellLongPosition OffsetBy(CellLongPosition offset) => new CellLongPosition(Row + offset.Row, Column + offset.Column);

    public override string ToString()
    {
        return $"r{Row}c{Column}";
    }
}
