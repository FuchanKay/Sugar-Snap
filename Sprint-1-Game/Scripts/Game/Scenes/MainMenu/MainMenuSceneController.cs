using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class MainMenuSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, UIFontAtlas uIFontAtlas) : ISceneController
{
    private static Point WindowSize = new Point(1280,720);
    private readonly static int PlayGameButtonX = WindowSize.X/2-100, PlayGameButtonY = 300;
    private readonly static int LevelEditorButtonX = WindowSize.X/2-100, LevelEditorButtonY = 400;
    private readonly static int ExitGameButtonX = WindowSize.X/2-100, ExitGameButtonY = 500;
    private TitleSceneBackground TitleSceneBackground = new (textureAtlas, WindowSize);
    private Button PlayGameButton;
    private Button LevelEditorButton;
    private Button ExitGameButton;



    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        
        PlayGameButton = new PlayGameButton(sceneManager, audioManager, textureAtlas);
        PlayGameButton.Init(PlayGameButtonX, PlayGameButtonY, mouseInput, true);

        LevelEditorButton = new LevelEditorButton(sceneManager, textureAtlas);
        LevelEditorButton.Init(LevelEditorButtonX, LevelEditorButtonY, mouseInput, true);

        ExitGameButton = new ExitGameButton(sceneManager, textureAtlas);
        ExitGameButton.Init(ExitGameButtonX, ExitGameButtonY, mouseInput, true);

    }

    public void Update(int dtMs)
    {
        PlayGameButton.Update(dtMs);
        ExitGameButton.Update(dtMs);
        LevelEditorButton.Update(dtMs);
    }

    public void Draw(SpriteBatch sb)
    {

        TitleSceneBackground.Draw(sb);
        PlayGameButton.Draw(sb);
        ExitGameButton.Draw(sb);
        LevelEditorButton.Draw(sb);
    }
}
