using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.Game;
using Scripts.GameComponents;

/*
**IMPORTANT NOTE** this code is completely temporary and should be removed once UIManager is fully functional
*/

public class LevelConfirmationHUD(UIFontAtlas uIFontAtlas)
{
    public Vector2 PannelCornerPos { get; set; }
    private UIFont CommandInstructions = new(uIFontAtlas);
    private int timer = 0;

    public void Init()
    {
        CommandInstructions.Init(FontNames.DungeonFont);
        CommandInstructions.Pos = new Vector2(900, 525);
        CommandInstructions.Color = Color.White;
        CommandInstructions.Text = "";

    }
    public void Update(int dtMs)
    {
        if (timer > 0)
        {
            timer -= dtMs;
        } else {
            CommandInstructions.Text = "";
        }
    }

    public void UpdateLayout(Point windowSize)
    {
        if (windowSize.X <= 0 || windowSize.Y <= 0)
        {
            return;
        }

        CommandInstructions.Pos = new Vector2(
            windowSize.X * (900f / 1280f),
            windowSize.Y * (525f / 720f));
    }

    public void Draw(SpriteBatch sb)
    {
        CommandInstructions.Draw(sb);
    }

    public void SetConfirmationText(string text)
    {
        CommandInstructions.Text = text;
        timer = 3000; // 3 seconds
    }
}