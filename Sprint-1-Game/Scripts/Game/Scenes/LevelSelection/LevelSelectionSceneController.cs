using Scripts.GameComponents;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Gum;
using Gum.Forms.Controls;
using Gum.Wireframe;
using System;
using Gum.Forms;

namespace Scripts.Game;

public class LevelSelectionSceneController(SceneManager sceneManager, IAudioManager audioManager) : ISceneController
{
    private Panel GameLevelsPanel;
    private Panel CustomLevelsPanel;
    private static readonly int ScreenWidth = 1280;
    private static readonly int ScreenHeight = 720;
    private static readonly int ScrollWidth = 200;
    private static readonly int ScrollHeight = 300;
    private readonly int ScrollX = (ScreenWidth - ScrollWidth) / 2;
    private readonly int ScrollY = 0;
    private int LevelsPanelY = 200;
    public void Init()
    {
        GumService.Default.Root.Children.Clear();

        var buttonPanel = new Panel();
        buttonPanel.Dock(Dock.Fill);
        buttonPanel.AddToRoot();

        var gameLevelsButton = GumHelper.MakeButton(Anchor.Top, -200, 100, 200, 10, "Game Levels", true);
        gameLevelsButton.Click += HandleGameLevelsClicked;

        var customLevelsButton = GumHelper.MakeButton(Anchor.Top, 200, 100, 200, 10, "Custom Levels", true);
        customLevelsButton.Click += HandleCustomLevelsClicked;

        var returnButton = GumHelper.MakeReturnToMenuButton(sceneManager, audioManager, Anchor.BottomRight, -150, -50, 200, 15);

        buttonPanel.AddChild(gameLevelsButton);
        buttonPanel.AddChild(customLevelsButton);
        buttonPanel.AddChild(returnButton);

        // scroll for dev levels and custom levels
        // when button clicked for dev levels, display dev level scrollable, otherwise display custom levels scrollable

        GameLevelsPanel = new Panel();
        GameLevelsPanel.Dock(Dock.FillHorizontally);
        GameLevelsPanel.AddToRoot();
        GameLevelsPanel.IsVisible = true;
        GameLevelsPanel.Y = LevelsPanelY;

        var levelsScroll = new ScrollViewer();
        GameLevelsPanel.AddChild(levelsScroll);
        levelsScroll.X = ScrollX;
        levelsScroll.Y = ScrollY;
        levelsScroll.Width = ScrollWidth;
        levelsScroll.Height = ScrollHeight;
        levelsScroll.InnerPanel.StackSpacing = 2;

        for (int i = 0; i < 13; i++)
        {
            var button = new Button();
            levelsScroll.AddChild(button);
            // change to levelname in custom levels folder
            button.Text = "Level " + (i + 1);
            var levelIndex = i;
            button.Click += (_, _) => GoToLevel(levelIndex);
        }

        CustomLevelsPanel = new Panel();
        CustomLevelsPanel.Dock(Dock.FillHorizontally);
        CustomLevelsPanel.AddToRoot();
        CustomLevelsPanel.IsVisible = false;
        CustomLevelsPanel.Y = LevelsPanelY;

        var customScroll = new ScrollViewer();
        CustomLevelsPanel.AddChild(customScroll);
        customScroll.X = ScrollX;
        customScroll.Y = ScrollY;
        customScroll.Width = ScrollWidth;
        customScroll.Height = ScrollHeight;
        customScroll.InnerPanel.StackSpacing = 2;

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

    public void Update(int dtMs)
    {
        
    }

    public void Draw(SpriteBatch sb)
    {
        
    }

    private void GoToLevel(int levelIndex)
    {
        sceneManager.GoToLevel(levelIndex);
        audioManager.PlaySound(SoundNames.Snap);
    }

    private void HandleGameLevelsClicked(object sender, EventArgs e)
    {
        GameLevelsPanel.IsVisible = true;
        CustomLevelsPanel.IsVisible = false;
        audioManager.PlaySound(SoundNames.Pickup);
    }

    private void HandleCustomLevelsClicked(object sender, EventArgs e)
    {
        GameLevelsPanel.IsVisible = false;
        CustomLevelsPanel.IsVisible = true;
        audioManager.PlaySound(SoundNames.Pickup);
    }
}