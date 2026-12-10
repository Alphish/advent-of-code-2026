namespace AdventOfCode.Common;

public class Grid<TValue>
{
    public int Width { get; }
    public int Height { get; }
    public TValue[][] Cells { get; }

    public Grid(int width, int height, TValue defaultValue)
    {
        Width = width;
        Height = height;
        Cells = Enumerable.Repeat(defaultValue, Height).Select(v => Enumerable.Repeat(v, Width).ToArray()).ToArray();
    }

    public Grid(TValue[][] cells)
    {
        Width = cells[0].Length;
        Height = cells.Length;
        Cells = cells;
    }

    public TValue this[CellPosition pos]
    {
        get => Cells[pos.Row][pos.Column];
        set => Cells[pos.Row][pos.Column] = value;
    }

    public bool Contains(CellPosition pos)
    {
        return pos.Row >= 0 && pos.Row < Height && pos.Column >= 0 && pos.Column < Width;
    }

    public void ForEach(Action<TValue, CellPosition> action)
    {
        for (var row = 0; row < Height; row++)
        {
            for (var column = 0; column < Width; column++)
            {
                action(Cells[row][column], new CellPosition(row, column));
            }
        }
    }
}
