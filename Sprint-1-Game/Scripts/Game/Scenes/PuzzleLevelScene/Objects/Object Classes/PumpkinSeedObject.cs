namespace Scripts.Game;

public class PumpkinSeedObject() : IObject, IPushable, IDestructible
{
    public IObject Clone()
    {
        return new PumpkinSeedObject
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.PumpkinSeed;
    }
    public ObjectIds Id => ObjectIds.PumpkinSeed;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.PumpkinSeed;

}