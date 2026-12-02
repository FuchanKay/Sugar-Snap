using Scripts.GameComponents;
using System.Collections.Generic;

namespace Scripts.Game;

public class SubEventMethods()
{
    public static void MovePlayerObject(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate playerCoord, Directions direction, bool isPushing)
    {
        var destinationCoord = playerCoord + Coordinate.ToCoordinate(direction);
        var playerSprite = spriteGrid.GetObjectSprite(playerCoord);

        if (isPushing) playerSprite = playerSprite.ConvertToAnimated(AnimationNames.ToPlayerPushAnimationName(direction));
        else playerSprite = playerSprite.ConvertToAnimated(AnimationNames.ToPlayerMovingAnimationName(direction));

        spriteGrid.SetObjectSprite(playerCoord, destinationCoord, playerSprite);
        spriteGrid.StartObjectAnimation(playerCoord);

        var playerObj = gridPointer.GetObject(playerCoord);
        gridPointer.SetObject(playerCoord, ObjectFactory.CreateEmpty());
        gridPointer.SetObject(destinationCoord, playerObj);

        AddJustMovedObject(gridPointer, direction, gridPointer.GetPlayerCoord(), playerObj);
    }

    public static void MoveObject(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate coord, Directions direction, string animationName, string idleName)
    {
        var destCoord = coord + Coordinate.ToCoordinate(direction);
        var sprite = spriteGrid.GetObjectSprite(coord);
        sprite = sprite.ConvertToAnimated(animationName);
        spriteGrid.SetObjectSprite(coord, destCoord, sprite);
        spriteGrid.StartObjectAnimation(coord);
        sprite.IdleName = idleName;

        var obj = gridPointer.GetObject(coord);
        gridPointer.SetObject(coord, ObjectFactory.CreateEmpty());
        gridPointer.SetObject(destCoord, obj);

        AddJustMovedObject(gridPointer, direction, destCoord, obj);
    }

    public static void PushObject(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate startCoord, Directions direction, IAudioManager audioManager)
    {
        var pushedObj = gridPointer.GetObject(startCoord);
        var endCoord = startCoord + Coordinate.ToCoordinate(direction);

        var objectSprite = spriteGrid.GetObjectSprite(startCoord);
        objectSprite.Duration = spriteGrid.PushDuration;
        spriteGrid.SetObjectSprite(startCoord, endCoord, objectSprite);
        spriteGrid.StartObjectAnimation(startCoord);

        gridPointer.SetObject(startCoord, ObjectFactory.CreateEmpty());
        gridPointer.SetObject(endCoord, pushedObj);

        if (pushedObj.Id == ObjectIds.Rock) audioManager.PlaySound(SoundNames.StoneScrape);

        AddJustMovedObject(gridPointer, direction, endCoord, pushedObj);
    }

    public static void AnimateTile(SpriteGrid spriteGrid, Coordinate coord, string animationName)
    {
        var tile = spriteGrid.GetTileSprite(coord);
        tile = tile.ConvertToAnimated(animationName);
        spriteGrid.SetTileSprite(coord, tile);
        spriteGrid.StartTileAnimation(coord);
    }

    public static void AnimateObject(SpriteGrid spriteGrid, Coordinate coord, string animationName)
    {
        var sprite = spriteGrid.GetObjectSprite(coord);
        var animation = sprite.ConvertToAnimated(animationName);
        spriteGrid.SetObjectSprite(coord, animation);
        spriteGrid.StartObjectAnimation(coord);
    }

    public static void CreateNewObject(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate coord, IObject obj)
    {
        gridPointer.SetObject(coord, obj);
        spriteGrid.SetNewObjectSprite(coord, obj);
    }

    public static void CreateNewTile(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate coord, ITile tile)
    {
        gridPointer.SetTile(coord, tile);
        spriteGrid.SetNewTileSprite(coord, tile);
    }

    public static void RotateObject(SpriteGrid spriteGrid, IObject obj, Coordinate coord, bool clockwise)
    {
        var currDirection = obj.Direction;
        var nextDirection = (Directions)(((int)currDirection + 1) % 4);
        if(!clockwise) nextDirection = (Directions)(((int)currDirection + 7) % 4);
        obj.Direction = nextDirection;

        var sprite = spriteGrid.GetObjectSprite(coord);
        sprite = sprite.ConvertToAnimated(AnimationNames.ObjectRotateClockwiseFrom(currDirection));
        sprite.IdleName = RegionNames.ToIdleRegionName(nextDirection);
        spriteGrid.SetObjectSprite(coord, sprite);
        spriteGrid.StartObjectAnimation(coord);
    }

    public static void AddIterableTileSprite(GridPointer gridPointer, SpriteGrid spriteGrid, Coordinate keyCoord, Coordinate currCoord, Directions direction, float rotation, ITile tile)
    {
        tile.Direction = direction;
        gridPointer.SetTile(currCoord, tile);
        spriteGrid.AddIterableTileSprite(tile, keyCoord, currCoord, rotation);
    }

    public static void SetSpriteState(SpriteGrid spriteGrid, Coordinate coord, string state, bool isObject)
    {
        var sprite = spriteGrid.GetObjectSprite(coord);
        if(!isObject) sprite = spriteGrid.GetTileSprite(coord);
        sprite.SetState(state);
        sprite.IdleName = state;
    }

    private static void AddJustMovedObject(GridPointer gridPointer, Directions direction, Coordinate coord, IObject obj)
    {
        if (gridPointer.ObjectsJustMoved.ContainsKey(direction) == false) gridPointer.ObjectsJustMoved[direction] = new Dictionary<Coordinate, IObject>();
        gridPointer.ObjectsJustMoved[direction].Add(coord, obj);
    }
    
}