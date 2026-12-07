namespace AdventOfCode.Day6;

public class LightsGrid
{
    public int SideLength { get; }
    public int[][] CellIds { get; }
    public Dictionary<int, List<int>> ConnectedIds { get; }

    public LightsGrid(string[] input)
    {
        ConnectedIds = new Dictionary<int, List<int>>();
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
    }
}
