using System.Collections.Generic;
using System.IO;
using System;

namespace Scripts.Game;

public class FileNames
{
    public readonly static string TileTextures = "Images/tile-sprites";
    public readonly static string ObjectTextures = "Images/object-sprites";
    public readonly static string EffectTextures = "Images/effect-sprites";
    public readonly static string NpcTextures = "Images/npc-sprites";
    public readonly static string WallTexture = "Images/stonewall";
    public readonly static string PlayerTexture = "Images/player-sprites";
    public readonly static string SlashTexture = "Images/skeletonAttackEffect";

    public readonly static string SkeletonTexture = "Images/skeleton";
    public readonly static string BlueLizardTexture = "Images/blue-lizard-sprites";
    public readonly static string RedLizardTexture = "Images/red-lizard-sprites";
    public readonly static string BatTexture = "Images/bat";
    public readonly static string FrogTexture = "Images/frog";
    public readonly static string ZombieTexture = "Images/zombie";
    public readonly static string FontTexture = "Images/hud_font_sheet";
    public readonly static string GameTitle = "Images/GameTitle";
    public readonly static string TitleSceneBackground = "Images/TitleSceneBackground";
    public readonly static string[] LevelFileNames = ["Content/Levels/level1.csv", 
    "Content/Levels/level2.csv", 
    "Content/Levels/level3.csv", 
    "Content/Levels/level4.csv", 
    "Content/Levels/level5.csv", 
    "Content/Levels/level6.csv", 
    "Content/Levels/level7.csv", 
    "Content/Levels/level8.csv",
    "Content/Levels/level9.csv",
    "Content/Levels/level10.csv",
    "Content/Levels/level11.csv",
    "Content/Levels/level12.csv",
    "Content/Levels/level13.csv",
    "Content/Levels/level14.csv",
    "Content/Levels/level15.csv",
    "Content/Levels/level16.csv",
    "Content/Levels/level17.csv"
    ];

    public readonly static List<string> CustomLevelFileNames = [];

    public readonly static string[] ObjectSelectorFileNames = 
    [
    "Content/PaletteGrids/object-grid-1.csv",
    ];

    public readonly static string[] TileSelectorFileNames = 
    [
    "Content/PaletteGrids/tile-grid-1.csv",
    "Content/PaletteGrids/tile-grid-2.csv",
    ];

    public readonly static string SnapAudio = "audio/snap";
    public readonly static string SongAudio = "audio/song";
    public readonly static string DefaultFont = "Font/defaultFont";
    public readonly static string DungeonFont = "Font/DungeonDepths-owJWV";
    public readonly static string ExplosionAudio = "audio/explosion";
    public readonly static string PickupAudio = "audio/pickItem";
    public readonly static string SlashAudio = "audio/slashAttack";
    public readonly static string MagicSparkleAudio = "audio/magicSparkle";
    public readonly static string LaserBeamAudio = "audio/laserBeam";
    public readonly static string WaterSplashAudio = "audio/waterSplash";
    public readonly static string LavaFizzAudio = "audio/fizz";
    public readonly static string StoneScrapeAudio = "audio/stoneScrape";
    public readonly static string DeathAudio = "audio/entityDeath";
    public readonly static string WaterGurgleAudio = "audio/water";
    public readonly static string LavaBubbleAudio = "audio/lava";
    public readonly static string IceSlideAudio = "audio/iceSlide";
    public readonly static string FogOfWarEffect = "Effects/FogOfWarEffect";

    public static string GetProjectDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && dir.GetFiles("*.csproj").Length == 0)
            dir = dir.Parent;

        return dir?.FullName ?? AppContext.BaseDirectory;
    }
}