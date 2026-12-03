using System.Collections.Generic;
using Scripts.GameComponents;
namespace Scripts.Game;

public class IceSlideSubEvent(Stack<ILevelSubEvent> subEventStack) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var iteratingList = new Dictionary<Directions, List<IObject>>(gridPointer.GetJustMovedObjects());
        foreach (var pair in iteratingList)
        {
            var direction = pair.Key;
            var objsMovedinDirection = new List<IObject>(pair.Value);
            foreach (var obj in objsMovedinDirection)
            var objsMovedinDirection = new List<IObject>(pair.Value);
            foreach (var obj in objsMovedinDirection)
            {
                var standingTile = gridPointer.GetTile(obj.Position);
                var destinationCoord = obj.Position + Coordinate.ToCoordinate(direction);
                var standingTile = gridPointer.GetTile(obj.Position);
                var destinationCoord = obj.Position + Coordinate.ToCoordinate(direction);
                var isDestinationEmpty = gridPointer.GetObject(destinationCoord).Id == ObjectIds.Empty;
                if (standingTile.Id == TileIds.Ice && isDestinationEmpty)
                {
                    SlideObject(spriteGrid, gridPointer, obj, destinationCoord);
                    SlideObject(spriteGrid, gridPointer, obj, destinationCoord);
                    subEventStack.Push(new IceSlideSubEvent(subEventStack));
                }
            }
        }
    }

    private static void SlideObject(SpriteGrid spriteGrid, GridPointer gridPointer, IObject obj, Coordinate destinationCoord)
    private static void SlideObject(SpriteGrid spriteGrid, GridPointer gridPointer, IObject obj, Coordinate destinationCoord)
    {
        var objectSprite = spriteGrid.GetObjectSprite(obj.Position);
        var objectSprite = spriteGrid.GetObjectSprite(obj.Position);
        if(objectSprite.IdleName.Contains('-')) objectSprite = objectSprite.ConvertToAnimated(objectSprite.IdleName);
        else objectSprite = objectSprite.ConvertToStatic(objectSprite.IdleName);
        objectSprite.Duration = spriteGrid.SlideDuration;
        spriteGrid.SetObjectSprite(obj.Position, destinationCoord, objectSprite);
        spriteGrid.StartObjectAnimation(obj.Position);
        spriteGrid.SetObjectSprite(obj.Position, destinationCoord, objectSprite);
        spriteGrid.StartObjectAnimation(obj.Position);

        gridPointer.SetObject(obj.Position, ObjectFactory.CreateEmpty());
        gridPointer.SetObject(obj.Position, ObjectFactory.CreateEmpty());
        gridPointer.SetObject(destinationCoord, obj);
    }
}