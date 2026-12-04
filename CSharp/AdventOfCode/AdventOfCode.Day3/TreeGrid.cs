namespace AdventOfCode.Day3;

public class TreeGrid
{
    // -----
    // Setup
    // -----

    public bool[][] Rows { get; }
    public int[][] RowTreeColumns { get; }

    public int ColumnCount { get; }
    public int RowCount { get; }

    public TreeGrid(string[] lines)
    {
        Rows = lines
            .Select(line => line.Select(c => c == '#').ToArray())
            .ToArray();

        RowTreeColumns = Rows.Select(GetTreeColumnsForRow).ToArray();

        ColumnCount = Rows.First().Length;
        RowCount = Rows.Length;
    }

    private static int[] GetTreeColumnsForRow(bool[] row)
    {
        return row
            .Select((hasTree, i) => hasTree ? i : -1)
            .Where(column => column >= 0)
            .ToArray();
    }

    // --------
    // Counting
    // --------

    // regular squares have top-left, top-right, buttom-left and bottom-right points
    // so they can be found by:
    // - checking the top-left point as a reference
    // - picking the hypothetical top-right point later on the same row
    // - checking the bottom row, as found by moving down by the square side

    public int CountRegularSquares()
    {
        int result = 0;
        for (var rowFrom = 0; rowFrom < Rows.Length - 1; rowFrom++)
        {
            var treeColumns = RowTreeColumns[rowFrom];
            for (var treeIndexFrom = 0; treeIndexFrom < treeColumns.Length - 1; treeIndexFrom++)
            {
                var columnFrom = treeColumns[treeIndexFrom];
                for (var treeIndexTo = treeIndexFrom + 1; treeIndexTo < treeColumns.Length; treeIndexTo++)
                {
                    var columnTo = treeColumns[treeIndexTo];
                    var sideLength = columnTo - columnFrom;
                    var rowTo = rowFrom + sideLength;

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

    // irregular squares have top, left, bottom and right points
    // so they can be found by:
    // - checking the top point as a reference
    // - picking the hypothetical left point in later rows and earlier columns
    // - calculating the remaining points based on these assignments
    //
    // While it's possible for the bottom point to be to the left of the top point
    // and thus appear multiple times in separate calculations,
    // it shouldn't produce mistaken duplicates when designated as the left point.

    public int CountIrregularSquares()
    {
        int result = 0;
        for (var topRow = 0; topRow < Rows.Length - 2; topRow++)
        {
            var topTreeColumns = RowTreeColumns[topRow];
            for (var topTreeIndex = 0; topTreeIndex < topTreeColumns.Length; topTreeIndex++)
            {
                var topColumn = topTreeColumns[topTreeIndex];
                for (var leftRow = topRow + 1; leftRow < Rows.Length - 1; leftRow++)
                {
                    var leftTreeColumns = RowTreeColumns[leftRow];
                    for (var leftTreeIndex = 0; leftTreeIndex < leftTreeColumns.Length; leftTreeIndex++)
                    {
                        var leftColumn = leftTreeColumns[leftTreeIndex];
                        if (leftColumn >= topColumn)
                            break; // any subsequent "left" columns will be to the right of the top tree

                        var castX = leftRow - topRow; // the X of the vector spanning from left to bottom and from top to right
                        var castY = topColumn - leftColumn; // the Y of the vector spanning from left to bottom and from top to right

                        var rightColumn = topColumn + castX;
                        var rightRow = topRow + castY;
                        var bottomColumn = leftColumn + castX;
                        var bottomRow = leftRow + castY;

                        if (HasTreeAt(rightColumn, rightRow) && HasTreeAt(bottomColumn, bottomRow))
                            result += 1;
                    }
                }
            }
        }
        return result;
    }

    private bool HasTreeAt(int column, int row)
    {
        if (column >= ColumnCount)
            return false;

        if (row >= RowCount)
            return false;

        return Rows[row][column];
    }
}
