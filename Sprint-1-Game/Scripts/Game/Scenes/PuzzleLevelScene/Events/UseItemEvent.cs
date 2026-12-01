using System.Collections.Generic;
using Scripts.GameComponents;
namespace Scripts.Game;

public class UseItemEvent(int inventory) : ILevelEvent
{
    public Stack<ILevelSubEvent> SubEventStack { get; } = [];
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        SubEventStack.Push(new EvaluateLevelSubEvent(SubEventStack));
        SubEventStack.Push(new UseItemSubEvent(inventory));
    }
}