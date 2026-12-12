namespace AdventOfCode.Day12;

public class WorkshopSchematic
{
    public List<WorkshopRoom> Rooms { get; } = new List<WorkshopRoom>();
    public WorkshopRoom?[] RoomsBySymbol { get; } = Enumerable.Repeat((WorkshopRoom?)null, 128).ToArray();

    public void AddRoom(WorkshopRoom room)
    {
        Rooms.Add(room);
        RoomsBySymbol[room.Symbol] = room;
    }
}
