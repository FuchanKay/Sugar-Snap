namespace Scripts.Game;

using Scripts.GameComponents;

public class BugRotateSubEvent() : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var clockwiseBugs = gridPointer.GetTilePointers(TileIds.Bug);
        var counterclockwiseBugs = gridPointer.GetTilePointers(TileIds.CCBug);

        foreach (var bugCoord in clockwiseBugs.Keys)
        {
            RotateClockwise(spriteGrid, gridPointer, bugCoord);
        }
        foreach (var bugCoord in counterclockwiseBugs.Keys)
        {
            RotateCounterclockwise(spriteGrid, gridPointer, bugCoord);
        }
    }

    private void RotateClockwise(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate bugCoord)
    {
        SubEventMethods.AnimateTile(spriteGrid, bugCoord, AnimationNames.BugTileRotate);

        var grid = gridPointer.GetGrid(bugCoord);
        var gridObj = grid.Object;
        if (gridObj.IsRotatable)
        {
            SubEventMethods.RotateObject(spriteGrid, gridObj, bugCoord, true);
        }
    }

    private static void RotateCounterclockwise(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate bugCoord)
    {
        SubEventMethods.AnimateTile(spriteGrid, bugCoord, AnimationNames.BugTileRotateCC);

        var grid = gridPointer.GetGrid(bugCoord);
        var gridObj = grid.Object;
        if (gridObj.IsRotatable)
        {
            SubEventMethods.RotateObject(spriteGrid, gridObj, bugCoord, false);
        }
    }
}