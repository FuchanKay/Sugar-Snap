namespace Scripts.Game;

public class PumpkinSeedTile : ITile, IWalkable, IRotatable
{
    public ITile Clone()
    {
        return new PumpkinSeedTile
        {
            Direction = Direction
        };
    }
    public bool Equals(ITile other)
    {
        return other.Id == TileIds.PumpkinSeed && Direction == other.Direction;
    }
    public TileIds Id => TileIds.PumpkinSeed;
    public string RegionName => RegionNames.PumpkinSeedTile;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}