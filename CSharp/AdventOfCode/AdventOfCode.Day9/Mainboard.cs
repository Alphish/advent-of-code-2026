using AdventOfCode.Common;

namespace AdventOfCode.Day9;

public class Mainboard
{
    public char[][] Cells { get; }
    int Rows { get; }
    int Columns { get; }

    public ConnectionPattern[][] AvailableConnections { get; }
    public ConnectionPattern[][] RequiredConnections { get; }
    public Queue<CellPosition> CellsToCheck { get; }
    public HashSet<CellPosition> LooseEnds { get; }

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

        Rows = Cells.Length;
        Columns = Cells[0].Length;

        AvailableConnections = Cells.Select(row => row.Select(character => ConnectionPattern.FromSides(true, true, true, true)).ToArray()).ToArray();
        RequiredConnections = Cells.Select(row => row.Select(character => ConnectionPattern.FromSides(false, false, false, false)).ToArray()).ToArray();
        CellsToCheck = new Queue<CellPosition>();
        LooseEnds = new HashSet<CellPosition>();
    }

    // -------
    // Solving
    // -------

    public void SolveSome()
    {
        EliminateOutside();
        ApplyKnownCells();

        while (CellsToCheck.Count > 0)
        {
            ResolveUnknownCells();
            ResolveLoops();
        }
    }

    private void EliminateOutside()
    {
        for (var i = 0; i < Columns; i++)
        {
            var topConnection = AvailableConnections[0][i];
            AvailableConnections[0][i] = topConnection.WithoutUp;
            CellsToCheck.Enqueue(new CellPosition(0, i));

            var bottomConnection = AvailableConnections[Rows - 1][i];
            AvailableConnections[Rows - 1][i] = bottomConnection.WithoutDown;
            CellsToCheck.Enqueue(new CellPosition(Rows - 1, i));
        }

        for (var i = 0; i < Rows; i++)
        {
            var leftConnection = AvailableConnections[i][0];
            AvailableConnections[i][0] = leftConnection.WithoutLeft;
            CellsToCheck.Enqueue(new CellPosition(i, 0));

            var rightConnection = AvailableConnections[i][Columns - 1];
            AvailableConnections[i][Columns - 1] = rightConnection.WithoutRight;
            CellsToCheck.Enqueue(new CellPosition(i, Columns - 1));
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

        var position = new CellPosition(row, column);
        LooseEnds.Remove(new CellPosition(row, column));

        if (column > 0)
        {
            var counter = position.Left;
            if (connections.Left)
                ChangeRequired(counter, connection => connection.WithRight);
            else
                ChangeAvailable(counter, connection => connection.WithoutRight);
        }

        if (column < Columns - 1)
        {
            var counter = position.Right;
            if (connections.Right)
                ChangeRequired(counter, connection => connection.WithLeft);
            else
                ChangeAvailable(counter, connection => connection.WithoutLeft);
        }

        if (row > 0)
        {
            var counter = position.Up;
            if (connections.Up)
                ChangeRequired(counter, connection => connection.WithDown);
            else
                ChangeAvailable(counter, connection => connection.WithoutDown);
        }

        if (row < Rows - 1)
        {
            var counter = position.Down;
            if (connections.Down)
                ChangeRequired(counter, connection => connection.WithUp);
            else
                ChangeAvailable(counter, connection => connection.WithoutUp);
        }
    }

    private void ResolveLoops()
    {
        if (LooseEnds.Count % 2 != 0)
            throw new InvalidOperationException("There is an odd number of loose ends for some reason.");

        // finding counter ends every time may not be the most efficient
        // but it's fast enough for this task

        if (LooseEnds.Count > 2)
        {
            // multiple loose ends indicate multiple potential loops, always
            // so any potential connection between known loose ends must be broken apart

            foreach (var cell in LooseEnds.ToList())
            {
                var counterCell = FindCounterEnd(cell);
                if (counterCell == cell.Left)
                {
                    ChangeAvailable(cell, connection => connection.WithoutLeft);
                    ChangeAvailable(counterCell, connection => connection.WithoutRight);
                }
                if (counterCell == cell.Right)
                {
                    ChangeAvailable(cell, connection => connection.WithoutRight);
                    ChangeAvailable(counterCell, connection => connection.WithoutLeft);
                }
                if (counterCell == cell.Up)
                {
                    ChangeAvailable(cell, connection => connection.WithoutUp);
                    ChangeAvailable(counterCell, connection => connection.WithoutDown);
                }
                if (counterCell == cell.Down)
                {
                    ChangeAvailable(cell, connection => connection.WithoutDown);
                    ChangeAvailable(counterCell, connection => connection.WithoutUp);
                }
            }
        }
        else if (LooseEnds.Count == 2)
        {
            // two loose ends indicate a single potential loop, probably
            // so if a connection can be found between these, it should mean the loop gets closed
            // technically, one could imagine a scenario where there's a whole region outside of the found loop
            // but if I'm not mistaken, any such hypothetical region outside the loop would have some corners, which would produce more loose ends
            // in other words, the prior trivial connection recovery step should produce additional loose ends whenever there's a region outside of the known loop

            var cell = LooseEnds.First();
            var counterCell = FindCounterEnd(cell);
            if (counterCell == cell.Left)
            {
                ChangeRequired(cell, connection => connection.WithLeft);
                ChangeRequired(cell.Left, connection => connection.WithRight);
            }
            if (counterCell == cell.Right)
            {
                ChangeRequired(cell, connection => connection.WithRight);
                ChangeRequired(cell.Right, connection => connection.WithLeft);
            }
            if (counterCell == cell.Up)
            {
                ChangeRequired(cell, connection => connection.WithUp);
                ChangeRequired(cell.Up, connection => connection.WithDown);
            }
            if (counterCell == cell.Down)
            {
                ChangeRequired(cell, connection => connection.WithDown);
                ChangeRequired(cell.Down, connection => connection.WithUp);
            }
        }
    }

    private CellPosition FindCounterEnd(CellPosition initial)
    {
        var initialConnection = RequiredConnections[initial.Row][initial.Column];
        if (initialConnection.Links != 1)
            throw new InvalidOperationException("Expected a valid loose end.");

        var currentConnection = initialConnection;
        var currentPosition = initial;

        var previousPosition = currentPosition;
        if (currentConnection.Right)
            currentPosition = currentPosition.Right;
        else if (currentConnection.Up)
            currentPosition = currentPosition.Up;
        else if (currentConnection.Left)
            currentPosition = currentPosition.Left;
        else if (currentConnection.Down)
            currentPosition = currentPosition.Down;

        currentConnection = RequiredConnections[currentPosition.Row][currentPosition.Column];

        while (currentConnection.Links == 2)
        {
            var referencePosition = currentPosition;
            if (currentConnection.Right && previousPosition != currentPosition.Right)
                currentPosition = currentPosition.Right;
            else if (currentConnection.Up && previousPosition != currentPosition.Up)
                currentPosition = currentPosition.Up;
            else if (currentConnection.Left && previousPosition != currentPosition.Left)
                currentPosition = currentPosition.Left;
            else if (currentConnection.Down && previousPosition != currentPosition.Down)
                currentPosition = currentPosition.Down;

            previousPosition = referencePosition;
            currentConnection = RequiredConnections[currentPosition.Row][currentPosition.Column];
        }

        return currentPosition;
    }

    private void ChangeRequired(CellPosition pos, Func<ConnectionPattern, ConnectionPattern> selector)
    {
        var currentConnection = RequiredConnections[pos.Row][pos.Column];
        var newConnection = selector(currentConnection);
        if (currentConnection == newConnection)
            return;

        RequiredConnections[pos.Row][pos.Column] = newConnection;
        CellsToCheck.Enqueue(pos);

        if (newConnection.Links == 1)
            LooseEnds.Add(pos);
        else
            LooseEnds.Remove(pos);
    }

    private void ChangeAvailable(CellPosition pos, Func<ConnectionPattern, ConnectionPattern> selector)
    {
        var currentConnection = AvailableConnections[pos.Row][pos.Column];
        var newConnection = selector(currentConnection);
        if (currentConnection == newConnection)
            return;

        AvailableConnections[pos.Row][pos.Column] = newConnection;
        CellsToCheck.Enqueue(pos);
    }

    // -----------
    // Bookkeeping
    // -----------

    public void Print()
    {
        foreach (var row in Cells)
        {
            Console.WriteLine(string.Join("", row).Replace('F', '┌').Replace('7', '┐').Replace('L', '└').Replace('J', '┘').Replace('-', '─').Replace('|', '│'));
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
