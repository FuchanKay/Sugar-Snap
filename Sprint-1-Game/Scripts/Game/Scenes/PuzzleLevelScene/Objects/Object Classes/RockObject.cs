namespace Scripts.Game;

public class RockObject() : IObject, IPushable, IDestructible
{
    public IObject Clone()
    {
        return new RockObject
        {
            Direction = Direction,
            RegionName = RegionName,
        };
    }
    public ObjectIds Id => ObjectIds.Rock;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
    public string RegionName { get; set; }
    public string TextureName { get; set; }

}