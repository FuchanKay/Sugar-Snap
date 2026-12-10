namespace Scripts.Game;

public class WallObject() : IObject, IRotatable
{
    public IObject Clone()
    {
        return new WallObject
        {
            Direction = Direction,
            RegionName = RegionName
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Wall && RegionName == other.RegionName;
    }
    public ObjectIds Id => ObjectIds.Wall;
    public Directions Direction { get; set; } = Directions.North;
    public Coordinate Position { get; set; }
    public string RegionName { get; set; }
}