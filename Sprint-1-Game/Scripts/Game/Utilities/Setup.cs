using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Scripts.GameComponents;
namespace Scripts.Game;

public class Setup(ContentManager content, GameWindow window)
{
    //TODO: If there are any save file stuff that needs to be resolved it should be done here. 
    private IAudioManager AudioManager;
    private IInputManager ButtonInput;
    private IInputManager MouseInput;
    private ITextureAtlas TextureAtlas;
    private ShaderManager ShaderManager;
    private UIFontAtlas UIFontAtlas = new(content);
    public void Initialize(out SceneManager sceneManager)
    {
        ButtonInput = new KeyboardInputManager();
        MouseInput = new MouseInputManager();
        AudioManager = new AudioManager();
        ShaderManager = new ShaderManager();

        TextureAtlas = new TextureAtlas(content);

        MapDefaultInputs();
        AddAnimations();
        AddRegions();
        AddFont();
        sceneManager = new(ButtonInput, MouseInput, AudioManager, ShaderManager, TextureAtlas, UIFontAtlas, window);
        sceneManager.Init();
    }

    public void LoadContent()
    {
        BindAllTextures();
        LoadAudio();
        LoadEffects();
    }


    private void MapDefaultInputs()
    {
        ButtonInput.MapInput(InputNames.MoveNorth, (int)Keys.W);
        ButtonInput.MapInput(InputNames.MoveEast, (int)Keys.D);
        ButtonInput.MapInput(InputNames.MoveSouth, (int)Keys.S);
        ButtonInput.MapInput(InputNames.MoveWest, (int)Keys.A);
        ButtonInput.MapInput(InputNames.MoveNorthAlt, (int)Keys.Up);
        ButtonInput.MapInput(InputNames.MoveEastAlt, (int)Keys.Right);
        ButtonInput.MapInput(InputNames.MoveSouthAlt, (int)Keys.Down);
        ButtonInput.MapInput(InputNames.MoveWestAlt, (int)Keys.Left);

        ButtonInput.MapInput(InputNames.ChangeLevel, (int)Keys.B);
        ButtonInput.MapInput(InputNames.RotatePaintBrush, (int)Keys.R);

        ButtonInput.MapInput(InputNames.LCtrl, (int)Keys.LeftControl);
        ButtonInput.MapInput(InputNames.LShift, (int)Keys.LeftShift);

        ButtonInput.MapInput(InputNames.ToggleObjectView, (int)Keys.H);

        ButtonInput.MapInput(InputNames.Snap, (int)Keys.F);

        ButtonInput.MapInput(InputNames.ExitGame, (int)Keys.Q);
        ButtonInput.MapInput(InputNames.Resume, (int)Keys.Escape);
        ButtonInput.MapInput(InputNames.ResetGame, (int)Keys.R);
        ButtonInput.MapInput(InputNames.ResetLevel, (int)Keys.R);

        ButtonInput.MapInput(InputNames.ObjectPaintBrushMode, (int)Keys.P);
        ButtonInput.MapInput(InputNames.EraserBrushMode, (int)Keys.E);
        ButtonInput.MapInput(InputNames.TileBrushMode, (int)Keys.T);
        ButtonInput.MapInput(InputNames.CycleBrushLeft, (int)Keys.A);
        ButtonInput.MapInput(InputNames.CycleBrushRight, (int)Keys.D);
        ButtonInput.MapInput(InputNames.PlayLevel, (int)Keys.M);

        ButtonInput.MapInput(InputNames.Undo, (int)Keys.Z);
        ButtonInput.MapInput(InputNames.Redo, (int)Keys.Y);

        ButtonInput.MapInput(InputNames.PickItem, (int)Keys.G);
        ButtonInput.MapInput(InputNames.UseItem1, (int)Keys.D1);
        ButtonInput.MapInput(InputNames.UseItem2, (int)Keys.D2);
        ButtonInput.MapInput(InputNames.UseItem3, (int)Keys.D3);

        MouseInput.MapInput(InputNames.Select, (int)MouseButtons.Left);
        MouseInput.MapInput(InputNames.EraserBrushMode, (int)MouseButtons.Right);
    }

