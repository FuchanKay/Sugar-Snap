using System.Collections.Generic;
using Scripts.GameComponents;
namespace Scripts.Game;

public class UseItemEvent(int inventory) : ILevelEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager, Stack<ILevelSubEvent> subEventStack)
    {
        subEventStack.Push(new EvaluateLevelSubEvent(subEventStack));
        subEventStack.Push(new UseItemSubEvent(inventory));
    }
}