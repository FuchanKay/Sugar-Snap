namespace Scripts.Game;

public interface IObject
{
    IObject Clone();
    ObjectIds Id { get; }
    Directions Direction { get; set; }
    Coordinate Position { get; set; }
    string RegionName { get; }
    bool IsDestructible { get; }
    bool IsPushable { get; }
    bool IsRotatable { get; }
    bool IsPickable { get; }
}