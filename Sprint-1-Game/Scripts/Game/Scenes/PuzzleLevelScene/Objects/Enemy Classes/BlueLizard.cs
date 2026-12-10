namespace Scripts.Game;

/*Blue Lizards (Hard): Blue lizards will shoot a beam of fire in the direction it is facing when the player snaps. Pushable. 
Up/Down/Left/Right
Shooting fire
Dead (squished?)
*/
public class BlueLizard : IEnemy, IPushable, IRotatable
{
    public IObject Clone()
    {
        return new BlueLizard
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.BlueLizard && Direction == other.Direction;
    }

    public ObjectIds Id => ObjectIds.BlueLizard;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ToIdleRegionName(Directions.South);
    public int Health { get; set; } = 1;
}