namespace Scripts.Game;

public class TimedBombObject : IObject
{
    public IObject Clone()
    {
        return new TimedBombObject
        {
            Direction = Direction,
            TimeRemaining = TimeRemaining
        };
    }
    public ObjectIds Id => ObjectIds.TimedBomb;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.TimedBomb;
    public int TimeRemaining { get; set; } = 3;
    public bool IsPushable => true;
    public bool IsDestructible => false;
    public bool IsRotatable => false;
    public bool IsPickable => true;

}