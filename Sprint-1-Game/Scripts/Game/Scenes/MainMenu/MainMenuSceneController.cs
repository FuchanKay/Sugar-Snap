using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class MainMenuSceneController(ISceneManager sceneManager, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private TitleSceneBackground TitleSceneBackground = new(textureAtlas);
    private Button PlayGameButton;
    private Button LevelEditorButton;
    private Button ExitGameButton;



    public void Init()
    {
        Gum.GumService.Default.Root.Children.Clear();
        var WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);

        PlayGameButton = new PlayGameButton(sceneManager, audioManager, textureAtlas);
        LevelEditorButton = new LevelEditorButton(sceneManager, textureAtlas);
        ExitGameButton = new ExitGameButton(sceneManager, textureAtlas);

        UpdateLayout(WindowSize);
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

    public void UpdateLayout(Point windowSize)
    {
        TitleSceneBackground.init(windowSize);

        PlayGameButton.Init(windowSize.X / 2 - 100, 300, mouseInput, true);
        LevelEditorButton.Init(windowSize.X / 2 - 100, 400, mouseInput, true);
        ExitGameButton.Init(windowSize.X / 2 - 100, 500, mouseInput, true);
    }
}
