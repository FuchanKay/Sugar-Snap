namespace Scripts.Game;

public class CCBugTile : ITile, IWalkable
{
    public ITile Clone()
    {
        return new CCBugTile
        {

        };
    }
    public bool Equals(ITile other)
    {
        return other.Id == TileIds.CCBug;
    }
    public TileIds Id => TileIds.CCBug;
    public string RegionName => RegionNames.BugTileCC;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}