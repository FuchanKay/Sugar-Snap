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
    public ObjectIds Id => ObjectIds.Frog;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ToFrogIdleRegionName(Directions.South);
    public bool IsPushable => false;
    public bool IsDestructible => true;
    public bool IsRotatable => false;
    public bool IsPickable => false;
    public int Health { get; set; } = 1;
}