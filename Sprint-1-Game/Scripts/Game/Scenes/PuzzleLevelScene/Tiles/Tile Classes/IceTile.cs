using System.Data.SqlTypes;

namespace Scripts.Game;

public class IceTile : ITile, IWalkable
{
    public ITile Clone()
    {
        return new IceTile
        {

        };
    }
    public bool Equals(ITile other)
    {
        return other.Id == TileIds.Ice;
    }
    public TileIds Id => TileIds.Ice;
    public string RegionName => RegionNames.IceTile;
    public Directions Direction { get; set; }
    public Coordinate Position { get; set; }
}