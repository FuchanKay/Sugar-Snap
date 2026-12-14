using Gum.Forms.Controls;
using Gum.Wireframe;
using Scripts.Game;

namespace Scripts.GameComponents;

public class ButtonCreator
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

    private static void HandleReturnToMenuClick(ISceneManager sm, IAudioManager am)
    {
        sm.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
        am.PlaySound(SoundNames.Snap);
    }
}