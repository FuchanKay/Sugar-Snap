namespace Scripts.Game;

/*Red Lizards (Hard): Red lizards will shoot a beam of fire in the direction it is facing when the player walks into line of sight. Pushable. 
Up/Down/Left/Right
Shooting fire
Dead (squished?)
*/

public class RedLizard : IEnemy, IPushable, IRotatable
{
    public IObject Clone()
    {
        return new RedLizard
        {
            Direction = Direction
        };
    }
    public bool Equals(IObject other)
    {
        return other.Id == ObjectIds.RedLizard && Direction == other.Direction;
    }
    public ObjectIds Id => ObjectIds.RedLizard;
    public Directions Direction { get; set; } = Directions.South;
    public Coordinate Position { get; set; }
    public string RegionName => RegionNames.ToIdleRegionName(Directions.South);

    public int Health { get; set; } = 1;
}