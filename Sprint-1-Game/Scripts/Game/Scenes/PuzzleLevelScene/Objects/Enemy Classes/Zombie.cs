namespace Scripts.Game;

public class Zombie : IEnemy
{
    public IObject Clone()
    {
        return new Zombie
        {
            Direction = Direction
        };
    }
    public ObjectIds Id => ObjectIds.Zombie;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ToZombieIdleRegionName(Directions.South);
    public int Health { get; set; } = 1;

}