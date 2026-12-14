using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class MainMenuSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private Point WindowSize = Point.Zero;
    private int PlayGameButtonX, PlayGameButtonY;
    private int LevelEditorButtonX, LevelEditorButtonY;
    private int ExitGameButtonX, ExitGameButtonY;
    private TitleSceneBackground TitleSceneBackground = new(textureAtlas);
    private GameComponents.Button PlayGameButton;
    private GameComponents.Button LevelEditorButton;
    private GameComponents.Button ExitGameButton;
    private Gum.Forms.Controls.Button LevelSelectorButton;
    private Panel ButtonPanel;


    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        ButtonPanel = new Panel();
        ButtonPanel.Dock(Dock.Fill);
        ButtonPanel.AddToRoot();

        WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);
        
        TitleSceneBackground.init(WindowSize);

        PlayGameButtonX = WindowSize.X/2-100;
        PlayGameButtonY = 300;
        LevelEditorButtonX = WindowSize.X/2-100; 
        LevelEditorButtonY = 400;
        ExitGameButtonX = WindowSize.X/2-100; 
        ExitGameButtonY = 500;

        LevelSelectorButton = new Gum.Forms.Controls.Button();
        SetupButton(LevelSelectorButton, Anchor.TopLeft, WindowSize.X/2-100, 600, 200, 10, "Level Selector", true);
        LevelSelectorButton.Click += (_, _) =>
            sceneManager.SwapScene(SceneNames.LevelSelection);
        ButtonPanel.AddChild(LevelSelectorButton);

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

    private void SetupButton(Gum.Forms.Controls.Button button, Anchor anchor, int x, int y, int width, int height, string text, bool isEnabled)
    {
        button.Anchor(anchor);
        button.X = x;
        button.Y = y;
        button.Width = width;
        button.Height = height;
        button.Text = text;
        button.IsEnabled = isEnabled;
    }
}
