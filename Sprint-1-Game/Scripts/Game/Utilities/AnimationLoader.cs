using Scripts.GameComponents;
namespace Scripts.Game;
public class AnimationLoader (ITextureAtlas textureAtlas)
{
    private ITextureAtlas TextureAtlas { get; } = textureAtlas;
    private int idleDelay = 500;
    private int walkDelay = 50;
    private int rotateFrames = 2;
    private int rotateDelay = 200; 
    private int pushFrames = 4;
    private int tileIdleDelay = 600;
    public void AddAnimations()
    {
        AddPlayerAnimations();
        AddTileAnimations();
        AddObjectAnimations();
        AddEffectAnimations();
        AddEnemyAnimations();
    }

    private void AddPlayerAnimations()
    {
        // player idle states
        TextureAtlas.AddAnimation(AnimationNames.IdleSouth, 2, 6, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.IdleEast, 3, 6, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.IdleNorth, 4, 6, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.IdleWest, 5, 6, 2, 64, 64, idleDelay);

        // walk
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkNorth, 4, 0, 6, 64, 64, walkDelay);
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkSouth, 5, 0, 6, 64, 64, walkDelay);
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkEast, 2, 0, 6, 64, 64, walkDelay);
        TextureAtlas.AddAnimation(AnimationNames.PlayerWalkWest, 3, 0, 6, 64, 64, walkDelay);

        // snap
        TextureAtlas.AddAnimation(AnimationNames.PlayerSnap, 8, 0, 6, 64, 64);

        // rotate counterclockwise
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
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushNorth, 7, 4, pushFrames, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushSouth, 7, 0, pushFrames, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushEast, 6, 0, pushFrames, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.PlayerPushWest, 6, 4, pushFrames, 64, 64);
    }

    private void AddTileAnimations()
    {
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
    }

    private void AddObjectAnimations()
    {
        // pumpkin
        TextureAtlas.AddAnimation(AnimationNames.PumpkinGrowth, 1, 0, 6, 64, 64, 125);

        // door
        TextureAtlas.AddAnimation(AnimationNames.DoorOpening, 3, 1, 4, 64, 64, 150);
        TextureAtlas.AddAnimation(AnimationNames.OpenDoorIdle, 3, 4, 2, 64, 64, idleDelay);

        TextureAtlas.AddAnimation(AnimationNames.BombFizzle, 4, 1, 3, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.KeyIdle, 4, 4, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.FireflyIdle, 1, 0, 4, 64, 64, rotateDelay);
    }

    private void AddEffectAnimations()
    {
        TextureAtlas.AddAnimation(AnimationNames.WaterSplash, 0, 0, 6, 64, 64);
        TextureAtlas.AddAnimation(AnimationNames.LavaSplash, 1, 0, 6, 64, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.Slash, 2, 0, 6, 64, 64, 30);
        TextureAtlas.AddAnimation(AnimationNames.Explosion, 3, 0, 5, 64, 64);
    }

    private void AddEnemyAnimations()
    {
        TextureAtlas.AddAnimation(AnimationNames.BatFly, 0, 0, 4, 40, 44, 75);

        TextureAtlas.AddAnimation(AnimationNames.FrogJumpSouth, 0, 0, 3, 32, 32, 80);
        TextureAtlas.AddAnimation(AnimationNames.FrogJumpWest, 1, 0, 3, 32, 32, 80);
        TextureAtlas.AddAnimation(AnimationNames.FrogJumpEast, 2, 0, 3, 32, 32, 80);
        TextureAtlas.AddAnimation(AnimationNames.FrogJumpNorth, 3, 0, 3, 32, 32, 80);

        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkSouth, 0, 0, 3, 32, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkWest, 1, 0, 3, 32, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkEast, 2, 0, 3, 32, 64, 80);
        TextureAtlas.AddAnimation(AnimationNames.ZombieWalkNorth, 3, 0, 3, 32, 64, 80);

        TextureAtlas.AddAnimation(AnimationNames.WarlockIdle, 0, 0, 2, 64, 64, idleDelay);
        TextureAtlas.AddAnimation(AnimationNames.WandRaise, 0, 1, 5, 64, 64, 120);
    }
}