namespace Scripts.Game;

public class VineSeedObject() : IObject, IPushable, IDestructible
{
    public IObject Clone()
    {
        return new VineSeedObject
        {
            Direction = Direction
        };
    }
    public ObjectIds Id => ObjectIds.VineSeed;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.VineSeed;

}