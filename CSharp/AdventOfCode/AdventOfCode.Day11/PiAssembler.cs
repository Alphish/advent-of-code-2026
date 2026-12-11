namespace AdventOfCode.Day11;

public class PiAssembler
{
    public PiAssemblerInstruction[] Instructions { get; }

    public PiAssembler(string[] lines)
    {
        Instructions = lines.Select(PiAssemblerInstruction.Parse).ToArray();
    }

    public long Calculate(long init)
    {
        var acc = init;
        foreach (var instruction in Instructions)
        {
            acc = instruction.Apply(acc);
        }
        return acc;
    }
}
