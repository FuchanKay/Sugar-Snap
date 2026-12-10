using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;
namespace Scripts.Game;

public class IceSlideSubEvent(Stack<ILevelSubEvent> subEventStack, bool isFirst) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var iteratingList = new Dictionary<Directions, List<IObject>>(gridPointer.GetJustMovedObjects());
        foreach (var pair in iteratingList)
        {
            var direction = pair.Key;
            var objsMovedinDirection = new List<IObject>(pair.Value);
            foreach (var obj in objsMovedinDirection)
            {
                var standingTile = gridPointer.GetTile(obj.Position);
                var destinationCoord = obj.Position + Coordinate.ToCoordinate(direction);
                var isDestinationEmpty = gridPointer.GetObject(destinationCoord).Id == ObjectIds.Empty;
                if (standingTile.Id == TileIds.Ice && isDestinationEmpty)
                {
                    if(isFirst) audioManager.PlaySound(SoundNames.IceSlide);
                    SlideObject(spriteGrid, gridPointer, obj, destinationCoord);
                    subEventStack.Push(new IceSlideSubEvent(subEventStack, false));
                }
            }
        }
    }

    private static void SlideObject(SpriteGrid spriteGrid, GridPointer gridPointer, IObject obj, Coordinate destinationCoord)
    {
        var objectSprite = spriteGrid.GetObjectSprite(obj.Position);
        if(objectSprite.IdleName.Contains('-')) objectSprite = objectSprite.ConvertToAnimated(objectSprite.IdleName);
        else objectSprite = objectSprite.ConvertToStatic(objectSprite.IdleName);
        objectSprite.Duration = spriteGrid.SlideDuration;
        spriteGrid.SetObjectSprite(obj.Position, destinationCoord, objectSprite);
        spriteGrid.StartObjectAnimation(obj.Position);

        gridPointer.SetObject(obj.Position, ObjectFactory.CreateEmpty());
        gridPointer.SetObject(destinationCoord, obj);
    }
}