namespace AdventOfCode.Day9;

public class ConnectionPattern
{
    public int Idx { get; }
    public bool Right { get; }
    public bool Up { get; }
    public bool Left { get; }
    public bool Down { get; }

    public char Character { get; }
    public bool IsKnown => Character != '.';
    public int Links { get; }

    public ConnectionPattern WithoutRight { get; private set; } = default!;
    public ConnectionPattern WithRight { get; private set; } = default!;
    public ConnectionPattern WithoutUp { get; private set; } = default!;
    public ConnectionPattern WithUp { get; private set; } = default!;
    public ConnectionPattern WithoutLeft { get; private set; } = default!;
    public ConnectionPattern WithLeft { get; private set; } = default!;
    public ConnectionPattern WithoutDown { get; private set; } = default!;
    public ConnectionPattern WithDown { get; private set; } = default!;

    public ConnectionPattern(int idx)
    {
        Idx = idx;
        Right = Idx % 2 == 1;
        Up = Idx % 4 >= 2;
        Left = Idx % 8 >= 4;
        Down = Idx >= 8;

        Links = (Right ? 1 : 0) + (Up ? 1 : 0) + (Left ? 1 : 0) + (Down ? 1 : 0);

        if (!Right && !Up && !Left && !Down)
            Character = '#';
        else if (Right && Up && !Left && !Down)
            Character = 'L';
        else if (!Right && Up && Left && !Down)
            Character = 'J';
        else if (!Right && !Up && Left && Down)
            Character = '7';
        else if (Right && !Up && !Left && Down)
            Character = 'F';
        else if (!Right && Up && !Left && Down)
            Character = '|';
        else if (Right && !Up && Left && !Down)
            Character = '-';
        else
            Character = '.';
    }

    private void ResolveSides()
    {
        WithoutRight = FromSides(false, Up, Left, Down);
        WithRight = FromSides(true, Up, Left, Down);
        WithoutUp = FromSides(Right, false, Left, Down);
        WithUp = FromSides(Right, true, Left, Down);
        WithoutLeft = FromSides(Right, Up, false, Down);
        WithLeft = FromSides(Right, Up, true, Down);
        WithoutDown = FromSides(Right, Up, Left, false);
        WithDown = FromSides(Right, Up, Left, true);
    }

    public static ConnectionPattern[] AllPatterns { get; }
    public static Dictionary<char, ConnectionPattern> PatternsByChar { get; }

    static ConnectionPattern()
    {
        AllPatterns = Enumerable.Range(0, 16).Select(idx => new ConnectionPattern(idx)).ToArray();
        PatternsByChar = AllPatterns.Where(pattern => pattern.IsKnown).ToDictionary(pattern => pattern.Character);
        foreach (var pattern in AllPatterns)
        {
            pattern.ResolveSides();
        }
    }

    public static ConnectionPattern FromSides(bool right, bool up, bool left, bool down)
    {
        return AllPatterns[(right ? 1 : 0) + (up ? 2 : 0) + (left ? 4 : 0) + (down ? 8 : 0)];
    }

}
