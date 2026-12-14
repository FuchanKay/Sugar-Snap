using Gum.Forms.Controls;
using Gum.Wireframe;
using Scripts.Game;

namespace Scripts.GameComponents;

public class GumHelper
{

    public static Button MakeButton(Anchor anchor, int x, int y, int width, int height, string text, bool isEnabled)
    {
        var button = new Button();
        button.Anchor(anchor);
        button.X = x;
        button.Y = y;
        button.Width = width;
        button.Height = height;
        button.Text = text;
        button.IsEnabled = isEnabled;

        return button;
    }

    public static Button MakeReturnToMenuButton(ISceneManager sm, IAudioManager am, Anchor anchor, int x, int y, int width, int height)
    {
        var button = MakeButton(anchor, x, y, width, height, "Return to Main Menu", true);
        button.Click += (_, _) => HandleReturnToMenuClick(sm, am);

        return button;
    }

    public static ScrollViewer MakeScrollViewer(int x, int y, int width, int height, int spacing)
    {
        var scrollViewer = new ScrollViewer
        {
            X = x,
            Y = y,
            Width = width,
            Height = height
        };
        scrollViewer.InnerPanel.StackSpacing = spacing;

        return scrollViewer;
    }

    public static Panel MakePanel(Dock dock, int yLevel, bool isVisible)
    {
        var panel = new Panel();
        panel.Dock(dock);
        panel.IsVisible = isVisible;
        panel.Y = yLevel;

        return panel;
    }

    private static void HandleReturnToMenuClick(ISceneManager sm, IAudioManager am)
    {
        sm.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
        am.PlaySound(SoundNames.Snap);
    }
}