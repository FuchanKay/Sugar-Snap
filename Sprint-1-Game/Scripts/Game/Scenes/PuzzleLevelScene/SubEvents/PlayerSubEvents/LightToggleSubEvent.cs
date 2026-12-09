using System.Collections.Generic;
using Scripts.GameComponents;

namespace Scripts.Game;

public class LightToggleSubEvent() : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var fireflies = gridPointer.GetObjectPointers(ObjectIds.Firefly);
        // able to add more to list in the future
        List<IObject> toggleables = [..fireflies];
        context.ToggleLightsOn = !context.ToggleLightsOn;
        spriteGrid.SetLightedPositions(toggleables, context.ToggleLightsOn);
    }
}