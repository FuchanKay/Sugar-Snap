using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class MainMenuSceneController(ISceneManager sceneManager, IInputManager buttonInput, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private Point WindowSize = Point.Zero;
    private int PlayGameButtonX, PlayGameButtonY;
    private int LevelEditorButtonX, LevelEditorButtonY;
    private int ExitGameButtonX, ExitGameButtonY;
    private TitleSceneBackground TitleSceneBackground = new(textureAtlas);
    private Button PlayGameButton;
    private Button LevelEditorButton;
    private Button ExitGameButton;
    private int AFKTime = 0;
    private const int TutorialThreshold = 10000;



    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);
        
        TitleSceneBackground.init(WindowSize);

        PlayGameButtonX = WindowSize.X/2-100;
        PlayGameButtonY = 300;
        LevelEditorButtonX = WindowSize.X/2-100; 
        LevelEditorButtonY = 400;
        ExitGameButtonX = WindowSize.X/2-100; 
        ExitGameButtonY = 500;

        PlayGameButton = new PlayGameButton(sceneManager, audioManager, textureAtlas);
        PlayGameButton.Init(PlayGameButtonX, PlayGameButtonY, mouseInput, true);

        LevelEditorButton = new LevelEditorButton(sceneManager, textureAtlas);
        LevelEditorButton.Init(LevelEditorButtonX, LevelEditorButtonY, mouseInput, true);

        ExitGameButton = new ExitGameButton(sceneManager, textureAtlas);
        ExitGameButton.Init(ExitGameButtonX, ExitGameButtonY, mouseInput, true);

    }

    public void Update(int dtMs)
    {
        if(sceneManager.SceneTransition.IsActive) return;
        AFKTime += dtMs;
        if(mouseInput.IsAnyPressed() || buttonInput.IsAnyPressed()) AFKTime = 0;

        if(AFKTime >= TutorialThreshold)
        {
            AFKTime = 0;
            sceneManager.SceneTransition.StartSceneTransition(SceneNames.Tutorial);
        }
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
