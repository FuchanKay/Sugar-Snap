using Scripts.GameComponents;
using System;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class LevelNameTextBox()
{
    private Panel TextBoxPanel;
    private TextBox TextBox;
    int BoxWidth = 200;
    int PanelHeight = 40;
    int panelXPos = 900;
    int panelYPos = 500;

    public void CreateLevelNameTextBox()
    {
        TextBoxPanel = new Panel();
        TextBoxPanel.X = panelXPos;
        TextBoxPanel.Y = panelYPos;
        TextBoxPanel.Width = BoxWidth + 20;
        TextBoxPanel.Height = PanelHeight;
        TextBoxPanel.AddToRoot();

        TextBox = new TextBox();
        TextBox.Width = BoxWidth;
        TextBox.Placeholder = "Enter level name...";
        TextBoxPanel.AddChild(TextBox);
    }  

    public bool IsFocused()
    {
        return TextBox.IsFocused;
    }

    public string GetLevelName()
    {
        return TextBox.Text;
    }
}