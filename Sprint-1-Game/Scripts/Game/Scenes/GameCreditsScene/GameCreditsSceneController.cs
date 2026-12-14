using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class GameCreditsSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, UIFontAtlas uIFontAtlas, GameWindow window, GameClock gameClock) : ISceneController
{
    private readonly static int MenuReturnButtonX = 200, MenuReturnButtonY = 400;
    private Button MenuReturnButton;
    private UIFont GameCompleteMessage = new(uIFontAtlas);
    private ISprite SproutHeart = new StaticSprite(textureAtlas);

    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        audioManager.PlaySong(SoundNames.Song);

        var buttonPanel = new Panel();
        buttonPanel.Dock(Dock.Fill);
        buttonPanel.AddToRoot();
        MenuReturnButton = ButtonCreator.MakeButton(Anchor.TopLeft, MenuReturnButtonX, MenuReturnButtonY, 200, 10, "Return to Main Menu", true);
        MenuReturnButton.Click += (_, _) => sceneManager.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
        buttonPanel.AddChild(MenuReturnButton);


        CreditsTextInit();
        SproutHeartInit();
    }

    public void Update(int dtMs)
    {
        SproutHeart.Update(dtMs);
    }

    public void Draw(SpriteBatch sb)
    {
        GameCompleteMessage.Draw(sb);
        SproutHeart.Draw(sb);
    }

    private void CreditsTextInit()
    {
        GameCompleteMessage.Init(FontNames.DungeonFont);
        GameCompleteMessage.Text = $"Thank you for playing!\nTotal Time Spend: {gameClock.ClockString}\n\nGame Created By:\nFuma\nMallory\nSadie\nYongan\nLucas";
        GameCompleteMessage.Pos = new Vector2((window.ClientBounds.Width - GameCompleteMessage.Size.X) / 4f, (window.ClientBounds.Height - GameCompleteMessage.Size.Y)/4f);
        GameCompleteMessage.Color = Color.Gold;
        
    }

    private void SproutHeartInit()
    {
        SproutHeart.Texture = textureAtlas.GetTexture(TextureNames.Player);
        SproutHeart.IdleName = RegionNames.Heart;
        SproutHeart.SetState(SproutHeart.IdleName);
        Vector2 sproutPosition = new((window.ClientBounds.Width * (3f / 5f)), (window.ClientBounds.Height) / 2f);
        SproutHeart.CurrentPosition = sproutPosition;
        SproutHeart.SetTargetPosition(sproutPosition);
        SproutHeart.LayerDepth = 0.95f;
        SproutHeart.Scale = 5.0f;
    }
}
