namespace Scripts.Game;

public class PitTile : ITile
{
    public ITile Clone()
    {
        return new PitTile
        {

        };
    }
    public bool Equals(ITile other)
    {
        return other.Id == TileIds.Pit;
    }
    public TileIds Id => TileIds.Pit;
    public string RegionName => RegionNames.PitTile;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}