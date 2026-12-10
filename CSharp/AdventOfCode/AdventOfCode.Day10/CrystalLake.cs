namespace AdventOfCode.Day10;

public class CrystalLake
{
    public List<CrystalMaze> Mazes { get; }

    public CrystalLake(char[][] inputs)
    {
        Mazes = new List<CrystalMaze>();

        var mazeFrom = 0;
        for (var i = 0; i < inputs.Length; i++)
        {
            if (inputs[i].Length > 0)
                continue;

            var mazeCells = inputs.Skip(mazeFrom).Take(i - mazeFrom).ToArray();
            Mazes.Add(new CrystalMaze(mazeCells));
            mazeFrom = i + 1;
        }

        if (mazeFrom < inputs.Length)
        {
            var mazeCells = inputs.Skip(mazeFrom).Take(inputs.Length - mazeFrom).ToArray();
            Mazes.Add(new CrystalMaze(mazeCells));
        }
    }

    public long CalculateIndividualDistanceProduct()
    {
        var result = 1L;
        foreach (var maze in Mazes)
        {
            var totalDistance = maze.CalculateIndividualDistanceSum();
            result *= totalDistance;
            Console.WriteLine($"Individual maze distance: {totalDistance}");
        }
        return result;
    }

    public long CalculateBroadcastDistanceProduct()
    {
        var result = 1L;
        foreach (var maze in Mazes)
        {
            var totalDistance = maze.CalculateBroadcastDistance();
            result *= totalDistance;
            Console.WriteLine($"Broadcast maze distance: {totalDistance}");
        }
        return result;
    }
}
