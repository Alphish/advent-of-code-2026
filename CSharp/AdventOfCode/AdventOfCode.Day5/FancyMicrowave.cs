namespace AdventOfCode.Day5;

public class FancyMicrowave
{
    public List<FancyButton> Buttons { get; }

    public FancyMicrowave(string input)
    {
        Buttons = input.Split(" ").Select(FancyButton.Parse).ToList();
    }
}
