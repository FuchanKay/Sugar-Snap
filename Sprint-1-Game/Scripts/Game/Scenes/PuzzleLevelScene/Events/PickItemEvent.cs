using System.Collections.Generic;
using Scripts.GameComponents;
namespace Scripts.Game;

public class PickItemEvent() : ILevelEvent
{
    public Stack<ILevelSubEvent> SubEventStack { get; } = [];
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        SubEventStack.Push(new EvaluateLevelSubEvent(SubEventStack));
        SubEventStack.Push(new PickItemSubEvent(SubEventStack));
    }
}