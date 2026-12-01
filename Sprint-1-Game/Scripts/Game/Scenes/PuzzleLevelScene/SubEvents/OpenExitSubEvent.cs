using System.Linq;

namespace Scripts.Game;

using System.Collections.Generic;
using Scripts.GameComponents;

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
                OpenDoor(spriteGrid, door.Position);
                doorCheck.IsOpen = true;
            }
        }
    }

    private static void OpenDoor(SpriteGrid spriteGrid, Coordinate doorCoord)
    {
        var doorSprite = spriteGrid.GetObjectSprite(doorCoord);
        doorSprite = doorSprite.ConvertToAnimated(AnimationNames.DoorOpening);
        spriteGrid.SetObjectSprite(doorCoord, doorSprite);
        spriteGrid.StartObjectAnimation(doorCoord);
        doorSprite.IdleName = RegionNames.OpenDoor;
    }
}