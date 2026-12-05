namespace AdventOfCode.Day5;

public class MicrowaveExplorer
{
    public FancyMicrowave Microwave { get; }
    public Dictionary<string, MicrowavePathNode> FoundNumbers { get; }

    public MicrowaveExplorer(FancyMicrowave microwave)
    {
        Microwave = microwave;
        FoundNumbers = new Dictionary<string, MicrowavePathNode>();
    }

    public void ExploreUpTo(int maxDistance, int maxDisplay, string initialNumber)
    {
        var remainingNodes = new Queue<MicrowavePathNode>();
        var initialNode = new MicrowavePathNode(initialNumber);
        FoundNumbers[initialNumber] = initialNode;
        remainingNodes.Enqueue(initialNode);

        while (remainingNodes.TryDequeue(out var currentNode))
        {
            var currentNumber = currentNode.Number;
            var newDistance = currentNode.Distance + 1;
            foreach (var button in Microwave.Buttons)
            {
                var newNumber = button.Apply(currentNumber);
                if (newNumber.Length > maxDisplay)
                    continue;

                if (FoundNumbers.TryGetValue(newNumber, out var existingNode) && existingNode.Distance <= newDistance)
                    continue;

                var newNode = new MicrowavePathNode(newNumber, currentNode, button);
                FoundNumbers[newNumber] = newNode;
                if (newNode.Distance < maxDistance)
                    remainingNodes.Enqueue(newNode);
            }
        }
    }
}
