namespace Scripts.Game;

public interface ITile
{
    ITile Clone();
    bool Equals(ITile other);
    TileIds Id { get; }
    string RegionName { get; }
    Directions Direction { get; set; }
    Coordinate Position { get; set; }
}