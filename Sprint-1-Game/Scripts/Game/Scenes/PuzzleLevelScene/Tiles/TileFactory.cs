namespace Scripts.Game;

public class TileFactory()
{
    public static ITile CreateEmptyTile()
    {
        return new EmptyTile
        {

        };
    }
    private static ITile CreateFloorTile(string regionName, Directions direction)
    {
        return new FloorTile
        {
            RegionName = regionName,
            Direction = direction
        };
    }

    public static ITile CreateDirtTile()
    {
        return CreateFloorTile(RegionNames.DirtTile, Directions.North);
    }

    public static ITile CreateGrassTile()
    {
        return CreateFloorTile(AnimationNames.GrassTileIdle, Directions.North);
    }

    public static ITile CreateBrickTile()
    {
        return CreateFloorTile(RegionNames.BrickTile, Directions.North);
    }

    public static ITile CreateMossyBrickTile()
    {
        return CreateFloorTile(RegionNames.MossyBrickTile, Directions.North);
    }

    public static ITile CreatePitBoulderTile()
    {
        return CreateFloorTile(RegionNames.BoulderPitTile, Directions.North);
    }

    public static ITile CreateWaterBoulderTile()
    {
        return CreateFloorTile(AnimationNames.WaterBoulderIdle, Directions.North);
    }

    public static ITile CreatePitPumpkinTile()
    {
        return CreateFloorTile(RegionNames.PumpkinPitTile, Directions.North);
    }

    public static ITile CreateWaterPumpkinTile()
    {
        return CreateFloorTile(AnimationNames.WaterPumpkinIdle, Directions.North);
    }

    public static ITile CreateVineStartTile(Directions direction)
    {
        return CreateFloorTile(RegionNames.VineStartTile, direction);
    }

    public static ITile CreateVineTile(Directions direction)
    {
        return CreateFloorTile(RegionNames.VineTile, direction);
    }
    public static ITile CreatePitTile()
    {
        return new PitTile
        {

        };
    }

    public static ITile CreateWaterTile()
    {
        return new WaterTile
        {
        };
    }

    public static ITile CreateIceTile()
    {
        return new IceTile
        {
        };
    }

    public static ITile CreateLavaTile()
    {
        return new LavaTile
        {
        };
    }

    public static ITile CreateBugTile()
    {
        return new BugTile
        {

        };
    }

    public static ITile CreateCCBugTile()
    {
        return new CCBugTile
        {

        };
    }

    public static ITile CreateVineSeedTile()
    {
        return new VineSeedTile
        {

        };
    }

    public static ITile CreateVineSeedTile(Directions direction)
    {
        return new VineSeedTile
        {
            Direction = direction
        };
    }

    public static ITile CreatePumpkinSeedTile()
    {
        return new PumpkinSeedTile
        {

        };
    }
}