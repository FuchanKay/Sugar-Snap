using System.Net.Quic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class GameCreditsSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, UIFontAtlas uIFontAtlas, GameWindow window, GameClock gameClock) : ISceneController
{
    private readonly static int ExitGameButtonX = 200, ExitGameButtonY = 400;
    private Button ExitGameButton;
    private UIFont GameCompleteMessage = new(uIFontAtlas);
    private ISprite SproutHeart = new StaticSprite(textureAtlas);

    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        var windowSize = new Point(window.ClientBounds.Width, window.ClientBounds.Height);
        audioManager.PlaySong(SoundNames.Song);
        ExitGameButton = new ExitGameButton(sceneManager, textureAtlas);
        ExitGameButton.Init(ExitGameButtonX, ExitGameButtonY, mouseInput, true);
        CreditsTextInit(windowSize);
        SproutHeartInit(windowSize);
    }

    public void Update(int dtMs)
    {
        ExitGameButton.Update(dtMs);
        SproutHeart.Update(dtMs);
    }

    public void Draw(SpriteBatch sb)
    {
        ExitGameButton.Draw(sb);
        GameCompleteMessage.Draw(sb);
        SproutHeart.Draw(sb);
    }

    public void UpdateLayout(Point windowSize)
    {
        CreditsTextInit(windowSize);
        SproutHeartInit(windowSize);
    }

    private void CreditsTextInit(Point windowSize)
    {
        GameCompleteMessage.Init(FontNames.DungeonFont);
        GameCompleteMessage.Text = $"Thank you for playing!\nTotal Time Spend: {gameClock.ClockString}\n\nGame Created By:\nFuma\nMallory\nSadie\nYongan\nLucas";
        GameCompleteMessage.Pos = new Vector2((windowSize.X - GameCompleteMessage.Size.X) / 4f, (windowSize.Y - GameCompleteMessage.Size.Y)/4f);
        GameCompleteMessage.Color = Color.Gold;
        
    }

    private void SproutHeartInit(Point windowSize)
    {
        SproutHeart.Texture = textureAtlas.GetTexture(TextureNames.Player);
        SproutHeart.IdleName = RegionNames.Heart;
        SproutHeart.SetState(SproutHeart.IdleName);
        Vector2 sproutPosition = new((windowSize.X * (3f / 5f)), (windowSize.Y) / 2f);
        SproutHeart.CurrentPosition = sproutPosition;
        SproutHeart.SetTargetPosition(sproutPosition);
        SproutHeart.LayerDepth = 0.95f;
        SproutHeart.Scale = 5.0f;
    }
}
