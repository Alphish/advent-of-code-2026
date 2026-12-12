namespace AdventOfCode.Day12;

public class WorkshopRoom
{
    public WorkshopSchematic Schematic { get; }
    public char Symbol { get; }
    public char[][] RecursiveSymbols { get; }

    public RoomGraph MundaneGraph { get; }
    public List<RoomGraph> RecursiveGraphs { get; } = new List<RoomGraph>();

    public WorkshopRoom(WorkshopSchematic schematic, char roomSymbol, char[][] recursiveForm, bool[][] mundaneForm)
    {
        Schematic = schematic;
        Symbol = roomSymbol;
        RecursiveSymbols = recursiveForm;
        MundaneGraph = new RoomGraph(mundaneForm).Reduced();
    }

    public RoomGraph ResolveRecursiveGraph(int degree)
    {
        if (RecursiveGraphs.Count != degree)
            throw new InvalidOperationException();

        var innerGraphs = RecursiveSymbols
            .Select(row => row.Select(symbol => Schematic.RoomsBySymbol[symbol]!.GetGraphByDegree(degree - 1)).ToArray())
            .ToArray();

        var innerWidth = innerGraphs[0][0].Width;
        var innerHeight = innerGraphs[0][0].Height;
        var width = RecursiveSymbols[0].Length * innerWidth;
        var height = RecursiveSymbols.Length * innerHeight;

        var graph = new RoomGraph(width, height, innerGraphs).Reduced();
        RecursiveGraphs.Add(graph);
        Console.WriteLine($"  Resolved {degree}th expansion for room {Symbol}");
        return graph;
    }

    public RoomGraph GetGraphByDegree(int degree)
    {
        if (degree < 0)
            return MundaneGraph;
        else
            return RecursiveGraphs[degree];
    }

    public override string ToString()
    {
        return $"Room {Symbol}";
    }
}
