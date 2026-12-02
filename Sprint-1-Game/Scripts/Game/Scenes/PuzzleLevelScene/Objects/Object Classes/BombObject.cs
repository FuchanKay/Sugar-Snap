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
    public ObjectIds Id => ObjectIds.Bomb;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.Bomb;

}