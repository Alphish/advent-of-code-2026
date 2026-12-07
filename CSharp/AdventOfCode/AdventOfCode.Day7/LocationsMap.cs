using System.Text.RegularExpressions;

namespace AdventOfCode.Day7;

public class LocationsMap
{
    public Dictionary<string, (int X, int Y)> Locations { get; } = new Dictionary<string, (int X, int Y)>();
    private Dictionary<string, List<IDependency>> Dependencies { get; } = new Dictionary<string, List<IDependency>>();
    private Queue<string> ResolvedNames { get; } = new Queue<string>();

    private static Regex AbsoluteCoordsPattern { get; } = new Regex(@"^(\w+) is at ([\-+]?[0-9]+),([\-+]?[0-9]+)$");
    private static Regex RelativeCoordsPattern { get; } = new Regex(@"^(\w+) is ([\-+]?[0-9]+),([\-+]?[0-9]+) from (\w+)$");
    private static Regex BetweenCoordsPattern { get; } = new Regex(@"^(\w+) is between (\w+) and (\w+)$");

    public void ProcessInput(string input)
    {
        var absoluteMatch = AbsoluteCoordsPattern.Match(input);
        if (absoluteMatch.Success)
        {
            var name = absoluteMatch.Groups[1].Value;
            var x = int.Parse(absoluteMatch.Groups[2].Value);
            var y = int.Parse(absoluteMatch.Groups[3].Value);
            AddLocation(name, x, y);
            return;
        }

        var relativeMatch = RelativeCoordsPattern.Match(input);
        if (relativeMatch.Success)
        {
            var name = relativeMatch.Groups[1].Value;
            var x = int.Parse(relativeMatch.Groups[2].Value);
            var y = int.Parse(relativeMatch.Groups[3].Value);
            var source = relativeMatch.Groups[4].Value;
            var dependency = new RelativeCoordsDependency(this, name, x, y, source);
            AddDependency(source, dependency);
            return;
        }

        var betweenMatch = BetweenCoordsPattern.Match(input);
        if (betweenMatch.Success)
        {
            var name = betweenMatch.Groups[1].Value;
            var left = betweenMatch.Groups[2].Value;
            var right = betweenMatch.Groups[3].Value;
            var dependency = new BetweenCoordsDependency(this, name, left, right);

            AddDependency(left, dependency);
            AddDependency(right, dependency);
            return;
        }

        throw new ArgumentException($"Could not process: {input}");
    }

    private void AddLocation(string name, int x, int y)
    {
        Locations[name] = (x, y);
        ResolvedNames.Enqueue(name);
    }

    private void AddDependency(string source, IDependency dependency)
    {
        if (dependency.TryResolve())
            return;

        if (!Dependencies.ContainsKey(source))
            Dependencies.Add(source, new List<IDependency>());

        Dependencies[source].Add(dependency);
    }

    public void ResolveDependencies()
    {
        while (ResolvedNames.TryDequeue(out var source))
        {
            if (!Dependencies.TryGetValue(source, out var deps))
                continue;

            foreach (var dep in deps)
            {
                dep.TryResolve();
            }
            Dependencies.Remove(source);
        }
    }

    private interface IDependency
    {
        bool TryResolve();
    }

    private class RelativeCoordsDependency(LocationsMap map, string name, int x, int y, string source) : IDependency
    {
        public LocationsMap Map { get; } = map;
        public string Name { get; } = name;
        public int X { get; } = x;
        public int Y { get; } = y;
        public string Source { get; } = source;

        public bool TryResolve()
        {
            if (!Map.Locations.TryGetValue(Source, out var baseCoords))
                return false;

            Map.AddLocation(Name, baseCoords.X + X, baseCoords.Y + Y);
            return true;
        }
    }

    private class BetweenCoordsDependency(LocationsMap map, string name, string left, string right) : IDependency
    {
        public LocationsMap Map { get; } = map;
        public string Name { get; } = name;
        public string Left { get; } = left;
        public string Right { get; } = right;

        public bool TryResolve()
        {
            if (!Map.Locations.TryGetValue(Left, out var leftCoords) || !Map.Locations.TryGetValue(Right, out var rightCoords))
                return false;

            var x = (leftCoords.X + rightCoords.X) / 2;
            var y = (leftCoords.Y + rightCoords.Y) / 2;
            Map.AddLocation(Name, x, y);
            return true;
        }
    }
}
