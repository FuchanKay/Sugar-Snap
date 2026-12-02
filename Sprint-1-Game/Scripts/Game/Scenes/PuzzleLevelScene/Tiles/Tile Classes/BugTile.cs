namespace Scripts.Game;

public class BugTile : ITile, IWalkable
{
    public ITile Clone()
    {
        return new BugTile
        {

        };
    }
    public bool Equals(ITile other)
    {
        return other.Id == TileIds.Bug;
    }
    public TileIds Id => TileIds.Bug;
    public string RegionName => RegionNames.BugTile;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}