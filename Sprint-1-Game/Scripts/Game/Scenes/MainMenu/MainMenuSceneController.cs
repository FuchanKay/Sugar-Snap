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
    private MainMenuUI MainMenuUI = new(sceneManager, audioManager);

    public void Init()
    {
        audioManager.StopSongs();
        Gum.GumService.Default.Root.Children.Clear();
        WindowSize = new Point(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);
        
        TitleSceneBackground.init(WindowSize);
        MainMenuUI.Init(gameWindow.ClientBounds.Width, gameWindow.ClientBounds.Height);
    }

    public void Update(int dtMs)
    {
        
    }

    public void Draw(SpriteBatch sb)
    {
        TitleSceneBackground.Draw(sb);
    }
}
