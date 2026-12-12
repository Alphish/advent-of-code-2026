using System.Text.RegularExpressions;

namespace AdventOfCode.Day12;

public class WorkshopBuilder
{
    public WorkshopSchematic Schematic { get; } = new WorkshopSchematic();

    private char RoomSymbol { get; set; } = default!;
    private List<char[]>? RecursiveChars { get; set; } = default!;
    private List<bool[]>? MundanePaths { get; set; } = default!;

    private static Regex RoomLinePattern { get; } = new Regex(@"^Room ""(.)"":$");

    public void ProcessLine(string line)
    {
        if (!string.IsNullOrWhiteSpace(line))
        {
            var roomMatch = RoomLinePattern.Match(line);
            if (roomMatch.Success)
                BeginRoom(roomMatch.Groups[1].Value[0]);
            else
                AddChars(line.ToCharArray());
        }
        else
        {
            SeparateComponent();
        }
    }

    public void BeginRoom(char symbol)
    {
        if (RoomSymbol != default)
            throw new InvalidOperationException();

        RoomSymbol = symbol;
        RecursiveChars = null;
        MundanePaths = null;
    }

    public void AddChars(char[] chars)
    {
        if (MundanePaths != null)
            MundanePaths.Add(chars.Select(c => c == '.').ToArray());
        else if (RecursiveChars != null)
            RecursiveChars.Add(chars);
        else
            throw new InvalidOperationException();
    }

    public void CompleteRoom()
    {
        if (RoomSymbol == default)
            return;

        var room = new WorkshopRoom(Schematic, RoomSymbol, RecursiveChars!.ToArray(), MundanePaths!.ToArray());
        Schematic.AddRoom(room);

        RoomSymbol = default;
        RecursiveChars = null;
        MundanePaths = null;
    }

    public void SeparateComponent()
    {
        if (RecursiveChars == null)
            RecursiveChars = new List<char[]>();
        else if (MundanePaths == null)
            MundanePaths = new List<bool[]>();
        else
            CompleteRoom();
    }
}
