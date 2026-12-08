using Scripts.GameComponents;
namespace Scripts.Game;
public class RegionLoader (ITextureAtlas textureAtlas)
{
    private ITextureAtlas TextureAtlas { get; } = textureAtlas;
    public void AddRegions()
    {
        AddIdleRegions();
        AddTileRegions();
        AddObjectregions();
        AddEffectRegions();
        AddEnemyRegions();
    }

    private void AddIdleRegions()
    {
        TextureAtlas.AddRegion(RegionNames.IdleNorth, 3, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IdleSouth, 7, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IdleEast, 1, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IdleWest, 5, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.Heart, 6, 8, 64, 64);
    }

    private void AddTileRegions()
    {
        TextureAtlas.AddRegion(RegionNames.DirtTile, 0, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.BrickTile, 3, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.MossyBrickTile, 4, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IceTile, 5, 0, 64, 64);

        TextureAtlas.AddRegion(RegionNames.VineStartTile, 4, 1, 64, 64);
        TextureAtlas.AddRegion(RegionNames.VineTile, 5, 1, 64, 64);

        TextureAtlas.AddRegion(RegionNames.PitTile, 0, 3, 64, 64);
        TextureAtlas.AddRegion(RegionNames.BoulderPitTile, 1, 3, 64, 64);
        TextureAtlas.AddRegion(RegionNames.PumpkinPitTile, 2, 3, 64, 64);
        TextureAtlas.AddRegion(RegionNames.InventorySlot, 3, 5, 64, 64);

        TextureAtlas.AddRegion(RegionNames.IceTile, 0, 0, 602, 602);
    }

    private void AddObjectregions()
    {
        // objects
        TextureAtlas.AddRegion(RegionNames.Rock, 0, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.Pumpkin, 1, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.VineSeed, 2, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.PumpkinSeed, 3, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.InvertedCornerWall, 4, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.SingleStandaloneWall, 5, 0, 64, 64);

        TextureAtlas.AddRegion(RegionNames.CornerWall, 0, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.Wall, 1, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.StandaloneWall, 2, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.TopOfWall, 3, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.StandaloneWallConnector, 4, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.StandaloneWallCorner, 5, 2, 64, 64);

        TextureAtlas.AddRegion(RegionNames.StandaloneWallCap, 0, 3, 64, 64);
        TextureAtlas.AddRegion(RegionNames.ClosedDoor, 1, 3, 64, 64);

        TextureAtlas.AddRegion(RegionNames.Bomb, 0, 4, 64, 64);

        TextureAtlas.AddRegion(RegionNames.TimedBomb, 0, 0, 256, 256);
        TextureAtlas.AddRegion(RegionNames.Key, 0, 0, 512, 512);
    }

    private void AddEffectRegions()
    {
        TextureAtlas.AddRegion(RegionNames.LaserBeam, 4, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.Explosion, 2, 0, 105, 96);
    }

    private void AddEnemyRegions()
    {
        // lizard mouth open states
        TextureAtlas.AddRegion(RegionNames.LizardMouthOpenWest, 0, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.LizardMouthOpenNorth, 1, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.LizardMouthOpenEast, 2, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.LizardMouthOpenSouth, 3, 2, 64, 64);

        TextureAtlas.AddRegion(RegionNames.Skeleton, 0, 0, 256, 256);
        TextureAtlas.AddRegion(RegionNames.Warlock, 0, 0, 256, 256);
        TextureAtlas.AddRegion(RegionNames.Bat, 0, 0, 40, 44);
        TextureAtlas.AddRegion(RegionNames.FrogIdleS, 0, 0, 32, 32);
        TextureAtlas.AddRegion(RegionNames.FrogIdleW, 0, 1, 32, 32);
        TextureAtlas.AddRegion(RegionNames.FrogIdleE, 0, 2, 32, 32);
        TextureAtlas.AddRegion(RegionNames.FrogIdleN, 0, 3, 32, 32);

        TextureAtlas.AddRegion(RegionNames.ZombieIdleS, 1, 0, 32, 64);
        TextureAtlas.AddRegion(RegionNames.ZombieIdleW, 1, 1, 32, 64);
        TextureAtlas.AddRegion(RegionNames.ZombieIdleE, 1, 2, 32, 64);
        TextureAtlas.AddRegion(RegionNames.ZombieIdleN, 1, 3, 32, 64);
    }
}