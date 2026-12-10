using AdventOfCode.Common;

namespace AdventOfCode.Day10;

public class ShelterFinder
{
    public CrystalMaze Maze { get; }

    public Grid<bool> FreeCells { get; }
    public List<CellPosition> RobotPositions { get; }
    public HashSet<CellPosition> ShelterPositions { get; }

    public Dictionary<CellPosition, int> ShelterDistances { get; } = new Dictionary<CellPosition, int>();
    public Dictionary<string, CellState> KnownStates { get; } = new Dictionary<string, CellState>();
    public CellState InitialState { get; }
    public CellState TargetState { get; }

    public ShelterFinder(CrystalMaze maze)
    {
        Maze = maze;
        FreeCells = maze.FreeCells;
        RobotPositions = maze.RobotPositions;
        ShelterPositions = maze.ShelterPositions;

        ShelterDistances = new Dictionary<CellPosition, int>();
        PopulateShelterDistances();

        KnownStates = new Dictionary<string, CellState>();

        InitialState = GetOrCreateState(RobotPositions.ToArray());

        TargetState = GetOrCreateState(ShelterPositions.ToArray());
        TargetState.MaxDistance = 0;
    }

    // -----------------
    // States management
    // -----------------

    public CellState GetOrCreateState(CellPosition[] cells)
    {
        var key = string.Join(",", cells);
        if (KnownStates.TryGetValue(key, out var existingState))
            return existingState;

        var newState = new CellState(cells, key, this);
        KnownStates[key] = newState;
        return newState;
    }

    public CellState GetMoveState(CellState originalState, Func<CellPosition, CellPosition> move)
    {
        var positions = originalState.Positions;
        var result = positions.Select(move).ToArray();
        for (var i = 0; i < result.Length; i++)
        {
            if (!FreeCells[result[i]])
                result[i] = positions[i];
        }
        return GetOrCreateState(result);
    }

    public List<CellState> GetNeighbors(CellState originalState)
    {
        var result = new List<CellState>()
        {
            GetMoveState(originalState, c => c.Left),
            GetMoveState(originalState, c => c.Right),
            GetMoveState(originalState, c => c.Up),
            GetMoveState(originalState, c => c.Down),
        };
        return result.Where(state => state != originalState).ToList();
    }

    // -----------------
    // Shelter distances
    // -----------------

    public void PopulateShelterDistances()
    {
        foreach (var position in ShelterPositions)
        {
            PopulateShelterDistance(position);
        }
    }

    public void PopulateShelterDistance(CellPosition startPosition)
    {
        ShelterDistances.Add(startPosition, 0);

        var cellQueue = new Queue<CellPosition>();
        cellQueue.Enqueue(startPosition);
        while (cellQueue.TryDequeue(out var cell))
        {
            var targetDistance = ShelterDistances[cell] + 1;
            CheckCell(cell.Left, targetDistance);
            CheckCell(cell.Right, targetDistance);
            CheckCell(cell.Up, targetDistance);
            CheckCell(cell.Down, targetDistance);
        }

        void CheckCell(CellPosition targetCell, int distance)
        {
            if (!FreeCells[targetCell] || ShelterDistances.ContainsKey(targetCell))
                return;

            ShelterDistances[targetCell] = distance;
            cellQueue.Enqueue(targetCell);
        }
    }

    // ---------------
    // State distances
    // ---------------

    public void FindBestBroadcastPath(CellState stateFrom)
    {
        var stateStack = new Stack<CellState>();
        while (!stateFrom.IsAccurate)
        {
            if (!stateStack.TryPeek(out var state))
            {
                stateStack.Push(stateFrom);
                continue;
            }

            var nextState = state.Neighbors.Value.MinBy(neighbor => neighbor.MinDistance);
            if (nextState == null)
            {
                state.MinDistance = int.MaxValue;
                stateStack.Pop();
            }
            else if (nextState.MinDistance >= state.MinDistance)
            {
                state.MinDistance = nextState.MinDistance + 1;
                stateStack.Pop();
            }
            else if (nextState.IsAccurate)
            {
                state.MaxDistance = nextState.MinDistance + 1;
                stateStack.Pop();
            }
            else
            {
                stateStack.Push(nextState);
            }
        }
    }
}
