using System.Text.RegularExpressions;

namespace AdventOfCode.Day7;

public class LocationsMap
{
    public Dictionary<string, (int X, int Y)> Locations { get; } = new Dictionary<string, (int X, int Y)>();
    private Dictionary<string, List<IDependency>> Dependencies { get; } = new Dictionary<string, List<IDependency>>();
    private Queue<string> ResolvedNames { get; } = new Queue<string>();
    private List<IDependency> AllDependencies { get; } = new List<IDependency>();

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
            AddDependency(dependency, source, name);
            return;
        }

        var betweenMatch = BetweenCoordsPattern.Match(input);
        if (betweenMatch.Success)
        {
            var name = betweenMatch.Groups[1].Value;
            var left = betweenMatch.Groups[2].Value;
            var right = betweenMatch.Groups[3].Value;
            var dependency = new BetweenCoordsDependency(this, name, left, right);

            AddDependency(dependency, left, right, name);
            return;
        }

        throw new ArgumentException($"Could not process: {input}");
    }

    private void AddLocation(string name, int x, int y)
    {
        if (Locations.TryGetValue(name, out var coords))
        {
            if (coords.X != x || coords.Y != y)
                throw new InvalidOperationException($"Inconsistent locations for {name}.");
        }
        else
        {
            Locations[name] = (x, y);
            ResolvedNames.Enqueue(name);
        }
    }

    private void AddDependency(IDependency dependency, params string[] sources)
    {
        AllDependencies.Add(dependency);
        if (dependency.TryResolve())
        {
            dependency.IsResolved = true;
            return;
        }


        foreach (var source in sources)
        {
            if (!Dependencies.ContainsKey(source))
                Dependencies.Add(source, new List<IDependency>());

            Dependencies[source].Add(dependency);
        }
    }

    public void ResolveDependencies()
    {
        while (ResolvedNames.TryDequeue(out var source))
        {
            if (!Dependencies.TryGetValue(source, out var deps))
                continue;

            foreach (var dep in deps)
            {
                dep.IsResolved = dep.TryResolve();
            }
            Dependencies.Remove(source);
        }

        // any dependencies that weren't trivially resolved before
        // will be put into an equation system until morale improves

        var unresolvedDependencies = AllDependencies.Where(dep => !dep.IsResolved).ToList();
        var equationSystem = new EquationSystem();
        foreach (var dependency in unresolvedDependencies)
        {
            dependency.RegisterVariables(equationSystem);
        }
        foreach (var dependency in unresolvedDependencies)
        {
            dependency.AddEquation(equationSystem);
        }

        equationSystem.Solve();

        foreach (var kvp in equationSystem.ResolvedValues)
        {
            var name = kvp.Key;
            var (x, y) = kvp.Value;
            AddLocation(name, x, y);
        }
    }

    public interface IDependency
    {
        bool IsResolved { get; set; }
        bool TryResolve();
        void RegisterVariables(EquationSystem system);
        void AddEquation(EquationSystem system);
    }

    public class RelativeCoordsDependency(LocationsMap map, string name, int x, int y, string source) : IDependency
    {
        public LocationsMap Map { get; } = map;
        public string Name { get; } = name;
        public int X { get; } = x;
        public int Y { get; } = y;
        public string Source { get; } = source;
        public bool IsResolved { get; set; }

        public bool TryResolve()
        {
            if (Map.Locations.TryGetValue(Source, out var baseCoords))
            {
                Map.AddLocation(Name, baseCoords.X + X, baseCoords.Y + Y);
                return true;
            }
            else if (Map.Locations.TryGetValue(Name, out var destCoords))
            {
                Map.AddLocation(Source, destCoords.X - X, destCoords.Y - Y);
                return true;
            }
            else
            {
                return false;
            }
        }

        public void RegisterVariables(EquationSystem system)
        {
            system.RegisterVariable(Name);
            system.RegisterVariable(Source);
        }

        public void AddEquation(EquationSystem system)
        {
            system.AddEquation([
                KeyValuePair.Create(Name, 1),
                KeyValuePair.Create(Source, -1),
                ], X, Y);
        }

        public override string ToString()
        {
            return $"{Name} is {X},{Y} from {Source}";
        }
    }

    public class BetweenCoordsDependency(LocationsMap map, string name, string left, string right) : IDependency
    {
        public LocationsMap Map { get; } = map;
        public string Name { get; } = name;
        public string Left { get; } = left;
        public string Right { get; } = right;
        public bool IsResolved { get; set; }

        public bool TryResolve()
        {
            var hasLeft = Map.Locations.TryGetValue(Left, out var leftCoords);
            var hasRight = Map.Locations.TryGetValue(Right, out var rightCoords);
            var hasDest = Map.Locations.TryGetValue(Name, out var destCoords);

            if (hasLeft && hasRight)
            {
                var x = (leftCoords.X + rightCoords.X) / 2;
                var y = (leftCoords.Y + rightCoords.Y) / 2;
                Map.AddLocation(Name, x, y);
                return true;
            }
            else if (hasLeft && hasDest)
            {
                var x = leftCoords.X + 2 * (destCoords.X - leftCoords.X);
                var y = leftCoords.Y + 2 * (destCoords.Y - leftCoords.Y);
                Map.AddLocation(Right, x, y);
                return true;
            }
            else if (hasRight && hasDest)
            {
                var x = rightCoords.X + 2 * (destCoords.X - rightCoords.X);
                var y = rightCoords.Y + 2 * (destCoords.Y - rightCoords.Y);
                Map.AddLocation(Left, x, y);
                return true;
            }
            else
            {
                return false;
            }
        }

        public void RegisterVariables(EquationSystem system)
        {
            var hasLeft = Map.Locations.ContainsKey(Left);
            var hasRight = Map.Locations.ContainsKey(Right);
            var hasDest = Map.Locations.ContainsKey(Name);

            if (!hasDest)
                system.RegisterVariable(Name);

            if (!hasLeft)
                system.RegisterVariable(Left);

            if (!hasRight)
                system.RegisterVariable(Right);
        }

        public void AddEquation(EquationSystem system)
        {
            var hasLeft = Map.Locations.TryGetValue(Left, out var leftCoords);
            var hasRight = Map.Locations.TryGetValue(Right, out var rightCoords);
            var hasDest = Map.Locations.TryGetValue(Name, out var destCoords);

            if (hasDest)
            {
                system.AddEquation([
                    KeyValuePair.Create(Left, 1),
                    KeyValuePair.Create(Right, 1),
                ], 2 * destCoords.X, 2 * destCoords.Y);
            }
            else if (hasLeft)
            {
                system.AddEquation([
                    KeyValuePair.Create(Name, 2),
                    KeyValuePair.Create(Right, -1),
                ], leftCoords.X, leftCoords.Y);
            }
            else if (hasRight)
            {
                system.AddEquation([
                    KeyValuePair.Create(Name, 2),
                    KeyValuePair.Create(Left, -1),
                ], rightCoords.X, rightCoords.Y);
            }
            else
            {
                system.AddEquation([
                    KeyValuePair.Create(Name, 2),
                    KeyValuePair.Create(Left, -1),
                    KeyValuePair.Create(Right, -1),
                ], 0, 0);
            }
        }

        public override string ToString()
        {
            return $"{Name} is between {Left} and {Right}";
        }
    }
}
