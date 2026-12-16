using Gum.Bundle;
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
    private string ErrorMessage = "";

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
    public void Draw(SpriteBatch sb)
    {
        CommandInstructions.Draw(sb);
    }

    public void SetText(string text)
    {
        CommandInstructions.Text = text;
        timer = 3000; // 3 seconds
    }

    public bool IsValidLevel(GridPointer gridPointer, LevelContext context)
    {
        var player = gridPointer.GetObjectPointers(ObjectIds.Player);
        var door = gridPointer.GetObjectPointers(ObjectIds.Door);
        var warlock = gridPointer.GetObjectPointers(ObjectIds.Warlock);
        if(player.Count != 1)
        {
            ErrorMessage = "Need one player";
            return false;
        }
        if(door.Count != 1)
        {
            ErrorMessage = "Need one door";
            return false;
        }
        if(warlock.Count > 1)
        {
            ErrorMessage = "One warlock per level";
            return false;
        }


        var topAndBottomWallsValid = CheckWalls(gridPointer, context.LevelWidth, context.LevelHeight, true);
        var leftAndRightWallsValid = CheckWalls(gridPointer, context.LevelHeight, context.LevelWidth, false);
        
        return topAndBottomWallsValid && leftAndRightWallsValid;
    }

    public string GetErrorMessage()
    {
        return ErrorMessage;
    }

    public bool CheckWalls(GridPointer gridPointer, int dimension, int oppositeDimension, bool isWidth)
    {
        Coordinate topCoord;
        Coordinate bottomCoord;
        for (int i = 0; i < dimension; i++)
        {
            if(isWidth) {
                topCoord = new Coordinate(i, 0);
                bottomCoord = new Coordinate(i, oppositeDimension - 1);
            } else
            {
                topCoord = new Coordinate(0, i);
                bottomCoord = new Coordinate(oppositeDimension - 1, i);
            }
            var topObj = gridPointer.GetObject(topCoord);
            var bottomObj = gridPointer.GetObject(bottomCoord);
            if(!(topObj.Id == ObjectIds.Wall || topObj.Id == ObjectIds.Door) || !(bottomObj.Id == ObjectIds.Wall || bottomObj.Id == ObjectIds.Door))
            {
                ErrorMessage = "Need walls at permimeter";
                return false;
            }
        }
        return true;
    }
}