using Gum.Forms.Controls;
using Gum.Forms.DefaultVisuals.V3;
using Gum.Wireframe;
using Scripts.Game;
using System.Linq;
using Microsoft.Xna.Framework;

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

    public static Panel MakeStackPanel(Dock dock, int yLevel, int spacing, bool isVisible, Orientation orientation)
    {
        var panel = new StackPanel();
        panel.Dock(dock);
        panel.Y = yLevel;
        panel.Spacing = spacing;
        panel.IsVisible = isVisible;
        panel.Orientation = orientation;

        return panel;
    }

    public static Label MakeLabel(Anchor anchor, string labelText, int x, int y)
    {
        var label = new Label();
        label.Anchor(anchor);
        label.Text = labelText;
        label.X = x;
        label.Y = y;

        var labelVisual = (LabelVisual)label.Visual;
        labelVisual.Color = Color.DarkSlateGray;

        return label;
    }

    public static TextBox MakeTextBox(Anchor anchor, int x, int y, int width, int maxLength, string placeholderText, bool acceptsReturn)
    {
        var textBox = new TextBox();
        textBox.Anchor(anchor);
        textBox.X = x;
        textBox.Y = y;
        textBox.Width = width;
        textBox.MaxLength = maxLength;
        textBox.Placeholder = placeholderText;
        textBox.AcceptsReturn = acceptsReturn;

        return textBox;
    }

    public static TextBox MakeIntOnlyTextBox(Anchor anchor, int x, int y, int width, int maxLength, string placeholderText, bool acceptsReturn)
    {
        var textBox = MakeTextBox(anchor, x, y, width, maxLength, placeholderText, acceptsReturn);

        textBox.PreviewTextInput += (sender, args) =>
        {
            if (args.Text.Any(item => !char.IsDigit(item)))
            {
                args.Handled = true;
            }
        };

        return textBox;
    }

    private static void HandleReturnToMenuClick(ISceneManager sm, IAudioManager am)
    {
        sm.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
        am.PlaySound(SoundNames.Snap);
    }
}