namespace Scripts.Game;

/*Red Lizards (Hard): Red lizards will shoot a beam of fire in the direction it is facing when the player walks into line of sight. Pushable. 
Up/Down/Left/Right
Shooting fire
Dead (squished?)
*/

public class RedLizard : IEnemy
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
    public string RegionName => RegionNames.ToIdleRegionName(Directions.South);
    public bool IsPushable => true;
    public bool IsDestructible => false;
    public bool IsRotatable => true;
    public bool IsPickable => false;

    public int Health { get; set; } = 1;
}