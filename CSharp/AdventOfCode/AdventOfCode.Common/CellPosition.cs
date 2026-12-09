namespace AdventOfCode.Common;

public record struct CellPosition(int Row, int Column)
{
    public CellPosition Right => new CellPosition(Row, Column + 1);
    public CellPosition Up => new CellPosition(Row - 1, Column);
    public CellPosition Left => new CellPosition(Row, Column - 1);
    public CellPosition Down => new CellPosition(Row + 1, Column);

    public override string ToString()
    {
        return $"r{Row}c{Column}";
    }
}
