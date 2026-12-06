namespace AdventOfCode.Day6;

public class LightsGrid
{
    public int SideLength { get; }
    public int[][] CellIds { get; }
    public Dictionary<int, (int Column, int Row)> IdPositions { get; set; }
    public Dictionary<int, List<int>> ConnectedIds { get; }

    public LightsGrid(string[] input)
    {
        ConnectedIds = new Dictionary<int, List<int>>();
        IdPositions = new Dictionary<int, (int Column, int Row)>();
        foreach (var entry in input)
        {
            PopulateLinks(entry);
        }

        var idCount = ConnectedIds.Count;
        SideLength = (int)Math.Floor(Math.Sqrt(idCount));
        CellIds = Enumerable.Repeat(SideLength, SideLength).Select(len => new int[len]).ToArray();

        PopulateGrid();
    }

    private void PopulateLinks(string entry)
    {
        var split = entry.Split("-");
        var left = int.Parse(split[0]);
        var rights = split[1].Split(",").Select(int.Parse).ToArray();
        foreach (var right in rights)
        {
            LinkIds(left, right);
        }
    }

    private void LinkIds(int left, int right)
    {
        if (!ConnectedIds.ContainsKey(left))
            ConnectedIds[left] = new List<int>();

        ConnectedIds[left].Add(right);

        if (!ConnectedIds.ContainsKey(right))
            ConnectedIds[right] = new List<int>();

        ConnectedIds[right].Add(left);
    }

    private void PopulateGrid()
    {
        var remainingConnections = ConnectedIds.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToList()); // create a copy for processing

        var startingCorner = remainingConnections.First(kvp => kvp.Value.Count == 2);
        CellIds[0][0] = startingCorner.Key;

        // top side

        var previousCell = startingCorner.Key;
        var sideCell = startingCorner.Value[0];
        remainingConnections[previousCell].Remove(sideCell);
        remainingConnections[sideCell].Remove(previousCell);
        CellIds[0][1] = sideCell;

        for (var i = 2; i < SideLength; i++)
        {
            previousCell = sideCell;
            sideCell = remainingConnections[sideCell].Single(nextCell => ConnectedIds[nextCell].Count < 4);
            remainingConnections[previousCell].Remove(sideCell);
            remainingConnections[sideCell].Remove(previousCell);
            CellIds[0][i] = sideCell;
        }

        // subsequent rows

        for (var i = 1; i < SideLength; i++)
        {
            var upperCell = CellIds[i - 1][0];
            var bottomCell = remainingConnections[upperCell].Single();
            remainingConnections[upperCell].Remove(bottomCell);
            remainingConnections[bottomCell].Remove(upperCell);
            CellIds[i][0] = bottomCell;

            for (var j = 1; j < SideLength; j++)
            {
                var leftCell = CellIds[i][j - 1];
                upperCell = CellIds[i - 1][j];
                bottomCell = remainingConnections[upperCell].Single();
                remainingConnections[upperCell].Remove(bottomCell);
                remainingConnections[bottomCell].Remove(upperCell);
                remainingConnections[leftCell].Remove(bottomCell);
                remainingConnections[bottomCell].Remove(leftCell);
                CellIds[i][j] = bottomCell;
            }
        }

        // positions
        for (var i = 0; i < SideLength; i++)
        {
            for (var j = 0; j < SideLength; j++)
            {
                IdPositions[CellIds[i][j]] = (j, i);
            }
        }
    }

    public void Reorient(int id1c, int id1r, int id2c, int id2r, int id3c, int id3r)
    {
        // rotate
        var id1to2r = id2r - id1r;
        var id1to3r = id3r - id1r;

        while (IdPositions[2].Row - IdPositions[1].Row != id1to2r || IdPositions[3].Row - IdPositions[1].Row != id1to3r)
        {
            IdPositions = IdPositions.ToDictionary(kvp => kvp.Key, kvp => (kvp.Value.Row, -kvp.Value.Column));
        }

        // flip
        var id1to2c = id2c - id1c;
        if (IdPositions[2].Column - IdPositions[1].Column != id1to2c)
        {
            IdPositions = IdPositions.ToDictionary(kvp => kvp.Key, kvp => (-kvp.Value.Column, kvp.Value.Row));
        }

        // shift
        var coldiff = id1c - IdPositions[1].Column;
        var rowdiff = id1r - IdPositions[1].Row;
        IdPositions = IdPositions.ToDictionary(kvp => kvp.Key, kvp => (kvp.Value.Column + coldiff, kvp.Value.Row + rowdiff));
    }
}
