using AdventOfCode.Common;

namespace AdventOfCode.Day10;

public class CellState
{
    public CellPosition[] Positions { get; }
    public ShelterFinder Finder { get; }

    public CellState(CellPosition[] positions, string key, ShelterFinder finder)
    {
        Positions = positions;
        Key = key;
        Finder = finder;

        MinDistance = positions.Max(cell => finder.ShelterDistances[cell]);
        MaxDistance = int.MaxValue;
        Neighbors = new Lazy<List<CellState>>(() => Finder.GetNeighbors(this));
    }

    public string Key { get; }
    public int MinDistance { get; set; }
    public int MaxDistance { get; set; }
    public bool IsAccurate => MinDistance == MaxDistance;

    public Lazy<List<CellState>> Neighbors { get; }
}
