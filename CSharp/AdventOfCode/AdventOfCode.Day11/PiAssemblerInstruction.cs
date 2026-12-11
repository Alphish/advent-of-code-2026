using System.Text.RegularExpressions;

namespace AdventOfCode.Day11;

public class PiAssemblerInstruction
{
    public string Line { get; }
    public long Amount { get; }
    public bool Order { get; }
    public string ConditionSymbol { get; }
    public Func<long, long, bool>? Condition { get; }
    public long ConditionArg { get; }

    public PiAssemblerInstruction(string line, long amount, bool order, string conditionSymbol, Func<long, long, bool>? condition, long conditionArg)
    {
        Line = line;
        Amount = amount;
        Order = order;
        ConditionSymbol = conditionSymbol;
        Condition = condition;
        ConditionArg = conditionArg;
    }

    private static Regex InstructionPattern { get; } = new Regex(@"acc = ([ac0-9-]+) ([+-]) ([ac0-9-]+) if acc ([<>*]) ([0-9-]+)");

    private static Dictionary<string, Func<long, long, bool>?> ConditionBySymbol { get; } = new Dictionary<string, Func<long, long, bool>?>
    {
        ["<"] = (acc, arg) => acc < arg,
        [">"] = (acc, arg) => acc > arg,
        ["*"] = null,
    };

    public static PiAssemblerInstruction Parse(string line)
    {
        var fullLine = line;
        if (!fullLine.Contains("if"))
            fullLine += " if acc * 0";

        var match = InstructionPattern.Match(fullLine);
        if (!match.Success)
            throw new ArgumentException($"Unknown instruction: {line}");

        var order = match.Groups[2].Value == "+";
        var amount = long.Parse(match.Groups[order ? 3 : 1].Value);
        var condition = ConditionBySymbol[match.Groups[4].Value];
        var conditionArg = long.Parse(match.Groups[5].Value);

        return new PiAssemblerInstruction(line, amount, order, match.Groups[4].Value, condition, conditionArg);
    }

    public long Apply(long acc)
    {
        if (Condition != null && !Condition(acc, ConditionArg))
            return acc;
        else if (Order)
            return acc + Amount;
        else
            return Amount - acc;
    }

    public override string ToString()
    {
        return Line;
    }
}
