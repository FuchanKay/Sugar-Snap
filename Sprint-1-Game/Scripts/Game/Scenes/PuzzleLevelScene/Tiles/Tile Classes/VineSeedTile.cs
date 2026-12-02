namespace Scripts.Game;

public class VineSeedTile : ITile, IWalkable, IRotatable
{
    public ITile Clone()
    {
        return new VineSeedTile
        {
            Direction = Direction
        };
    }
    public TileIds Id => TileIds.VineSeed;
    public string RegionName => RegionNames.VineSeedTile;
    public Directions Direction { get; set; } = Directions.North;
    public Coordinate Position { get; set; }
}