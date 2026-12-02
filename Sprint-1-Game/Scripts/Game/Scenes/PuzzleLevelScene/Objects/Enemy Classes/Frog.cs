namespace Scripts.Game;

public class Frog : IEnemy
{
    public IObject Clone()
    {
        return new Frog
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.Frog && Direction == other.Direction;
    }
    public ObjectIds Id => ObjectIds.Frog;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ToFrogIdleRegionName(Directions.South);
    public int Health { get; set; } = 1;
}