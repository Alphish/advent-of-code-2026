namespace AdventOfCode.Day5;

public class MicrowavePathNode
{
    public string Number { get; }
    public int ActualNumber { get; }
    public int Distance { get; }
    public string ButtonSequence { get; }
    public MicrowavePathNode? PreviousNode { get; }
    public FancyButton? ReachedWith { get; }

    public MicrowavePathNode(string number)
    {
        Number = number;
        ActualNumber = int.Parse(number);
        Distance = 0;
        ButtonSequence = "";
        PreviousNode = null;
        ReachedWith = null;
    }

    public MicrowavePathNode(string number, MicrowavePathNode previousNode, FancyButton button)
    {
        Number = number;
        ActualNumber = int.Parse(number);
        Distance = previousNode.Distance + 1;
        ButtonSequence = previousNode.ButtonSequence + button.Text;
        PreviousNode = previousNode;
        ReachedWith = button;
    }
}