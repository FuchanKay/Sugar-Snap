namespace Scripts.Game;

public class BombObject : IObject, IPushable, ICollectable
{
    public IObject Clone()
    {
        return new BombObject
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Bomb;
    }
    public ObjectIds Id => ObjectIds.Bomb;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.Bomb;

}