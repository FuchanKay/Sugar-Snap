namespace Scripts.Game;

public class TimedBombObject : IObject, IPushable, ICollectable
{
    public IObject Clone()
    {
        return new TimedBombObject
        {
            Direction = Direction,
            TimeRemaining = TimeRemaining
        };
    }
    public bool Equals(IObject other)
    {
        if (other.Id != ObjectIds.TimedBomb) return false;
        var otherAsTimedBomb = (TimedBombObject) other;
        return TimeRemaining == otherAsTimedBomb.TimeRemaining;
    }
    public ObjectIds Id => ObjectIds.TimedBomb;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.TimedBomb;
    public int TimeRemaining { get; set; } = 3;

}