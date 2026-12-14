using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum.Forms.Controls;
using Gum.Wireframe;
using System;

namespace Scripts.Game;

public class MainMenuSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private Point WindowSize = Point.Zero;
    private TitleSceneBackground TitleSceneBackground = new(textureAtlas);
    private Button PlayGameButton;
    private Button LevelEditorButton;
    private Button ExitGameButton;
    private Button CustomLevelSelectorButton;
    private Panel ButtonPanel;

    private int ButtonX = (ScreenWidth - ButtonWidth) / 2; 
    private int ButtonY = 300;
    private Panel GameLevelsPanel;
    private Panel CustomLevelsPanel;
    private Panel LevelEditorPanel;
    private Panel CreateNewLevelPanel;
    private Panel EditExistingLevelPanel;
    private static readonly int ScreenWidth = 1280;
    private static readonly int ScreenHeight = 720;
    private static readonly int ButtonWidth = 200;
    private static readonly int ButtonHeight = 10;
    private static readonly int ScrollWidth = 200;
    private static readonly int ScrollHeight = 300;
    private readonly int ScrollX = (ScreenWidth - ScrollWidth) / 2;
    private readonly int ScrollY = (ScreenHeight - ScrollHeight) / 2;


    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);

        ButtonX = (WindowSize.X - ButtonWidth)/2;
        
        TitleSceneBackground.init(WindowSize);
        UISetup();
    }

    public void Update(int dtMs)
    {
        
    }

    public void Draw(SpriteBatch sb)
    {
        TitleSceneBackground.Draw(sb);
    }

    private void UISetup()
    {
        ButtonPanelSetup();
        PlayGameSetup();
        PlayCustomLevelSetup();
        LevelEditorSetup();
    }

    private void ButtonPanelSetup()
    {
        ButtonPanel = GumHelper.MakePanel(Dock.Fill, 0, true);
        ButtonPanel.AddToRoot();

        PlayGameButton = GumHelper.MakeButton(Anchor.TopLeft, ButtonX, ButtonY, ButtonWidth, ButtonHeight, "Play Game", true);
        PlayGameButton.Click += (_, _) => HandleClicked(GameLevelsPanel);

        CustomLevelSelectorButton = GumHelper.MakeButton(Anchor.TopLeft, ButtonX, ButtonY + 50, ButtonWidth, ButtonHeight, "Play Custom Level", true);
        CustomLevelSelectorButton.Click += (_, _) => HandleClicked(CustomLevelsPanel);

        LevelEditorButton = GumHelper.MakeButton(Anchor.TopLeft, ButtonX, ButtonY + 100, ButtonWidth, ButtonHeight, "Level Editor", true);
        LevelEditorButton.Click += (_, _) => HandleClicked(LevelEditorPanel);

        ExitGameButton = GumHelper.MakeButton(Anchor.TopLeft, ButtonX, ButtonY + 150, ButtonWidth, ButtonHeight, "Exit", true);
        ExitGameButton.Click += (_, _) => sceneManager.ExitGame();

        ButtonPanel.AddChild(PlayGameButton);
        ButtonPanel.AddChild(CustomLevelSelectorButton);
        ButtonPanel.AddChild(LevelEditorButton);
        ButtonPanel.AddChild(ExitGameButton);
    }

    private void PlayGameSetup()
    {
        GameLevelsPanel = GumHelper.MakePanel(Dock.Fill, 0, false);
        GameLevelsPanel.AddToRoot();

        var levelsScroll = GumHelper.MakeScrollViewer(ScrollX, ScrollY, ScrollWidth, ScrollHeight, 2);
        GameLevelsPanel.AddChild(levelsScroll);
        GameLevelsPanel.AddChild(MakeReturnButton());

        // change to be number of levels in folder
        for (int i = 0; i < 13; i++)
        {
            var button = new Button();
            levelsScroll.AddChild(button);
            // change to levelname in custom levels folder
            button.Text = "Level " + (i + 1);
            var levelIndex = i;
            button.Click += (_, _) => GoToLevel(levelIndex);
        }
    }

    private void GoToLevel(int levelIndex)
    {
        //sceneManager.GoToLevel(levelIndex);
        audioManager.PlaySound(SoundNames.Snap);
    }

    private void PlayCustomLevelSetup()
    {
        CustomLevelsPanel = GumHelper.MakePanel(Dock.Fill, 0, false);
        CustomLevelsPanel.AddToRoot();

        var customScroll = GumHelper.MakeScrollViewer(ScrollX, ScrollY, ScrollWidth, ScrollHeight, 2);
        CustomLevelsPanel.AddChild(customScroll);
        CustomLevelsPanel.AddChild(MakeReturnButton());

        for (int i = 0; i < 5; i++)
        {
            var button = new Button();
            customScroll.AddChild(button);
            // change to levelName in custom levels folder
            button.Text = "Level " + (i + 1);
            var levelIndex = i;
            button.Click += (_, _) => GoToLevel(levelIndex);
        }
    }

    private void LevelEditorSetup()
    {
        LevelEditorPanel = GumHelper.MakePanel(Dock.Fill, 0, false);
        LevelEditorPanel.AddToRoot();

        var createNewLevelButton = GumHelper.MakeButton(Anchor.TopLeft, ButtonX, ButtonY, ButtonWidth, ButtonHeight, "Create New Level", true);
        createNewLevelButton.Click += (_, _) => HandleClicked(CreateNewLevelPanel);
        LevelEditorPanel.AddChild(createNewLevelButton);

        var editExistingLevelButton = GumHelper.MakeButton(Anchor.TopLeft, ButtonX, ButtonY + 50, ButtonWidth, ButtonHeight, "Edit Existing Level", true);
        editExistingLevelButton.Click += (_, _) => HandleClicked(EditExistingLevelPanel);
        LevelEditorPanel.AddChild(editExistingLevelButton);
        LevelEditorPanel.AddChild(MakeReturnButton());


        /*
        MAKE CREATE NEW LEVEL PANEL:
                text boxes for width, height
                scroll select for base tile
                submit button to go to level editor
        */

        CreateNewLevelPanel = GumHelper.MakePanel(Dock.Fill, 0, false);
        CreateNewLevelPanel.AddToRoot();

        /*
        MAKE EDIT EXISTING LEVEL PANEL:
                scroll to select custom level to edit
        */

        EditExistingLevelPanel = GumHelper.MakePanel(Dock.Fill, 0, false);

    }

    private Button MakeReturnButton()
    {
        var returnButton = GumHelper.MakeButton(Anchor.Bottom, 0, -100, 200, 10, "Return to Menu", true);
        returnButton.Click += HandleReturnClicked;

        return returnButton;
    }

    private void HandleReturnClicked(object sender, EventArgs e)
    {
        GameLevelsPanel.IsVisible = false;
        CustomLevelsPanel.IsVisible = false;
        LevelEditorPanel.IsVisible = false;
        CreateNewLevelPanel.IsVisible = false;
        EditExistingLevelPanel.IsVisible = false;
        ButtonPanel.IsVisible = true;
    }

    private void HandleClicked(Panel nextPanel)
    {
        ButtonPanel.IsVisible = false;
        nextPanel.IsVisible = true;
    }

    private void HandleButtonClicked(string sceneName)
    {
        sceneManager.SceneTransition.StartSceneTransition(sceneName);
        audioManager.PlaySound(SoundNames.Snap);
    }
}
