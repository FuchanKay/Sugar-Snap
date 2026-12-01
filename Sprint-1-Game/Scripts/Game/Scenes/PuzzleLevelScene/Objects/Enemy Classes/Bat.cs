namespace Scripts.Game;

public class Bat : IEnemy
{
    public IObject Clone()
    {
        return new Bat
        {
            Direction = Direction
        };
    }
    public ObjectIds Id => ObjectIds.Bat;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.Bat;
    public bool IsPushable => false;
    public bool IsDestructible => true;
    public bool IsRotatable => false;
    public bool IsPickable => false;
    public int Health { get; set; } = 1;
}