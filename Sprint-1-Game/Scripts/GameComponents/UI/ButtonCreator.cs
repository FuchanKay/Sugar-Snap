using Gum.Forms.Controls;
using Gum.Wireframe;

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
}