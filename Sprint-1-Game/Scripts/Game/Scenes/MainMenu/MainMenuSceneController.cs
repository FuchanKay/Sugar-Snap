using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class MainMenuSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private Point WindowSize = Point.Zero;
    private TitleSceneBackground TitleSceneBackground = new(textureAtlas);
    private Button PlayGameButton;
    private Button LevelEditorButton;
    private Button ExitGameButton;
    private Button LevelSelectorButton;
    private Panel ButtonPanel;


    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        ButtonPanel = new Panel();
        ButtonPanel.Dock(Dock.Fill);
        ButtonPanel.AddToRoot();

        WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);
        
        TitleSceneBackground.init(WindowSize);
        AddButtons();
    }

    public void Update(int dtMs)
    {
        
    }

    public void Draw(SpriteBatch sb)
    {
        TitleSceneBackground.Draw(sb);
    }

    private void AddButtons()
    {
        var buttonX = WindowSize.X/2-100;
        var buttonY = 300;

        PlayGameButton = GumHelper.MakeButton(Anchor.TopLeft, buttonX, buttonY, 200, 10, "Play Game", true);
        PlayGameButton.Click += (_, _) => HandleButtonClicked(SceneNames.PuzzleLevel);

        LevelSelectorButton = GumHelper.MakeButton(Anchor.TopLeft, buttonX, buttonY + 50, 200, 10, "Select Level", true);
        LevelSelectorButton.Click += (_, _) => HandleButtonClicked(SceneNames.LevelSelection);

        // when level editor clicked, hide og buttons, display options panel
        // edit existing level, create new level, cancel/go back
        // edit existing level -> select level to edit -> go to level editor scene
        // create new level -> options panel: width, height, base tile
        LevelEditorButton = GumHelper.MakeButton(Anchor.TopLeft, buttonX, buttonY + 100, 200, 10, "Level Editor", true);
        LevelEditorButton.Click += (_, _) => HandleButtonClicked(SceneNames.LevelEditor);

        ExitGameButton = GumHelper.MakeButton(Anchor.TopLeft, buttonX, buttonY + 150, 200, 10, "Exit", true);
        ExitGameButton.Click += (_, _) => sceneManager.ExitGame();

        ButtonPanel.AddChild(PlayGameButton);
        ButtonPanel.AddChild(LevelSelectorButton);
        ButtonPanel.AddChild(LevelEditorButton);
        ButtonPanel.AddChild(ExitGameButton);
    }

    private void HandleButtonClicked(string sceneName)
    {
        sceneManager.SceneTransition.StartSceneTransition(sceneName);
        audioManager.PlaySound(SoundNames.Snap);
    }
}
