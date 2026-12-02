namespace Scripts.Game;

public class DoorObject : IObject
{
    public IObject Clone()
    {
        return new DoorObject
        {
            Direction = Direction,
            IsOpen = IsOpen,
            RegionName = RegionName,
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Door;
    }
    public ObjectIds Id => ObjectIds.Door;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ClosedDoor;
    public bool IsOpen { get; set; } = false;
}