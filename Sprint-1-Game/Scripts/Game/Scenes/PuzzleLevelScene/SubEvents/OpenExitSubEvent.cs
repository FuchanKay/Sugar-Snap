using System.Linq;
using Scripts.GameComponents;

namespace Scripts.Game;

public class OpenExitSubEvent() : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var doors = gridPointer.GetObjectPointers(ObjectIds.Door);
        foreach (var door in doors)
        {
            var doorCheck = gridPointer.GetObject(door.Position) as DoorObject;
            if (!doorCheck.IsOpen)
            {
                SubEventMethods.AnimateObject(spriteGrid, door.Position, AnimationNames.DoorOpening);
                doorCheck.IsOpen = true;
            }
        }
    }
}