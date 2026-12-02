namespace Scripts.Game;

public interface IObject
{
    IObject Clone();
    ObjectIds Id { get; }
    Directions Direction { get; set; }
    Coordinate Position { get; set; }
    string RegionName { get; }
}