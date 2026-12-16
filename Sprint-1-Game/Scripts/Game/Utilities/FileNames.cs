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
    public readonly static string[] LevelFileNames = ["Content/Levels/Test Level.csv", 
    "Content/Levels/Dark Maze.csv", 
    "Content/Levels/Bombs Away.csv", 
    "Content/Levels/Dangerous Maze.csv", 
    "Content/Levels/Magic Trick.csv", 
    "Content/Levels/Target Practice.csv", 
    "Content/Levels/Slippery Situation.csv", 
    "Content/Levels/Bowling.csv",
    "Content/Levels/Uh Oh.csv",
    "Content/Levels/Frog Friends.csv",
    "Content/Levels/Build a Bridge Sim.csv",
    "Content/Levels/Crossy Road.csv",
    "Content/Levels/Around the World.csv",
    "Content/Levels/Use It Wisely.csv",
    "Content/Levels/With Great Power.csv",
    "Content/Levels/Swaptastic.csv",
    "Content/Levels/Feet Finder.csv"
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