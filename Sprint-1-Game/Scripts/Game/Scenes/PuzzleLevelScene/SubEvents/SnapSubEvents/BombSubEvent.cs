using System.Collections.Generic;
using Scripts.GameComponents;

namespace Scripts.Game;

public class BombSubEvent(Stack<ILevelSubEvent> subEventStack) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var bombs = gridPointer.GetObjectPointers(ObjectIds.Bomb);
        var timedBombs = gridPointer.GetObjectPointers(ObjectIds.TimedBomb);
        
        foreach(var bomb in bombs)
        {
            SubEventMethods.AnimateObject(spriteGrid, bomb.Position, AnimationNames.BombFizzle);
            audioManager.PlaySound(SoundNames.LavaFizz);
        }

        subEventStack.Push(new BombExplosionSubEvent(bombs, subEventStack));
        subEventStack.Push(new TimedBombExplosionSubEvent(timedBombs, subEventStack));
    }
}