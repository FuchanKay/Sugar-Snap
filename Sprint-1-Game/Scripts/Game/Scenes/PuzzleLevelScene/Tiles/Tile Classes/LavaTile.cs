namespace Scripts.Game;

public class LavaTile : ITile
{
    public ITile Clone()
    {
        return new LavaTile
        {

        };
    }
    public TileIds Id => TileIds.Lava;
    public string RegionName => RegionNames.LavaTile;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}