namespace Scripts.Game;

public class FloorTile : ITile, IWalkable, IRotatable
{
    public ITile Clone()
    {
        return new FloorTile
        {
            RegionName = RegionName,
            Direction = Direction
        };
    }
    public TileIds Id => TileIds.Floor;
    public string RegionName { get; set; }
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}