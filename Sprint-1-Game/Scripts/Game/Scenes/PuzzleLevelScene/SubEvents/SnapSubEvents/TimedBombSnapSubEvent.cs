namespace Scripts.Game;

using Scripts.GameComponents;

using System;
using System.Collections.Generic;

public class TimedBombSnapSubEvent(List<IObject> timedBombs, Stack<ILevelSubEvent> subEventStack)
    : BombSnapSubEvent(timedBombs, subEventStack)
{
    public override void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        foreach (var bomb in Bombs)
        {
            TimedBombObject timedBomb = gridPointer.GetObject(bomb.Position) as TimedBombObject;
            if (timedBomb.TimeRemaining == 1)
            {
                ExplodeBomb(bomb.Position, spriteGrid, gridPointer, context, audioManager);
            }
            timedBomb.TimeRemaining--;
        }
    }
}