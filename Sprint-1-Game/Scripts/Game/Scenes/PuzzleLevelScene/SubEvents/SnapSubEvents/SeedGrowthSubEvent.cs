namespace Scripts.Game;

using Scripts.GameComponents;

public class SeedGrowthSubEvent : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var vineSeeds = gridPointer.GetTilePointers(TileIds.VineSeed);
        var pumpkinSeeds = gridPointer.GetTilePointers(TileIds.PumpkinSeed);

        foreach (var vineSeed in vineSeeds)
        {
            GrowVine(spriteGrid, gridPointer, vineSeed.Position);
        }
        foreach (var pumpkinSeed in pumpkinSeeds)
        {
            GrowPumpkin(spriteGrid, gridPointer, pumpkinSeed.Position);
        }
    }

    private static void GrowPumpkin(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate seedCoord)
    {
        if (gridPointer.GetObject(seedCoord).Id != ObjectIds.Empty) return;
        
        SubEventMethods.CreateNewTile(spriteGrid, gridPointer, seedCoord, TileFactory.CreateDirtTile());
        SubEventMethods.CreateNewObject(spriteGrid, gridPointer, seedCoord, ObjectFactory.CreatePumpkin());
        SubEventMethods.AnimateObject(spriteGrid, seedCoord, AnimationNames.PumpkinGrowth);
    }

    private static void GrowVine(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate seedCoord)
    {
        var direction = gridPointer.GetTile(seedCoord).Direction;

        SubEventMethods.AddIterableTileSprite(gridPointer, spriteGrid, seedCoord, seedCoord, direction, TileFactory.CreateVineStartTile(direction));

        var dirCoord = Coordinate.ToCoordinate(direction);
        var nextCoord = seedCoord + dirCoord;
        var tile = gridPointer.GetTile(nextCoord);
        var obj = gridPointer.GetObject(nextCoord);
        var vineTile = TileFactory.CreateVineTile(direction);

        while (!(tile is IWalkable) && obj.Id != ObjectIds.Wall)
        {
            SubEventMethods.AddIterableTileSprite(gridPointer, spriteGrid, seedCoord, nextCoord, direction, vineTile);

            nextCoord += dirCoord;
            tile = gridPointer.GetTile(nextCoord);
            obj = gridPointer.GetObject(nextCoord);
        }

        var oppositeDirection = Utilities.Rotate180(direction);

        SubEventMethods.AddIterableTileSprite(gridPointer, spriteGrid, seedCoord, nextCoord, oppositeDirection, TileFactory.CreateVineStartTile(oppositeDirection));
        spriteGrid.StartIterableTile(seedCoord);
    }
}