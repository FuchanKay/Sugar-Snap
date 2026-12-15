using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum.Forms.Controls;
using Gum.Wireframe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Gum.ExtensionMethods;

namespace Scripts.Game;

public class MainMenuSceneController(SceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private Point WindowSize = Point.Zero;
    private TitleSceneBackground TitleSceneBackground = new(textureAtlas);


    public void Init()
    {
        audioManager.StopSongs();
        Gum.GumService.Default.Root.Children.Clear();
        WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);
        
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

    private Button PlayGameButton;
    private Button LevelEditorButton;
    private Button ExitGameButton;
    private Button CustomLevelSelectorButton;
    private Panel ButtonPanel;

    private Panel GameLevelsPanel;
    private Panel CustomLevelsPanel;
    private Panel LevelEditorPanel;
    private static readonly int ScreenWidth = 1280;
    private static readonly int ScreenHeight = 720;
    private static readonly int ButtonWidth = 200;
    private static readonly int ButtonHeight = 10;
    private static readonly int ScrollWidth = 200;
    private static readonly int ScrollHeight = 300;
    private readonly int ScrollX = (ScreenWidth - ScrollWidth) / 2;
    private readonly int ScrollY = (ScreenHeight - ScrollHeight) / 2;

    private void ButtonPanelSetup()
    {
        ButtonPanel = GumHelper.MakeStackPanel(Dock.FillHorizontally, 300, 50, true, Orientation.Vertical);
        ButtonPanel.AddToRoot();

        PlayGameButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Play Game", true);
        PlayGameButton.Click += (_, _) => HandleNavigationClicked(ButtonPanel, GameLevelsPanel);

        CustomLevelSelectorButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Play Custom Level", true);
        CustomLevelSelectorButton.Click += (_, _) => HandleNavigationClicked(ButtonPanel, CustomLevelsPanel);

        LevelEditorButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Level Editor", true);
        LevelEditorButton.Click += (_, _) =>  {
            HandleNavigationClicked(ButtonPanel, LevelEditorPanel);
            ShowRightEditorPanel(CreateNewLevelPanel);
        };

        ExitGameButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Exit", true);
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

        foreach (var path in FileNames.LevelFileNames)
        {
            var button = new Button();
            levelsScroll.AddChild(button);

            var name = Path.GetFileName(path).Replace(".csv", "");
            button.Text = name;
            button.Click += (_, _) => {
                sceneManager.GoToGameLevel(FileNames.LevelFileNames.IndexOf(path));
                audioManager.PlaySound(SoundNames.Snap);
            };
        }
    }

    private void PlayCustomLevelSetup()
    {
        CustomLevelsPanel = GumHelper.MakePanel(Dock.Fill, 0, false);
        CustomLevelsPanel.AddToRoot();

        var customScroll = GumHelper.MakeScrollViewer(ScrollX, ScrollY, ScrollWidth, ScrollHeight, 2);
        CustomLevelsPanel.AddChild(customScroll);
        CustomLevelsPanel.AddChild(MakeReturnButton());

        foreach (var path in FileNames.CustomLevelFileNames) {
            var button = new Button();
            customScroll.AddChild(button);

            var name = Path.GetFileName(path).Replace(".csv", "");
            button.Text = name;
            button.Click += (_, _) => {
                sceneManager.PlayCustomLevel(FileNames.CustomLevelFileNames.IndexOf(path));
                audioManager.PlaySound(SoundNames.Snap);
            };
        }
    }

    private Panel LeftEditorPanel;
    private Panel RightEditorPanel;
    private Panel CreateNewLevelPanel;
    private Panel EditExistingLevelPanel;

    private void LevelEditorSetup()
    {
        LevelEditorPanel = GumHelper.MakePanel(Dock.Fill, 0, false);
        LevelEditorPanel.AddToRoot();

        LeftEditorPanel = GumHelper.MakePanel(Dock.Left, 0, true);
        LeftEditorPanel.Width = ScreenWidth / 2;
        RightEditorPanel = GumHelper.MakePanel(Dock.Right, 0, true);
        RightEditorPanel.Width = ScreenWidth / 2;

        LevelEditorPanel.AddChild(LeftEditorPanel);
        LevelEditorPanel.AddChild(RightEditorPanel);

        AddLeftPanelContent();

        CreateNewLevelSetup();
        EditExistingLevelSetup();
    }

    private void AddLeftPanelContent()
    {
        var leftStackPanel = GumHelper.MakeStackPanel(Dock.SizeToChildren, 0, 50, true, Orientation.Vertical);
        leftStackPanel.Anchor(Anchor.Center);
        LeftEditorPanel.AddChild(leftStackPanel);

        var createNewLevelButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Create New Level", true);
        createNewLevelButton.Click += (_, _) => ShowRightEditorPanel(CreateNewLevelPanel);

        var editExistingLevelButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Edit Existing Level", true);
        editExistingLevelButton.Click += (_, _) => ShowRightEditorPanel(EditExistingLevelPanel);

        var returnButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Return to Menu", true);
        returnButton.Click += HandleReturnClicked;

        leftStackPanel.AddChild(createNewLevelButton);
        leftStackPanel.AddChild(editExistingLevelButton);
        leftStackPanel.AddChild(returnButton);
    }

    private TextBox WidthBox;
    private TextBox HeightBox;
    private readonly List<RadioButton> TileOptions = [];
    private Label ErrorLabel;
    private void CreateNewLevelSetup()
    {
        CreateNewLevelPanel = GumHelper.MakeStackPanel(Dock.SizeToChildren, 0, 10, false, Orientation.Vertical);
        CreateNewLevelPanel.Anchor(Anchor.Center);
        RightEditorPanel.AddChild(CreateNewLevelPanel);

        CreateNewLevelPanel.Visual.WidthUnits = Gum.DataTypes.DimensionUnitType.Absolute;
        CreateNewLevelPanel.Visual.Width = 300;
        CreateNewLevelPanel.Visual.HeightUnits = Gum.DataTypes.DimensionUnitType.Absolute;
        CreateNewLevelPanel.Visual.Height = 500;

        var widthLabel = GumHelper.MakeLabel(Anchor.Top, "Enter level width: ", 0, 0);
        var heightLabel = GumHelper.MakeLabel(Anchor.Top, "Enter level height: ", 0, 0);
        var tileSelectLabel = GumHelper.MakeLabel(Anchor.Top, "Select a fill tile: ", 0, 0);
        WidthBox = GumHelper.MakeIntOnlyTextBox(Anchor.Top, 0, 0, 200, 2, "0", false);
        HeightBox = GumHelper.MakeIntOnlyTextBox(Anchor.Top, 0, 0, 200, 2, "0", false);
        var scrollViewer = GumHelper.MakeScrollViewer(0, 0, ScrollWidth, ScrollWidth, 2);
        scrollViewer.Anchor(Anchor.Top);

        string[] tiles = ["Dirt", "Grass", "Brick", "MossyBrick", "VineSeed", "PumpkinSeed", "Pit", "Lava",
                "Water", "Ice", "Bug", "CCBug", "PitBoulder", "WaterBoulder", "PitPumpkin", "WaterPumpkin", "VineStart", "Vine"];
        foreach (var tile in tiles)
        {
            var button = new RadioButton() { Text = tile, Width = ScrollWidth };
            scrollViewer.AddChild(button);
            TileOptions.Add(button);
        }

        var submitButton = GumHelper.MakeButton(Anchor.Top, 0, 0, ButtonWidth, ButtonHeight, "Submit", true);
        submitButton.Click += (_, _) => HandleCreateNewLevelSubmit();
        ErrorLabel = GumHelper.MakeLabel(Anchor.Top, "Click Submit when selections made ", 0, 0);
        ErrorLabel.Visual.Width = 50;

        CreateNewLevelPanel.AddChild(widthLabel);
        CreateNewLevelPanel.AddChild(WidthBox);
        CreateNewLevelPanel.AddChild(heightLabel);
        CreateNewLevelPanel.AddChild(HeightBox);
        CreateNewLevelPanel.AddChild(tileSelectLabel);
        CreateNewLevelPanel.AddChild(scrollViewer);
        CreateNewLevelPanel.AddChild(submitButton);
        CreateNewLevelPanel.AddChild(ErrorLabel);
    }

    private void EditExistingLevelSetup()
    {
        EditExistingLevelPanel = GumHelper.MakeStackPanel(Dock.SizeToChildren, 0, 10, false, Orientation.Vertical);
        EditExistingLevelPanel.Anchor(Anchor.Center);
        RightEditorPanel.AddChild(EditExistingLevelPanel);

        var levelSelectLabel = GumHelper.MakeLabel(Anchor.Top, "Select a level to edit: ", 0, 0);
        var scrollViewer = GumHelper.MakeScrollViewer(0, 0, ScrollWidth, ScrollWidth, 2);
        scrollViewer.Anchor(Anchor.Top);

        foreach (var path in FileNames.CustomLevelFileNames) {
            var button = new Button();
            scrollViewer.AddChild(button);

            var name = Path.GetFileName(path).Replace(".csv", "");
            button.Text = name;
            button.Click += (_, _) => {
                sceneManager.EditLevel(FileNames.CustomLevelFileNames.IndexOf(path));
                audioManager.PlaySound(SoundNames.Snap);
            };
        }

        EditExistingLevelPanel.AddChild(levelSelectLabel);
        EditExistingLevelPanel.AddChild(scrollViewer);
    }

    private void ShowRightEditorPanel(Panel panelToShow)
    {
        CreateNewLevelPanel.IsVisible = false;
        EditExistingLevelPanel.IsVisible = false;
        panelToShow.IsVisible = true;
        audioManager.PlaySound(SoundNames.Pickup);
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
        ButtonPanel.IsVisible = true;
        audioManager.PlaySound(SoundNames.Pickup);
    }

    private void HandleNavigationClicked(Panel prevPanel, Panel nextPanel)
    {
        prevPanel.IsVisible = false;
        nextPanel.IsVisible = true;
        audioManager.PlaySound(SoundNames.Pickup);
    }

    private void HandleCreateNewLevelSubmit()
    {
        var max = 30;
        var min = 3;
        var strWidth = WidthBox.Text;
        var strHeight = HeightBox.Text;

        var selectedTile = TileOptions.FirstOrDefault(r => r.IsChecked == true);
        var chosenTile = selectedTile?.Text ?? "None";

        if(!int.TryParse(strWidth, out var width) || !int.TryParse(strHeight, out var height))
        {
            ErrorLabel.Text = "Failed to parse width or height";
            WidthBox.Text = "";
            HeightBox.Text = "";
            return;
        }

        if(width > max || width < min || height < min || height > max)
        {
            ErrorLabel.Text = "Width and height must be at least 3 and at most 30";
            WidthBox.Text = "";
            HeightBox.Text = "";
            return;
        }

        if(chosenTile == "None")
        {
            ErrorLabel.Text = "Must select a base tile";
            return;
        }

        TileOptions.Clear();
        sceneManager.EditLevel(width, height, chosenTile);
        audioManager.PlaySound(SoundNames.Snap);
    }
}
