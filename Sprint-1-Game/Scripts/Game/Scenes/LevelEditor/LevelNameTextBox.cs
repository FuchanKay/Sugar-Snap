using Scripts.GameComponents;
using System;
using Gum.Forms.Controls;
using Gum.Wireframe;

namespace Scripts.Game;

public class LevelNameTextBox()
{
    private Panel TextBoxPanel;
    private TextBox TextBox;
    private bool isNameConfirmed = false;
    private int BoxWidth = 200;
    private int PanelHeight = 40;
    private int panelXPos = 900;
    private int panelYPos = 500;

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
        TextBox.AcceptsReturn = false;

        TextBox.EditCommitted += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(GetLevelName()))
            {
                TextBox.IsFocused = false;
                isNameConfirmed = true;
            }
        };
    }  

    public bool IsFocused()
    {
        return TextBox.IsFocused;
    }

    public string GetLevelName()
    {
        return TextBox.Text;
    }

    public void ClearLevelName()
    {
        TextBox.Text = "";
    }
    
    public bool CheckAndResetNameConfirmation()
    {
        if (isNameConfirmed)
        {
            isNameConfirmed = false;
            return true;
        }
        return false;
    }
}