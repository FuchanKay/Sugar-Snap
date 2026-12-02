namespace Scripts.Game;

public class EmptyTile : ITile
{
    public ITile Clone()
    {
        return new EmptyTile
        {

        };
    }
    public TileIds Id => TileIds.Empty;
    public string RegionName => "";
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}