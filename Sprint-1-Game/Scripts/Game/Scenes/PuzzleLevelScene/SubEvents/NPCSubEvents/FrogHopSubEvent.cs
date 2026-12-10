using System.Linq;
using Scripts.Game;
using Scripts.GameComponents;

public class FrogHopSubEvent() : EnemiesMoveSubEvent
{
    public override void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var frogs = gridPointer.GetObjectPointers(ObjectIds.Frog);
        foreach (var frog in frogs)
        {
            PathFindToPlayer(spriteGrid, gridPointer, frog.Position);
        }
    }
}