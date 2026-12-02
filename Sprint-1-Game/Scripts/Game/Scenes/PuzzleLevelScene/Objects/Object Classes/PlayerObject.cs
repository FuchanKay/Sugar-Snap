namespace Scripts.Game;

public class PlayerObject : IObject, IRotatable
{
    public IObject Clone()
    {
        return new PlayerObject
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Player && Direction == other.Direction;
    }
    public ObjectIds Id => ObjectIds.Player;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ToIdleRegionName(Directions.South);

}