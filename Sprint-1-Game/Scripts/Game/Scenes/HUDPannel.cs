using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.Game;
using Scripts.GameComponents;

public class HUDPannel(UIFontAtlas uIFontAtlas)
{
    public Vector2 PannelCornerPos { get; set; }
    private int Clock;
    private UIFont EnemyCounter = new(uIFontAtlas);
    private UIFont InventoryStatus = new(uIFontAtlas);
    private UIFont GameClock = new(uIFontAtlas);
    private UIFont CommandInstructions = new(uIFontAtlas);

    private PuzzleLevel Level;

    public void Init(PuzzleLevel level)
    {
        // Clock = 0; ;
        // Level = level;
        // EnemyCounter.Init(FontNames.DungeonFont, new Vector2(1040, 40), $"Enemy remains: {Level.CurrentLevelState.GridPointer.EnemyCollection.Count}", Color.Gold);
        // GameClock.Init(FontNames.DungeonFont, new Vector2(1040, 80), "Game Clock: ", Color.Gold);
        // InventoryStatus.Init(FontNames.DungeonFont, new Vector2(1040, 120), $"Inventory:\n{Level.CurrentLevelState.InventoryManager}", Color.Gold);
        // CommandInstructions.Init(FontNames.DungeonFont, new Vector2(1040, 500), "Player Move: WASD\n"
        //                                                                         + "SNAP: F\n"
        //                                                                         + "Use Item: 123\n"
        //                                                                         + "Grab item: G\n"
        //                                                                         + "Toggle Hide Objects: H\n"
        //                                                                         + "Change Scene: B\n", Color.Gold);

    }
    public void Update(int dtMs)
    {
        // EnemyCounter.Update(new Vector2(1040, 40), $"Enemy remains: {Level.CurrentLevelState.GridPointer.EnemyCollection.Count}");

        // //This may be moved to PuzzleLevel or LevelStateHistory to count how much time player spent on each puzzle.
        // Clock += dtMs;
        // TimeSpan formattedClock = TimeSpan.FromMilliseconds(Clock);
        // GameClock.Update(new Vector2(1040, 80), $"{formattedClock:hh\\:mm\\:ss}");


        // InventoryStatus.Update(new Vector2(1040, 120), $"Inventory:\n{Level.CurrentLevelState.InventoryManager}");
        // CommandInstructions.Update(new Vector2(1040, 350));
    }
    public void Draw(SpriteBatch sb)
    {
        EnemyCounter.Draw(sb);
        InventoryStatus.Draw(sb);
        GameClock.Draw(sb);
        CommandInstructions.Draw(sb);
    }
}