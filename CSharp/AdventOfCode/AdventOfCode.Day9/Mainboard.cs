namespace AdventOfCode.Day9;

public class Mainboard
{
    public char[][] Cells { get; }
    public ConnectionPattern[][] AvailableConnections { get; }
    public ConnectionPattern[][] RequiredConnections { get; }
    public Queue<(int Row, int Column)> CellsToCheck { get; }

    int Columns { get; }
    int Rows { get; }

    private static Dictionary<char, int> BasePrintCosts { get; } = new Dictionary<char, int>
    {
        ['.'] = 0,
        ['#'] = 0,
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13,
    };

    public Mainboard(char[][] cells)
    {
        Cells = cells;
        Columns = Cells[0].Length;
        Rows = Cells.Length;
        AvailableConnections = Cells.Select(row => row.Select(character => ConnectionPattern.FromSides(true, true, true, true)).ToArray()).ToArray();
        RequiredConnections = Cells.Select(row => row.Select(character => ConnectionPattern.FromSides(false, false, false, false)).ToArray()).ToArray();
        CellsToCheck = new Queue<(int Row, int Column)>();
    }

    // -------
    // Solving
    // -------

    public void SolveSome()
    {
        EliminateOutside();
        ApplyKnownCells();
        ResolveUnknownCells();
    }

    private void EliminateOutside()
    {
        for (var i = 0; i < Columns; i++)
        {
            var topConnection = AvailableConnections[0][i];
            AvailableConnections[0][i] = topConnection.WithoutUp;
            CellsToCheck.Enqueue((0, i));

            var bottomConnection = AvailableConnections[Rows - 1][i];
            AvailableConnections[Rows - 1][i] = bottomConnection.WithoutDown;
            CellsToCheck.Enqueue((Rows - 1, i));
        }

        for (var i = 0; i < Rows; i++)
        {
            var leftConnection = AvailableConnections[i][0];
            AvailableConnections[i][0] = leftConnection.WithoutLeft;
            CellsToCheck.Enqueue((i, 0));

            var rightConnection = AvailableConnections[i][Columns - 1];
            AvailableConnections[i][Columns - 1] = rightConnection.WithoutRight;
            CellsToCheck.Enqueue((i, Columns - 1));
        }
    }

    private void ApplyKnownCells()
    {
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                if (Cells[row][column] != '.')
                    ResolveCell(row, column, Cells[row][column]);
            }
        }
    }

    private void ResolveUnknownCells()
    {
        while (CellsToCheck.TryDequeue(out var pos))
        {
            var available = AvailableConnections[pos.Row][pos.Column];
            if (available.IsKnown)
            {
                ResolveCell(pos.Row, pos.Column, available.Character);
                continue;
            }

            var required = RequiredConnections[pos.Row][pos.Column];
            if (required.IsKnown && required.Character != '#')
            {
                ResolveCell(pos.Row, pos.Column, required.Character);
                continue;
            }
        }
    }

    private void ResolveCell(int row, int column, char character)
    {
        Cells[row][column] = character;
        var connections = ConnectionPattern.PatternsByChar[character];
        AvailableConnections[row][column] = connections;
        RequiredConnections[row][column] = connections;

        if (column > 0)
        {
            if (connections.Left)
                ChangeRequired(row, column - 1, RequiredConnections[row][column - 1].WithRight);
            else
                ChangeAvailable(row, column - 1, AvailableConnections[row][column - 1].WithoutRight);
        }

        if (column < Columns - 1)
        {
            if (connections.Right)
                ChangeRequired(row, column + 1, RequiredConnections[row][column + 1].WithLeft);
            else
                ChangeAvailable(row, column + 1, AvailableConnections[row][column + 1].WithoutLeft);
        }

        if (row > 0)
        {
            if (connections.Up)
                ChangeRequired(row - 1, column, RequiredConnections[row - 1][column].WithDown);
            else
                ChangeAvailable(row - 1, column, AvailableConnections[row - 1][column].WithoutDown);
        }

        if (row < Rows - 1)
        {
            if (connections.Down)
                ChangeRequired(row + 1, column, RequiredConnections[row + 1][column].WithUp);
            else
                ChangeAvailable(row + 1, column, AvailableConnections[row + 1][column].WithoutUp);
        }
    }

    private void ChangeRequired(int row, int column, ConnectionPattern connection)
    {
        if (RequiredConnections[row][column] == connection)
            return;

        RequiredConnections[row][column] = connection;
        CellsToCheck.Enqueue((row, column));
    }

    private void ChangeAvailable(int row, int column, ConnectionPattern connection)
    {
        if (AvailableConnections[row][column] == connection)
            return;

        AvailableConnections[row][column] = connection;
        CellsToCheck.Enqueue((row, column));
    }

    // -----------
    // Bookkeeping
    // -----------

    public void Print()
    {
        foreach (var row in Cells)
        {
            Console.WriteLine(string.Join("", row));
        }
        Console.WriteLine();
    }

    public long CalculateCost()
    {
        var result = 0L;
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var cell = Cells[row][column];
                var baseCost = BasePrintCosts[cell];
                var positionMultiplier = 1 + row + 1000 * column;
                result += baseCost * positionMultiplier;
            }
        }
        return result;
    }
}
