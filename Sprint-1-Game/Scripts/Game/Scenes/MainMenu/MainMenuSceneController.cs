using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class MainMenuSceneController(SceneManager sceneManager, IInputManager buttonInput, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, GameWindow gameWindow) : ISceneController
{
    private Point WindowSize = Point.Zero;
    private readonly TitleSceneBackground TitleSceneBackground = new(textureAtlas);
    private readonly MainMenuUI MainMenuUI = new(sceneManager, audioManager);
    private int AFKTime = 0;
    private const int TutorialThreshold = 10000;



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
        
        if(sceneManager.SceneTransition.IsActive) return;
        AFKTime += dtMs;
        if(mouseInput.IsAnyPressed() || buttonInput.IsAnyPressed()) AFKTime = 0;

        if(AFKTime >= TutorialThreshold)
        {
            AFKTime = 0;
            sceneManager.SceneTransition.StartSceneTransition(SceneNames.Tutorial);
        }
    }

    public void Draw(SpriteBatch sb)
    {
        TitleSceneBackground.Draw(sb);
    }
}
