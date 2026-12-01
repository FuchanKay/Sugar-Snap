using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;
namespace Scripts.Game;

public class EnemiesMoveSubEvent() : ILevelSubEvent
{
    public virtual void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var batCoords = gridPointer.GetObjectPointers(ObjectIds.Bat).Keys.ToList();
        var zombieCoords = gridPointer.GetObjectPointers(ObjectIds.Zombie).Keys.ToList();
        foreach (var batCoord in batCoords)
        {
            PathFindToPlayer(spriteGrid, gridPointer, batCoord);
        }
        foreach (var zombieCoord in zombieCoords)
        {
            MoveHorizontal(spriteGrid, gridPointer, zombieCoord);
        }
    }

    private void MoveHorizontal(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate enemyCoord)
    {
        var enemyObj = gridPointer.GetObject(enemyCoord);
        var oppositeDirection = Utilities.Rotate180(enemyObj.Direction);

        var destinationCoord = enemyCoord + Coordinate.ToCoordinate(enemyObj.Direction);
        var destinationGrid = gridPointer.GetGrid(destinationCoord);
        var oppositeCoord = enemyCoord + Coordinate.ToCoordinate(oppositeDirection);
        var oppositeGrid = gridPointer.GetGrid(oppositeCoord);

        if (!Pathfinder.CanMove(destinationGrid))
        {
            if (!Pathfinder.CanMove(oppositeGrid) || gridPointer.GetObject(destinationCoord).Id == ObjectIds.Player) return;
            enemyObj.Direction = oppositeDirection;
        }

        MoveEnemySprite(spriteGrid, gridPointer, enemyCoord, enemyObj.Direction);
    }

    protected void PathFindToPlayer(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate enemyCoord)
    {
        var destinationCoord = Pathfinder.FindNextPointTowardsPlayer(gridPointer, enemyCoord);

        var directionCoord = enemyCoord - destinationCoord;
        var direction = Directions.North;
        if (directionCoord.X == -1) direction = Directions.East;
        else if (directionCoord.X == 1) direction = Directions.West;
        else if (directionCoord.Y == -1) direction = Directions.South;

        if (destinationCoord.X != -1 && destinationCoord.Y != -1)
        {
            MoveEnemySprite(spriteGrid, gridPointer, enemyCoord, direction);
        }
    }

    private static void MoveEnemySprite(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate enemyCoord, Directions direction)
    {
        var enemyObj = gridPointer.GetObject(enemyCoord);
        var movingAnimation = AnimationNames.BatFly;
        var newIdleName = RegionNames.Bat;

        switch (enemyObj.Id)
        {
            case ObjectIds.Frog:
                movingAnimation = AnimationNames.ToFrogJumpAnimationName(direction);
                newIdleName = RegionNames.ToFrogIdleRegionName(direction);
                break;
            case ObjectIds.Zombie:
                movingAnimation = AnimationNames.ToZombieWalkAnimationName(direction);
                newIdleName = RegionNames.ToZombieIdleRegionName(direction);
                break;
            default:
                break;
        }

        SubEventMethods.MoveObject(spriteGrid, gridPointer, enemyCoord, direction, movingAnimation, newIdleName);

        foreach (var movedObjects in gridPointer.ObjectsJustMoved.Values)
        {
            movedObjects.Remove(enemyCoord);
        }

        var destinationCoord = enemyCoord + Coordinate.ToCoordinate(direction);
        SubEventMethods.AddToJustMovedObjects(gridPointer, direction, destinationCoord, enemyObj);
    }
}