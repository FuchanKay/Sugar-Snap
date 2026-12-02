namespace Scripts.Game;

public class EmptyObject : IObject
{
    public IObject Clone()
    {
        return new EmptyObject
        {
            Direction = Direction
        };
    }
    public ObjectIds Id => ObjectIds.Empty;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
    public string RegionName => "";
}