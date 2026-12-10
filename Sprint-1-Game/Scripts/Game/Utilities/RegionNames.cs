using System;

namespace Scripts.Game;

public class RegionNames
{
    // objects
    public const string Empty = "_";
    public const string Rock = "Rock";
    public const string Pumpkin = "Pumpkin";
    public const string PumpkinSeed = "PumpkinSeed";
    public const string VineSeed = "VineSeed";
    public const string Wall = "Wall";
    public const string CornerWall = "CornerWall";
    public const string InvertedCornerWall = "ICornerWall";
    public const string StandaloneWall = "StandaloneWall";
    public const string SingleStandaloneWall = "SingleStandaloneWall";
    public const string StandaloneWallConnector = "StandaloneWallConnector";
    public const string StandaloneWallCorner = "StandaloneWallCorner";
    public const string StandaloneWallCap = "StandaloneWallCap";
    public const string WallTop = "WallTop";
    public const string ClosedDoor = "ClosedDoor";
    public const string OpenDoor = "OpenDoor";
    public const string Bomb = "Bomb";
    public const string Key = "Key";
    public const string TimedBomb = "TimedBomb";
    public const string Explosion = "Explosion";

    // tiles
    public const string DirtTile = "Dirt";
    public const string GrassTile = "Grass";
    public const string BrickTile = "Brick";
    public const string MossyBrickTile = "MossyBrick";
    public const string PumpkinSeedTile = "PumpkinSeed";
    public const string VineSeedTile = "VineSeed";
    public const string VineStartTile = "VineStart";
    public const string VineTile = "Vine";
    public const string PitTile = "Pit";
    public const string BoulderPitTile = "BoulderPit";
    public const string PumpkinPitTile = "PumpkinPit";
    public const string IceTile = "Ice";
    public const string InventorySlot = "InventorySlot";
    public const string BugTile = "Bug";
    public const string BugTileCC = "CCBug";
    public const string LaserBeam = "LaserBeam";
    public const string Firefly = "Firefly";

    // player/npc states
    public const string Player = "Player";
    public const string Heart = "Heart";
    public const string IdleSouth = "ObjectIdleSouth";
    public const string IdleNorth = "ObjectIdleNorth";
    public const string IdleEast = "ObjectIdleEast";
    public const string IdleWest = "ObjectIdleWest";

    public const string BlueLizard = "BlueLizard";
    public const string RedLizard = "RedLizard";
    public const string LizardMouthOpenNorth = "LizardMouthOpenNorth";
    public const string LizardMouthOpenEast = "LizardMouthOpenEast";
    public const string LizardMouthOpenSouth = "LizardMouthOpenSouth";
    public const string LizardMouthOpenWest = "LizardMouthOpenWest";

    public const string Frog = "Frog";
    public const string FrogIdleN = "FrogIdleN";
    public const string FrogIdleE = "FrogIdleE";
    public const string FrogIdleS = "FrogIdleS";
    public const string FrogIdleW = "FrogIdleW";

    public const string Zombie = "Zombie";
    public const string ZombieIdleN = "Zombie Idle North";
    public const string ZombieIdleE = "Zombie Idle East";
    public const string ZombieIdleS = "Zombie Idle South";
    public const string ZombieIdleW = "Zombie Idle West";
    public const string Skeleton = "Skeleton";
    public const string Warlock = "Warlock";
    public const string Bat = "Bat";

    public static string ToIdleRegionName(Directions direction)
    {
        return direction switch
        {
            Directions.North => RegionNames.IdleNorth,
            Directions.East => RegionNames.IdleEast,
            Directions.South => RegionNames.IdleSouth,
            Directions.West => RegionNames.IdleWest,
            _ => RegionNames.IdleEast,
        };
    }

    public static string ToLizardMouthOpenName(Directions direction)
    {
        return direction switch
        {
            Directions.North => RegionNames.LizardMouthOpenNorth,
            Directions.East => RegionNames.LizardMouthOpenEast,
            Directions.South => RegionNames.LizardMouthOpenSouth,
            Directions.West => RegionNames.LizardMouthOpenWest,
            _ => throw new ArgumentException("Direction not found"),
        };
    }

    public static string ToFrogIdleRegionName(Directions direction)
    {
        return direction switch
        {
            Directions.North => RegionNames.FrogIdleN,
            Directions.East => RegionNames.FrogIdleE,
            Directions.South => RegionNames.FrogIdleS,
            Directions.West => RegionNames.FrogIdleW,
            _ => RegionNames.FrogIdleS,
        };
    }

    public static string ToZombieIdleRegionName(Directions direction)
    {
        return direction switch
        {
            Directions.North => RegionNames.ZombieIdleN,
            Directions.East => RegionNames.ZombieIdleE,
            Directions.South => RegionNames.ZombieIdleS,
            Directions.West => RegionNames.ZombieIdleW,
            _ => RegionNames.FrogIdleS,
        };
    }
}