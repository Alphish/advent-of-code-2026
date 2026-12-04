namespace AdventOfCode.Day3;

public class TreeGrid
{
    // -----
    // Setup
    // -----

    public bool[][] Rows { get; }
    public int[][] RowTreeIndices { get; }

    public TreeGrid(string[] lines)
    {
        Rows = lines
            .Select(line => line.Select(c => c == '#').ToArray())
            .ToArray();

        RowTreeIndices = Rows.Select(GetRowTreeIndices).ToArray();
    }

    private static int[] GetRowTreeIndices(bool[] row)
    {
        return row
            .Select((hasTree, i) => hasTree ? i : -1)
            .Where(column => column >= 0)
            .ToArray();
    }

    // --------
    // Counting
    // --------

    public int CountSquares()
    {
        int result = 0;
        for (var i = 0; i < Rows.Length; i++)
        {
            var treeIndices = RowTreeIndices[i];
            for (var j = 0; j < treeIndices.Length - 1; j++)
            {
                var columnFrom = treeIndices[j];
                for (var k = j + 1; k < treeIndices.Length; k++)
                {
                    var columnTo = treeIndices[k];
                    var sideLength = columnTo - columnFrom;
                    var rowTo = i + sideLength;

                    if (rowTo >= Rows.Length)
                        break; // this and all subsequent squares for this tree index would go out of bounds

                    // points (columnFrom,i) and (columnTo,i) are already validated by the present in treeIndices
                    // so only (columnFrom,rowTo) and (columnTo,rowTo) need to be checked
                    if (Rows[rowTo][columnFrom] && Rows[rowTo][columnTo])
                        result += 1;
                }
            }
        }
        return result;
    }
}