    private void AddAnimations()
    {
        // player idle states
        int idleDelay = 500;
        TextureAtlas.AddAnimation(AnimationNames.IdleSouth, 2, 6, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.IdleEast, 3, 6, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.IdleNorth, 4, 6, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.IdleWest, 5, 6, 2, 64, 64, idleDelay);

        // walk
        int walkDelay = 50;
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkNorth, 4, 0, 6, 64, 64, walkDelay);
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkSouth, 5, 0, 6, 64, 64, walkDelay);
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkEast, 2, 0, 6, 64, 64, walkDelay);
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkWest, 3, 0, 6, 64, 64, walkDelay);

        // snap
        TextureAtlas.AddAnimation(AnimationNames.PlayerSnap, 8, 0, 6, 64, 64);

        // rotate counterclockwise
        int rotateFrames = 2;
        int rotateDelay = 200;
        TextureAtlas.AddAnimation(AnimationNames.RotateSE, 0, 0, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.RotateEN, 0, 2, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.RotateNW, 0, 4, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.RotateWS, 0, 6, rotateFrames, 64, 64, rotateDelay);
        // rotate clockwise
        TextureAtlas.AddAnimation(AnimationNames.RotateSW, 1, 0, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.RotateWN, 1, 2, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.RotateNE, 1, 4, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.RotateES, 1, 6, rotateFrames, 64, 64, rotateDelay);

        // push
        int pushFrames = 4;
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushNorth, 7, 4, pushFrames, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushSouth, 7, 0, pushFrames, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushEast, 6, 0, pushFrames, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushWest, 6, 4, pushFrames, 64, 64);

        // tiles
        int tileIdleDelay = 600;
        TextureAtlas.AddAnimation(AnimationNames.GrassTileIdle, 0, 1, 2, 64, 64, idleDelay);

        TextureAtlas.AddAnimation(AnimationNames.PumpkinSeedTileIdle, 1, 0, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.VineSeedTileIdle, 1, 2, 2, 64, 64, idleDelay);

        TextureAtlas.AddAnimation(AnimationNames.BugTileIdle, 2, 1, 2, 64, 64, 300);
        TextureAtlas.AddAnimation(AnimationNames.BugTileRotate, 2, 0, rotateFrames, 64, 64, rotateDelay);
        TextureAtlas.AddAnimation(AnimationNames.CCBugTileIdle, 2, 4, 2, 64, 64, 300);
        TextureAtlas.AddAnimation(AnimationNames.BugTileRotateCC, 2, 3, rotateFrames, 64, 64, rotateDelay);

        TextureAtlas.AddAnimation(AnimationNames.LavaIdle, 3, 3, 3, 64, 64, tileIdleDelay);
        TextureAtlas.AddAnimation(AnimationNames.WaterIdle, 4, 0, 3, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.WaterBoulderIdle, 4, 3, 3, 64, 64, tileIdleDelay);
        TextureAtlas.AddAnimation(AnimationNames.WaterPumpkinIdle, 5, 0, 3, 64, 64, tileIdleDelay);

        // objects
        TextureAtlas.AddAnimation(AnimationNames.PumpkinGrowth, 1, 0, 6, 64, 64, 125);

        // effects
        TextureAtlas.AddAnimation(AnimationNames.Explosion, 0, 0, 4, 105, 96);
        TextureAtlas.AddAnimation(AnimationNames.LaserImpact, 0, 0, 4, 105, 96, 150);
        TextureAtlas.AddAnimation(AnimationNames.LavaSplash, 1, 0, 6, 64, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.WaterSplash, 0, 0, 6, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.Slash, 2, 0, 6, 64, 64, 30);

        //door open
        TextureAtlas.AddAnimation(AnimationNames.DoorOpening, 3, 1, 4, 64, 64, 150);
        TextureAtlas.AddAnimation(AnimationNames.OpenDoorIdle, 3, 4, 2, 64, 64, idleDelay);

        TextureAtlas.AddAnimation(AnimationNames.BatFly, 0, 0, 4, 40, 44, 75);

        TextureAtlas.AddAnimation(AnimationNames.FrogJumpSouth, 0, 0, 3, 32, 32, 80);
        TextureAtlas.AddAnimation(AnimationNames.FrogJumpWest, 1, 0, 3, 32, 32, 80);
        TextureAtlas.AddAnimation(AnimationNames.FrogJumpEast, 2, 0, 3, 32, 32, 80);
        TextureAtlas.AddAnimation(AnimationNames.FrogJumpNorth, 3, 0, 3, 32, 32, 80);

        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkSouth, 0, 0, 3, 32, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkWest, 1, 0, 3, 32, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkEast, 2, 0, 3, 32, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkNorth, 3, 0, 3, 32, 64, 80);
    }

    private void AddRegions()
    {
        // idle
        TextureAtlas.AddRegion(RegionNames.IdleNorth, 3, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IdleSouth, 7, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IdleEast, 1, 0, 64, 64);
        TextureAtlas.AddRegion(RegionNames.IdleWest, 5, 0, 64, 64);

        // tiles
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
;
        TextureAtlas.AddRegion(RegionNames.Bomb, 0, 0, 256, 256);
        TextureAtlas.AddRegion(RegionNames.TimedBomb, 0, 0, 256, 256);
        TextureAtlas.AddRegion(RegionNames.Key, 0, 0, 512, 512);

        // effects
        TextureAtlas.AddRegion(RegionNames.LaserBeam, 4, 2, 64, 64);
        TextureAtlas.AddRegion(RegionNames.Explosion, 2, 0, 105, 96);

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

    private void BindAllTextures()
    {
        TextureAtlas.AddTexture(TextureNames.PlayGameButton, FileNames.PlayGameButtonTexture);
        TextureAtlas.AddTexture(TextureNames.ExitGameButton, FileNames.ExitGameButtonTexture);
        TextureAtlas.AddTexture(TextureNames.LevelEditorButton, FileNames.LevelEditorButtonTexture);

        TextureAtlas.AddTexture(TextureNames.Player, FileNames.PlayerTexture);
        TextureAtlas.AddTexture(TextureNames.CreditsSprout, FileNames.CreditsSproutTexture);
        TextureAtlas.AddTexture(TextureNames.TileSprites, FileNames.TileTextures);
        TextureAtlas.AddTexture(TextureNames.ObjectSprites, FileNames.ObjectTextures);
        TextureAtlas.AddTexture(TextureNames.Wall, FileNames.WallTexture);
        TextureAtlas.AddTexture(TextureNames.Bomb, FileNames.BombTexture);
        TextureAtlas.AddTexture(TextureNames.Key, FileNames.KeyTexture);
        TextureAtlas.AddTexture(TextureNames.Explosion, FileNames.ExplosionTexture);

        TextureAtlas.AddTexture(TextureNames.Skeleton, FileNames.SkeletonTexture);
        TextureAtlas.AddTexture(TextureNames.Warlock, FileNames.WarlockTexture);
        TextureAtlas.AddTexture(TextureNames.RedLizard, FileNames.RedLizardTexture);
        TextureAtlas.AddTexture(TextureNames.BlueLizard, FileNames.BlueLizardTexture);
        TextureAtlas.AddTexture(TextureNames.Bat, FileNames.BatTexture);
        TextureAtlas.AddTexture(TextureNames.Frog, FileNames.FrogTexture);
        TextureAtlas.AddTexture(TextureNames.Zombie, FileNames.ZombieTexture);
        TextureAtlas.AddTexture(TextureNames.EffectSprites, FileNames.EffectTextures);
    }
    private void LoadAudio()
    {
        AudioManager.MapSound(SoundNames.Snap, content.Load<SoundEffect>(FileNames.SnapAudio), 1.0f);
        AudioManager.MapSong(SoundNames.Song, content.Load<Song>(FileNames.SongAudio), 0.2f);
        AudioManager.MapSound(SoundNames.Explosion, content.Load<SoundEffect>(FileNames.ExplosionAudio), 0.75f);
        AudioManager.MapSound(SoundNames.Pickup, content.Load<SoundEffect>(FileNames.PickupAudio), 0.75f);
        AudioManager.MapSound(SoundNames.Slash, content.Load<SoundEffect>(FileNames.SlashAudio), 0.75f);
        AudioManager.MapSound(SoundNames.MagicSparkle, content.Load<SoundEffect>(FileNames.MagicSparkleAudio), 0.75f);
        AudioManager.MapSound(SoundNames.LaserBeam, content.Load<SoundEffect>(FileNames.LaserBeamAudio), 0.5f);
        AudioManager.MapSound(SoundNames.WaterSplash, content.Load<SoundEffect>(FileNames.WaterSplashAudio), 0.5f);
        AudioManager.MapSound(SoundNames.LavaFizz, content.Load<SoundEffect>(FileNames.LavaFizzAudio), 0.75f);
        AudioManager.MapSound(SoundNames.StoneScrape, content.Load<SoundEffect>(FileNames.StoneScrapeAudio), 0.75f);
        AudioManager.MapSound(SoundNames.Death, content.Load<SoundEffect>(FileNames.DeathAudio), 0.5f);
    }
    private void AddUItexture()
    {
    }

    private void AddFont()
    {
        UIFontAtlas.MapFont(FontNames.DefaultFont, FileNames.DefaultFont);
        UIFontAtlas.MapFont(FontNames.DungeonFont, FileNames.DungeonFont);

    }

    private void LoadEffects()
    {
        ShaderManager.MapEffect(ShaderEffectNames.FogOfWar, content.Load<Effect>(FileNames.FogOfWarEffect));
    }
}