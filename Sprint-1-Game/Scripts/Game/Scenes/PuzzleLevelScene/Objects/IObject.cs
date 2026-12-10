namespace Scripts.Game;

public interface IObject
{
    IObject Clone();
    bool Equals(IObject other);
    ObjectIds Id { get; }
    Directions Direction { get; set; }
    Coordinate Position { get; set; }
    string RegionName { get; }
}