using System;
using System.IO;
using static Scripts.Game.LevelContext;

namespace Scripts.Game;

public class LevelFileParser()
{
    private readonly string Delimiter = ",";
    private readonly string DirectionDelimiter = ".";
    private readonly int NameIdx = 0;
    private readonly int WidthIdx = 1;
    private readonly int HeightIdx = 2;
    private readonly int FogOfWarIdx = 3;
    private readonly int SpacerRow = 1;
    public static string[] ParseLevelFile(string levelFilePath)
    {
        return File.ReadAllLines(levelFilePath);
    }

    public string GetLevelName(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        return headerParts[NameIdx];
    }

    public int GetLevelWidth(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        return int.Parse(headerParts[WidthIdx]);
    }

    public int GetLevelHeight(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        return int.Parse(headerParts[HeightIdx]);
    }

    public FogOfWarState GetFogOfWar(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        string fogOfWarIndicator = headerParts[FogOfWarIdx];
        if (fogOfWarIndicator.Equals("Fog")) return FogOfWarState.Trail;
        if (fogOfWarIndicator.Equals("Dark")) return FogOfWarState.NoTrail;
        return FogOfWarState.None;
    }

    public GridPointer CreateGrids(string[] levelFile)
    {
        var gridPointer = new GridPointer();
        gridPointer.Init();

        int levelHeight = GetLevelHeight(levelFile);
        int levelWidth = GetLevelWidth(levelFile);

        int tileGridIdx = SpacerRow;
        int objectGridIdx = SpacerRow * 2 + levelHeight;

        for (int y = 0; y < levelHeight; y++)
        {
            string tileLine = levelFile[tileGridIdx + y];
            string objectLine = levelFile[objectGridIdx + y];
            string[] tileValues = tileLine.Split(Delimiter);
            string[] objectValues = objectLine.Split(Delimiter);

            for (int x = 0; x < levelWidth; x++)
            {
                string tileValue = tileValues[x];
                string objectValue = objectValues[x];
                ITile tile = ProcessTile(tileValue, x, y);
                IObject obj = ProcessObject(objectValue, x, y);
                Grid grid = new()
                {
                    Tile = tile,
                    Object = obj
                };
                gridPointer.SetGrid(new Coordinate(x, y), grid);
            }
        }
        return gridPointer;
    }

    private ITile ProcessTile(string tileValue, int x, int y)
    {
        string[] tileParts = tileValue.Split(DirectionDelimiter);
        string tileType = tileParts[0];

        if (tileParts.Length == 1)
        {
            string[] fixedBuffer = new string[2];
            tileParts.CopyTo(fixedBuffer, 0);
            tileParts = fixedBuffer;
            tileParts[1] = "0";
        }

        string strDirection = tileParts[1];
        var direction = Directions.North;
        if (int.TryParse(strDirection, out var numDirection))
        {
            direction = (Directions)(numDirection % 4);
        }

        ITile tile = tileType switch
        {
            "_" => TileFactory.CreateEmptyTile(),
            "Dirt" => TileFactory.CreateDirtTile(),
            AnimationNames.GrassTileIdle => TileFactory.CreateGrassTile(),
            "Brick" => TileFactory.CreateBrickTile(),
            "MossyBrick" => TileFactory.CreateMossyBrickTile(),
            "VineSeed" => TileFactory.CreateVineSeedTile(),
            "PumpkinSeed" => TileFactory.CreatePumpkinSeedTile(),
            "Pit" => TileFactory.CreatePitTile(),
            "Lava" => TileFactory.CreateLavaTile(),
            "Water" => TileFactory.CreateWaterTile(),
            "Ice" => TileFactory.CreateIceTile(),
            "Bug" => TileFactory.CreateBugTile(),
            "CCBug" => TileFactory.CreateCCBugTile(),
            "PitBoulder" => TileFactory.CreatePitBoulderTile(),
            AnimationNames.WaterBoulderIdle => TileFactory.CreateWaterBoulderTile(),
            "PitPumpkin" => TileFactory.CreatePitPumpkinTile(),
            AnimationNames.WaterPumpkinIdle => TileFactory.CreateWaterPumpkinTile(),
            "VineStart" => TileFactory.CreateVineStartTile(direction),
            "Vine" => TileFactory.CreateVineTile(direction),
            _ => throw new Exception($"Unknown tile value: {tileValue} at position ({x}, {y})")
        };
        return tile;
    }

    private IObject ProcessObject(string objectValue, int x, int y)
    {
        string[] objectParts = objectValue.Split(DirectionDelimiter);
        string objectType = objectParts[0];

        if (objectParts.Length == 1)
        {
            string[] fixedBuffer = new string[2];
            objectParts.CopyTo(fixedBuffer, 0);
            objectParts = fixedBuffer;
            objectParts[1] = "0";
        }

        string strDirection = objectParts[1];
        var direction = Directions.North;
        if (int.TryParse(strDirection, out var numDirection))
        {
            direction = (Directions)(numDirection % 4);
        }

        IObject obj = objectType switch
        {
            RegionNames.Empty => ObjectFactory.CreateEmpty(),
            RegionNames.Player => ObjectFactory.CreatePlayer(),
            RegionNames.Rock => ObjectFactory.CreateDefaultRock(),
            RegionNames.Pumpkin => ObjectFactory.CreatePumpkin(),
            RegionNames.Wall => ObjectFactory.CreateWall(direction),
            RegionNames.CornerWall => ObjectFactory.CreateCornerWall(direction),
            RegionNames.InvertedCornerWall => ObjectFactory.CreateInvertedCornerWall(direction),
            RegionNames.StandaloneWall => ObjectFactory.CreateStandaloneWall(direction),
            RegionNames.SingleStandaloneWall => ObjectFactory.CreateSingleStandaloneWall(direction),
            RegionNames.StandaloneWallCap => ObjectFactory.CreateStandaloneWallCap(direction),
            RegionNames.StandaloneWallCorner => ObjectFactory.CreateStandaloneWallCorner(direction),
            RegionNames.StandaloneWallConnector => ObjectFactory.CreateStandaloneWallConnector(direction),
            RegionNames.WallTop => ObjectFactory.CreateTopOfWall(direction),
            RegionNames.Bomb => ObjectFactory.CreateBomb(),
            RegionNames.ClosedDoor => ObjectFactory.CreateClosedDoor(),
            AnimationNames.OpenDoorIdle => ObjectFactory.CreateOpenDoor(),
            AnimationNames.KeyIdle => ObjectFactory.CreateKey(),
            RegionNames.TimedBomb => ObjectFactory.CreateTimedBomb(),
            RegionNames.Skeleton => ObjectFactory.CreateSkeleton(),
            AnimationNames.WarlockIdle => ObjectFactory.CreateWarlock(),
            RegionNames.BlueLizard => ObjectFactory.CreateBlueLizard(direction),
            RegionNames.RedLizard => ObjectFactory.CreateRedLizard(direction),
            RegionNames.Bat => ObjectFactory.CreateBat(),
            RegionNames.Frog => ObjectFactory.CreateFrog(),
            RegionNames.Zombie => ObjectFactory.CreateZombie(),
            AnimationNames.FireflyIdle => ObjectFactory.CreateFirefly(),
            _ => throw new Exception($"Unknown object value: {objectValue} at position ({x}, {y})")
        };
        return obj;
    }
}
