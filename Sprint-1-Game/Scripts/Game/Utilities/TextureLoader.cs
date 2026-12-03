using Scripts.GameComponents;
namespace Scripts.Game;

public class TextureLoader (ITextureAtlas textureAtlas)
{
    private ITextureAtlas TextureAtlas { get; } = textureAtlas;
    public void BindAllTextures()
    {
        TextureAtlas.AddTexture(TextureNames.Player, FileNames.PlayerTexture);
        TextureAtlas.AddTexture(TextureNames.CreditsSprout, FileNames.CreditsSproutTexture);
        TextureAtlas.AddTexture(TextureNames.TileSprites, FileNames.TileTextures);
        BindButtonTextures();
        BindObjectTextures();
        BindEnemyTextures();
        BindTittleSceneTextures();
    }
    private void BindObjectTextures()
    {
        TextureAtlas.AddTexture(TextureNames.ObjectSprites, FileNames.ObjectTextures);
        TextureAtlas.AddTexture(TextureNames.Wall, FileNames.WallTexture);
        TextureAtlas.AddTexture(TextureNames.Bomb, FileNames.BombTexture);
        TextureAtlas.AddTexture(TextureNames.Key, FileNames.KeyTexture);
        TextureAtlas.AddTexture(TextureNames.Explosion, FileNames.ExplosionTexture);
    }

    private void BindEnemyTextures()
    {
        TextureAtlas.AddTexture(TextureNames.Skeleton, FileNames.SkeletonTexture);
        TextureAtlas.AddTexture(TextureNames.Warlock, FileNames.WarlockTexture);
        TextureAtlas.AddTexture(TextureNames.RedLizard, FileNames.RedLizardTexture);
        TextureAtlas.AddTexture(TextureNames.BlueLizard, FileNames.BlueLizardTexture);
        TextureAtlas.AddTexture(TextureNames.Bat, FileNames.BatTexture);
        TextureAtlas.AddTexture(TextureNames.Frog, FileNames.FrogTexture);
        TextureAtlas.AddTexture(TextureNames.Zombie, FileNames.ZombieTexture);
        TextureAtlas.AddTexture(TextureNames.EffectSprites, FileNames.EffectTextures);
    }
    private void BindButtonTextures()
    {
        TextureAtlas.AddTexture(TextureNames.PlayGameButton, FileNames.PlayGameButtonTexture);
        TextureAtlas.AddTexture(TextureNames.ExitGameButton, FileNames.ExitGameButtonTexture);
        TextureAtlas.AddTexture(TextureNames.LevelEditorButton, FileNames.LevelEditorButtonTexture);
    }
    private void BindTittleSceneTextures()
    {
        TextureAtlas.AddTexture(TextureNames.GameTitle, FileNames.GameTitle);
        TextureAtlas.AddTexture(TextureNames.TitleSceneBackground, FileNames.TitleSceneBackground);
    }
}