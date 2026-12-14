using Scripts.GameComponents;
using Microsoft.Xna.Framework.Graphics;
using Gum;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class LevelSelectionSceneController(SceneManager sceneManager, IAudioManager audioManager) : ISceneController
{
    public void Init()
    {
        GumService.Default.Root.Children.Clear();

        var buttonPanel = new Panel();
        buttonPanel.Dock(Dock.Bottom);
        buttonPanel.AddToRoot();

        var scrollViewer = new ScrollViewer();
        scrollViewer.AddToRoot();
        scrollViewer.X = 50;
        scrollViewer.Y = 50;
        scrollViewer.Width = 200;
        scrollViewer.Height = 200;
        scrollViewer.InnerPanel.StackSpacing = 2;

        for (int i = 0; i < 13; i++)
        {
            var button = new Button();
            scrollViewer.AddChild(button);
            button.Text = "Level " + (i + 1);
            var levelIndex = i;
            button.Click += (_, _) => GoToLevel(levelIndex);
        }

        var returnButton = ButtonCreator.MakeReturnToMenuButton(sceneManager, audioManager, Anchor.TopLeft, 10, 0, 200, 10);
        buttonPanel.AddChild(returnButton);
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
    }
}