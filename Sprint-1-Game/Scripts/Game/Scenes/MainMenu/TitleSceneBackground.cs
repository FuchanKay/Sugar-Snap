using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.Game;
using Scripts.GameComponents;

public class TitleSceneBackground(ITextureAtlas textureAtlas) 
{
    private Texture2D GameTitleTexture => textureAtlas.GetTexture(TextureNames.GameTitle);
    private Texture2D TitleSceneBackgroundTexture => textureAtlas.GetTexture(TextureNames.TitleSceneBackground);
    private Point WindowSize = Point.Zero;
    public void init(Point windowSize)
    {
        WindowSize = windowSize;
    }
    private Rectangle WholeTexure(Texture2D texture2D)
    {
        return new Rectangle(0, 0, texture2D.Width, texture2D.Height);
    }
    private Vector2 CenterOrign(Texture2D texture2D)
    {
        return new Vector2(texture2D.Width/2f, texture2D.Height/2f);
    }
    public void Draw(SpriteBatch sb)
    {
        sb.Draw(
            TitleSceneBackgroundTexture, 
            Vector2.Zero, 
            WholeTexure(TitleSceneBackgroundTexture),  
            Color.White, 
            0f, 
            Vector2.Zero, 
            0.8f, 
            SpriteEffects.None, 
            0f
            );
        sb.Draw(
            GameTitleTexture, 
            new Vector2(WindowSize.X/2, 100), 
            WholeTexure(GameTitleTexture), 
            Color.White, 0f, 
            CenterOrign( GameTitleTexture), 
            0.4f, 
            SpriteEffects.None, 
            0.1f
            );
    }

}