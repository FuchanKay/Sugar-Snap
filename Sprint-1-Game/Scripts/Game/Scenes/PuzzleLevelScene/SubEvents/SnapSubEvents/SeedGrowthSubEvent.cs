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

    private void GrowPumpkin(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate seedCoord)
    {

        if (gridPointer.GetObject(seedCoord).Id != ObjectIds.Empty) return;
        var dirtTile = TileFactory.CreateDirtTile();
        gridPointer.SetTile(seedCoord, dirtTile);
        spriteGrid.SetNewTileSprite(seedCoord, dirtTile);

        var pumpkinObj = ObjectFactory.CreatePumpkin();
        gridPointer.SetObject(seedCoord, pumpkinObj);
        spriteGrid.SetNewObjectSprite(seedCoord, pumpkinObj);

        var pumpkinSprite = spriteGrid.GetObjectSprite(seedCoord);
        var growthAnimation = pumpkinSprite.ConvertToAnimated(AnimationNames.PumpkinGrowth);
        spriteGrid.SetObjectSprite(seedCoord, growthAnimation);
        spriteGrid.StartObjectAnimation(seedCoord);
    }

    private static void GrowVine(SpriteGrid spriteGrid, GridPointer gridPointer, Coordinate seedCoord)
    {
        var direction = gridPointer.GetTile(seedCoord).Direction;
        var vineRotation = Utilities.ToRadians(direction);

        var startVineTile = TileFactory.CreateVineStartTile();
        startVineTile.Direction = direction;
        gridPointer.SetTile(seedCoord, startVineTile);
        spriteGrid.AddIterableTileSprite(startVineTile, seedCoord, seedCoord, vineRotation);

        // until tile is walkable
        var dirCoord = Coordinate.ToCoordinate(direction);
        var nextCoord = seedCoord + dirCoord;
        var tile = gridPointer.GetTile(nextCoord);
        var vineTile = TileFactory.CreateVineTile();
        vineTile.Direction = direction;

        while (!(tile is IWalkable))
        {
            gridPointer.SetTile(nextCoord, vineTile);
            spriteGrid.AddIterableTileSprite(vineTile, seedCoord, nextCoord, vineRotation);
            nextCoord += dirCoord;
            tile = gridPointer.GetTile(nextCoord);
        }

        var oppositeDirection = Utilities.Rotate180(direction);
        var oppositeRotation = Utilities.ToRadians(oppositeDirection);

        var endVineTile = TileFactory.CreateVineStartTile();
        endVineTile.Direction = oppositeDirection;
        gridPointer.SetTile(nextCoord, endVineTile);
        spriteGrid.AddIterableTileSprite(endVineTile, seedCoord, nextCoord, oppositeRotation);
        spriteGrid.StartIterableTile(seedCoord);
    }
}