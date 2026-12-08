namespace Scripts.Game;

public class Firefly : IObject, IDestructible
{
    public IObject Clone()
    {
        return new Firefly
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Firefly;
    }
    public ObjectIds Id => ObjectIds.Firefly;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
    public string RegionName => AnimationNames.FireflyIdle;
}