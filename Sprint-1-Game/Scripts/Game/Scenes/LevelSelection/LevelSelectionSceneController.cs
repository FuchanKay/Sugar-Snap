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

        var buttonPanel = GumHelper.MakePanel(Dock.Fill, 0, true);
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

        GameLevelsPanel = GumHelper.MakePanel(Dock.FillHorizontally, LevelsPanelY, true);
        GameLevelsPanel.AddToRoot();

        var levelsScroll = GumHelper.MakeScrollViewer(ScrollX, ScrollY, ScrollWidth, ScrollHeight, 2);
        GameLevelsPanel.AddChild(levelsScroll);

        for (int i = 0; i < 13; i++)
        {
            var button = new Button();
            levelsScroll.AddChild(button);
            // change to levelname in custom levels folder
            button.Text = "Level " + (i + 1);
            var levelIndex = i;
            button.Click += (_, _) => GoToLevel(levelIndex);
        }

        CustomLevelsPanel = GumHelper.MakePanel(Dock.FillHorizontally, LevelsPanelY, false);
        CustomLevelsPanel.AddToRoot();

        var customScroll = GumHelper.MakeScrollViewer(ScrollX, ScrollY, ScrollWidth, ScrollHeight, 2);
        CustomLevelsPanel.AddChild(customScroll);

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