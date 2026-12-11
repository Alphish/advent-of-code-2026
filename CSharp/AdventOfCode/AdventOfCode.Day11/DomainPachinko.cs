namespace AdventOfCode.Day11;

public class DomainPachinko
{
    public DomainPachinkoExit[] Exits { get; private set; }

    public DomainPachinko()
    {
        Exits = [new DomainPachinkoExit(1, new DomainRange(null, null))];
    }

    public void AppendRow(IReadOnlyList<DomainPachinkoEntry> entries)
    {
        var splitEntries = entries.SelectMany(entry => entry.SplitBy(Exits)).ToList();
        Exits = DomainPachinkoExit.CombineEntries(splitEntries).ToArray();
    }

    public void AppendRow(PiAssemblerInstruction instruction)
    {
        AppendRow(GetInstructionEntries(instruction).ToList());
        Console.WriteLine($"  Processed: {instruction}");
    }

    public IEnumerable<DomainPachinkoEntry> GetInstructionEntries(PiAssemblerInstruction instruction)
    {
        switch (instruction.ConditionSymbol)
        {
            case "*":
                yield return new DomainPachinkoEntry(instruction.Amount, instruction.Order, 1, DomainRange.FullRange);
                break;

            case ">":
                yield return new DomainPachinkoEntry(0, true, 1, new DomainRange(null, instruction.ConditionArg));
                yield return new DomainPachinkoEntry(instruction.Amount, instruction.Order, 1, new DomainRange(instruction.ConditionArg + 1, null));
                break;

            case "<":
                yield return new DomainPachinkoEntry(0, true, 1, new DomainRange(instruction.ConditionArg, null));
                yield return new DomainPachinkoEntry(instruction.Amount, instruction.Order, 1, new DomainRange(null, instruction.ConditionArg - 1));
                break;

            default:
                throw new ArgumentException();
        }
    }
}
