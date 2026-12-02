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
    public string RegionName {get; set;}
    public bool IsPushable => false;
    public bool IsDestructible => false;
    public bool IsRotatable => false;
    public bool IsOpen { get; set; } = false;
    public bool IsPickable => false;
}