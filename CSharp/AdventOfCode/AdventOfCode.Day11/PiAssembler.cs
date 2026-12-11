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

    public long Uncalculate(long output)
    {
        var domainPachinko = new DomainPachinko();
        foreach (var instruction in Instructions)
        {
            domainPachinko.AppendRow(instruction);
        }
        var outputExit = domainPachinko.Exits.First(exit => exit.Range.Contains(output));
        return outputExit.Worth;
    }
}
