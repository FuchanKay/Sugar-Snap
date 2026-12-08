using CsvHelper;

namespace Scripts.Game;

public class KeyObject : IObject
{
    public IObject Clone()
    {
        return new KeyObject
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Key;
    }
    public ObjectIds Id => ObjectIds.Key;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => AnimationNames.KeyIdle;
}