using Scripts.GameComponents;
namespace Scripts.Game;

public class TextureLoader (ITextureAtlas textureAtlas)
{
    private ITextureAtlas TextureAtlas { get; } = textureAtlas;
    public void BindAllTextures()
    {
        TextureAtlas.AddTexture(TextureNames.Player, FileNames.PlayerTexture);
        TextureAtlas.AddTexture(TextureNames.TileSprites, FileNames.TileTextures);
        BindObjectTextures();
        BindEnemyTextures();
        BindTittleSceneTextures();
    }
    private void BindObjectTextures()
    {
        TextureAtlas.AddTexture(TextureNames.ObjectSprites, FileNames.ObjectTextures);
        TextureAtlas.AddTexture(TextureNames.Wall, FileNames.WallTexture);
    }

    private void BindEnemyTextures()
    {
        TextureAtlas.AddTexture(TextureNames.Skeleton, FileNames.SkeletonTexture);
        TextureAtlas.AddTexture(TextureNames.RedLizard, FileNames.RedLizardTexture);
        TextureAtlas.AddTexture(TextureNames.BlueLizard, FileNames.BlueLizardTexture);
        TextureAtlas.AddTexture(TextureNames.Bat, FileNames.BatTexture);
        TextureAtlas.AddTexture(TextureNames.Frog, FileNames.FrogTexture);
        TextureAtlas.AddTexture(TextureNames.Zombie, FileNames.ZombieTexture);
        TextureAtlas.AddTexture(TextureNames.EffectSprites, FileNames.EffectTextures);
        TextureAtlas.AddTexture(TextureNames.NpcSprites, FileNames.NpcTextures);
    }
    private void BindTittleSceneTextures()
    {
        TextureAtlas.AddTexture(TextureNames.GameTitle, FileNames.GameTitle);
        TextureAtlas.AddTexture(TextureNames.TitleSceneBackground, FileNames.TitleSceneBackground);
    }
}