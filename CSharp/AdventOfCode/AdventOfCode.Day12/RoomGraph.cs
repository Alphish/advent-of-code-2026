using AdventOfCode.Common;

namespace AdventOfCode.Day12;

public class RoomGraph
{
    public long Width { get; }
    public long Height { get; }

    public Dictionary<CellLongPosition, RoomGraphNode> NodesByPosition { get; } = new Dictionary<CellLongPosition, RoomGraphNode>();
    public List<RoomGraphNode> ExitNodes { get; } = new List<RoomGraphNode>();

    public RoomGraph(bool[][] freeCells)
    {
        Width = freeCells[0].Length;
        Height = freeCells.Length;
        PopulateMundaneNodes(freeCells);
        PopulateNeighborLinks();
    }

    public RoomGraph(long width, long height, RoomGraph[][] innerGraphs)
    {
        Width = width;
        Height = height;
        InsertInnerGraphGrid(innerGraphs);
        PopulateNeighborLinks();
    }

    private void PopulateMundaneNodes(bool[][] freeCells)
    {
        for (var row = 0; row < freeCells.Length; row++)
        {
            var rowCells = freeCells[row];
            for (var column = 0; column < rowCells.Length; column++)
            {
                if (!rowCells[column])
                    continue;

                var position = new CellLongPosition(row, column);
                AddNodeAt(position);
            }
        }
    }

    private void InsertInnerGraphGrid(RoomGraph[][] innerGraphs)
    {
        for (var row = 0; row < innerGraphs.Length; row++)
        {
            var rowGraphs = innerGraphs[row];
            for (var column = 0; column < rowGraphs.Length; column++)
            {
                var cellGraph = rowGraphs[column];
                var offset = new CellLongPosition(row * cellGraph.Height, column * cellGraph.Width);
                InsertInnerGraph(offset, cellGraph);
            }
        }
    }

    private void InsertInnerGraph(CellLongPosition offset, RoomGraph innerGraph)
    {
        var newNodesByInnerNodes = new Dictionary<RoomGraphNode, RoomGraphNode>();
        foreach (var node in innerGraph.ExitNodes)
        {
            var newPosition = node.Coordinates.OffsetBy(offset);
            newNodesByInnerNodes[node] = AddNodeAt(newPosition);
        }

        foreach (var node in innerGraph.ExitNodes)
        {
            var sourceNode = newNodesByInnerNodes[node];
            foreach (var link in node.Links)
            {
                var targetNode = newNodesByInnerNodes[link.Key];
                sourceNode.Links.Add(targetNode, link.Value);
            }
        }
    }

    private RoomGraphNode AddNodeAt(CellLongPosition position)
    {
        var isExit = position.Column == 0 || position.Row == 0 || position.Column == Width - 1 || position.Row == Height - 1;
        var newNode = new RoomGraphNode(position, isExit);
        NodesByPosition[position] = newNode;
        return newNode;
    }

    private void PopulateNeighborLinks()
    {
        foreach (var entry in NodesByPosition)
        {
            var coords = entry.Key;
            var sourceNode = entry.Value;
            if (NodesByPosition.TryGetValue(coords.Left, out var leftNode))
                sourceNode.Links.Add(leftNode, 1);
            if (NodesByPosition.TryGetValue(coords.Right, out var rightNode))
                sourceNode.Links.Add(rightNode, 1);
            if (NodesByPosition.TryGetValue(coords.Up, out var upNode))
                sourceNode.Links.Add(upNode, 1);
            if (NodesByPosition.TryGetValue(coords.Down, out var downNode))
                sourceNode.Links.Add(downNode, 1);
        }
    }

    public RoomGraph Reduced()
    {
        var exitNodes = NodesByPosition.Values.Where(node => node.IsExit).ToList();
        NodesByPosition.Clear(); // we have all the link information we need, so coordinate-based location is no longer needed

        foreach (var node in exitNodes)
        {
            node.ExpandLinksToExits();

            if (node.Links.Any()) // accept only nodes with exit links; dead ends should be culled
                NodesByPosition[node.Coordinates] = node; // re-add an exit node to the simplified graph
        }

        ExitNodes.AddRange(NodesByPosition.Values);
        return this;
    }

    public long FindBestPath()
    {
        var leftNodes = ExitNodes.Where(node => node.Coordinates.Column == 0).ToList();
        return leftNodes.Min(node =>
        {
            var rightLinks = node.Links.Where(link => link.Key.Coordinates.Column == Width - 1).ToList();
            return rightLinks.Any() ? rightLinks.Min(link => link.Value) : long.MaxValue;
        });
    }
}
