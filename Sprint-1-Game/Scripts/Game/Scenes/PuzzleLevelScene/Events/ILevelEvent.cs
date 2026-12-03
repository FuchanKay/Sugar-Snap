using System.Collections.Generic;
using Scripts.GameComponents;

namespace Scripts.Game;

public interface ILevelEvent
{
    void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager, Stack<ILevelSubEvent> subEventStack);
}