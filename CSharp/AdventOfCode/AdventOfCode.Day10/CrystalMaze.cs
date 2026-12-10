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

    // -------------------
    // Individual distance
    // -------------------

    public int CalculateIndividualDistanceSum()
    {
        var finder = new ShelterFinder(this);
        return RobotPositions.Sum(robotCell => finder.ShelterDistances[robotCell]);
    }

    public int CalculateBroadcastDistance()
    {
        var finder = new ShelterFinder(this);
        finder.FindBestBroadcastPath(finder.InitialState);
        return finder.InitialState.MaxDistance;
    }
}
