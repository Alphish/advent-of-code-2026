using AdventOfCode.Common;

namespace AdventOfCode.Day12;

public class RoomGraphNode(CellLongPosition coordinates, bool isExit)
{
    public CellLongPosition Coordinates { get; } = coordinates;
    public bool IsExit { get; } = isExit;
    public Dictionary<RoomGraphNode, long> Links { get; } = new Dictionary<RoomGraphNode, long>();

    public void ExpandLinksToExits()
    {
        var exploredNodes = new HashSet<RoomGraphNode>();
        exploredNodes.Add(this);

        var remainingNodes = new PriorityQueue<RoomGraphNode, long>();

        var initialNodes = Links.ToList();
        Links.Clear();

        foreach (var kvp in initialNodes)
        {
            if (kvp.Key.IsExit)
                Links.Add(kvp.Key, kvp.Value);
            else
                remainingNodes.Enqueue(kvp.Key, kvp.Value);
        }

        while (remainingNodes.TryDequeue(out var exploredNode, out var distance))
        {
            exploredNodes.Add(exploredNode);
            foreach (var link in exploredNode.Links)
            {
                var linkNode = link.Key;
                if (exploredNodes.Contains(linkNode))
                    continue;

                var totalDistance = distance + link.Value;
                if (linkNode.IsExit)
                {
                    Links.Add(linkNode, totalDistance);
                    exploredNodes.Add(linkNode);
                }
                else
                {
                    remainingNodes.Enqueue(linkNode, totalDistance);
                }
            }
        }
    }

    public override string ToString()
    {
        return $"{Coordinates.ToString()} ({(IsExit ? 'E' : 'I')})";
    }
}
