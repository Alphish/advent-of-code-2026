using System.Text.RegularExpressions;

namespace AdventOfCode.Day5;

public class FancyButton
{
    public string Text { get; }

    private Func<string, string> Operation { get; }

    public FancyButton(string text, Func<string, string> op)
    {
        Text = text;
        Operation = op;
    }

    public static FancyButton Parse(string text)
    {
        var operation = ParseOperation(text);
        return new FancyButton(text, operation);
    }

    public string Apply(string current)
    {
        return Operation(current);
    }

    // -------
    // Parsing
    // -------

    private static Func<string, string> ParseOperation(string text)
    {
        text = text.TrimStart('[').TrimEnd(']');
        foreach (var mapping in PatternOperationMapping)
        {
            var pattern = mapping.Key;
            var match = pattern.Match(text);
            if (!match.Success)
                continue;

            var args = match.Groups.OfType<Capture>().Skip(1).Select(capture => capture.Value).ToArray();
            return mapping.Value(args);
        }
        throw new FormatException($"Could not parse button: {text}");
    }

    private static Regex AppendPattern { get; } = new Regex(@"^([0-9]+)$");
    private static Regex MultiplyPattern { get; } = new Regex(@"^\*([0-9]+)$");
    private static Regex DividePattern { get; } = new Regex(@"^\/([0-9]+)$");
    private static Regex ReplacePattern { get; } = new Regex(@"^([0-9]+)->([0-9]+)$");
    private static Regex OctalPattern { get; } = new Regex(@"^oct$");
    private static Regex BackspacePattern { get; } = new Regex(@"^bksp$");

    private static Func<string, string> AppendWith(string[] args)
    {
        var arg = args[0];
        return (text) => text == "0" ? arg : text + arg;
    }

    private static Func<string, string> MultiplyBy(string[] args)
    {
        var multiplier = int.Parse(args[0]);
        return (text) => (int.Parse(text) * multiplier).ToString();
    }

    private static Func<string, string> DivideBy(string[] args)
    {
        var divisor = int.Parse(args[0]);
        return (text) => (int.Parse(text) / divisor).ToString();
    }

    private static Func<string, string> ReplaceWith(string[] args)
    {
        var from = args[0];
        var to = args[1];
        return (text) => text.Replace(from, to);
    }

    private static Func<string, string> ChangeToOctal(string[] args)
    {
        return (text) => Convert.ToString(int.Parse(text), 8);
    }

    private static Func<string, string> RemoveDigit(string[] args)
    {
        return (text) => text.Length > 1 ? text.Remove(text.Length - 1) : "0";
    }

    private static List<KeyValuePair<Regex, Func<string[], Func<string, string>>>> PatternOperationMapping { get; } = [
        KeyValuePair.Create(AppendPattern, AppendWith),
        KeyValuePair.Create(MultiplyPattern, MultiplyBy),
        KeyValuePair.Create(DividePattern, DivideBy),
        KeyValuePair.Create(ReplacePattern, ReplaceWith),
        KeyValuePair.Create(OctalPattern, ChangeToOctal),
        KeyValuePair.Create(BackspacePattern, RemoveDigit),
        ];
}
