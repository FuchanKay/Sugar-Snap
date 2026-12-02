namespace Scripts.Game;

public class WaterTile : ITile
{
    public ITile Clone()
    {
        return new WaterTile
        {

        };
    }
    public TileIds Id => TileIds.Water;
    public string RegionName => RegionNames.WaterTile;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}