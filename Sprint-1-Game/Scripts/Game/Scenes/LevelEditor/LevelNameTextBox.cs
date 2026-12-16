using Gum.Forms.Controls;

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
        TextBoxPanel = new Panel()
        {
            X = panelXPos,
            Y = panelYPos,
            Width = BoxWidth + 20,
            Height = PanelHeight
        };
        TextBoxPanel.AddToRoot();

        TextBox = new TextBox()
        {
            Width = BoxWidth,
            Placeholder = "Enter level name..."
        };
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