using AdventOfCode.Common;

namespace AdventOfCode.Day10;

public class CrystalMaze
{
    public Grid<bool> FreeCells { get; }

    public List<CellPosition> RobotPositions { get; }
    public HashSet<CellPosition> ShelterPositions { get; }

    public CrystalMaze(char[][] inputs)
    {
        FreeCells = new Grid<bool>(inputs[0].Length, inputs.Length, defaultValue: true);
        RobotPositions = new List<CellPosition>();
        ShelterPositions = new HashSet<CellPosition>();

        var inputGrid = new Grid<char>(inputs);
        inputGrid.ForEach((ch, pos) =>
        {
            if (ch == '#')
                FreeCells[pos] = false;
            else if (ch == '@')
                RobotPositions.Add(pos);
            else if (ch == 'S')
                ShelterPositions.Add(pos);
        });
    }

    public int CalculateTotalDistance()
    {
        return RobotPositions.Sum(robotCell => CalculateRobotDistance(robotCell));
    }

    private int CalculateRobotDistance(CellPosition startPosition)
    {
        var cellDistances = new Dictionary<CellPosition, int>();
        cellDistances.Add(startPosition, 0);

        var cellQueue = new Queue<CellPosition>();
        cellQueue.Enqueue(startPosition);
        while (cellQueue.TryDequeue(out var cell))
        {
            var ownDistance = cellDistances[cell];
            if (ShelterPositions.Contains(cell))
            {
                Console.WriteLine($"  Shelter distance from {startPosition}: {ownDistance}");
                return ownDistance;
            }

            var targetDistance = ownDistance + 1;
            CheckCell(cell.Left, targetDistance);
            CheckCell(cell.Right, targetDistance);
            CheckCell(cell.Up, targetDistance);
            CheckCell(cell.Down, targetDistance);
        }
        return -1;

        void CheckCell(CellPosition targetCell, int distance)
        {
            if (!FreeCells[targetCell] || cellDistances.ContainsKey(targetCell))
                return;

            cellDistances[targetCell] = distance;
            cellQueue.Enqueue(targetCell);
        }
    }
}
