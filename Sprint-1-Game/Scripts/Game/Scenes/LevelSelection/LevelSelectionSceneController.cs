using Scripts.GameComponents;
using Microsoft.Xna.Framework.Graphics;
using Gum;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class LevelSelectionSceneController(SceneManager sceneManager) : ISceneController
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
            var button = new Gum.Forms.Controls.Button();
            scrollViewer.AddChild(button);
            button.Text = "Level " + (i + 1);
            var levelIndex = i;
            button.Click += (_, _) => GoToLevel(levelIndex);
        }

        var returnButton = new Gum.Forms.Controls.Button();
        SetupButton(returnButton, Anchor.TopLeft, 10, 0, 200, 10, "Return", true);
        returnButton.Click += (_,_) =>
            sceneManager.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
        buttonPanel.AddChild(returnButton);
    }

    public void Update(int dtMs)
    {
        
    }

    public void Draw(SpriteBatch sb)
    {
        
    }

    private void SetupButton(Gum.Forms.Controls.Button button, Anchor anchor, int x, int y, int width, int height, string text, bool isEnabled)
    {
        button.Anchor(anchor);
        button.X = x;
        button.Y = y;
        button.Width = width;
        button.Height = height;
        button.Text = text;
        button.IsEnabled = isEnabled;
    }

    private void GoToLevel(int levelIndex)
    {
        sceneManager.GoToLevel(levelIndex);
    }
}