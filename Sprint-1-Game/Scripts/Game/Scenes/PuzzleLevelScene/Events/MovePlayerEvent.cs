using System.Collections.Generic;
using Scripts.GameComponents;

namespace Scripts.Game;

public class MovePlayerEvent(Directions direction, bool lockMove) : ILevelEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager, Stack<ILevelSubEvent> subEventStack)
    {
        subEventStack.Push(new EvaluateLevelSubEvent(subEventStack));
        if (!lockMove) subEventStack.Push(new DirectionalInputSubEvent(direction));
        subEventStack.Push(new PlayerChangeDirectionSubEvent(direction));
    }
}