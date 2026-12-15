using System.Collections.Generic;
using Scripts.GameComponents;
namespace Scripts.Game;

public class CheckNonWalkableTilesSubEvent(Stack<ILevelSubEvent> subEventStack) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var lavaTiles = gridPointer.GetTilePointers(TileIds.Lava);
        var waterTiles = gridPointer.GetTilePointers(TileIds.Water);
        var pitTiles = gridPointer.GetTilePointers(TileIds.Pit);

        foreach (var lavaTile in lavaTiles)
        {
            CheckLava(spriteGrid, gridPointer, subEventStack, lavaTile.Position, audioManager);
        }
        foreach (var waterTile in waterTiles)
        {
            CheckWater(spriteGrid, gridPointer, subEventStack, waterTile.Position, audioManager);
        }
        foreach (var pitTile in pitTiles)
        {
            CheckPit(spriteGrid, gridPointer, subEventStack, pitTile.Position);
        }
    }

    private static void CheckWater(SpriteGrid spriteGrid, GridPointer gridPointer, Stack<ILevelSubEvent> subEventStack, Coordinate waterCoord, IAudioManager audioManager)
    {
        var obj = gridPointer.GetObject(waterCoord);

        if (obj.Id == ObjectIds.Player)
        {
            audioManager.PlaySound(SoundNames.WaterSplash);
            spriteGrid.RemoveObjectSprite(waterCoord);
            
            subEventStack.Push(new PlayerDeathSubEvent(EffectIds.WaterSplash));
        }
        else if (obj is IEnemy && obj.Id != ObjectIds.Bat)
        {
            audioManager.PlaySound(SoundNames.WaterSplash);
            spriteGrid.RemoveObjectSprite(waterCoord);

            subEventStack.Push(new EnemyDamageSubEvent(waterCoord, EffectIds.WaterSplash));
        }
        else if (obj.Id == ObjectIds.Rock)
        {
            spriteGrid.PlayEffect(EffectIds.WaterSplash, waterCoord);
            audioManager.PlaySound(SoundNames.WaterSplash);

            var sprite = spriteGrid.GetObjectSprite(waterCoord);
            ITile tile;
            if (sprite.IdleName == RegionNames.Rock)
            {
                tile = TileFactory.CreateWaterBoulderTile();
            }
            else
            {
                tile = TileFactory.CreateWaterPumpkinTile();
            }
            spriteGrid.SetNewTileSprite(waterCoord, tile);
            gridPointer.SetTile(waterCoord, tile);
            spriteGrid.RemoveObjectSprite(waterCoord);
            gridPointer.SetObject(waterCoord, ObjectFactory.CreateEmpty());
        }
        else if (obj.Id != ObjectIds.Empty && obj.Id != ObjectIds.Bat && obj.Id != ObjectIds.Wall)
        {
            spriteGrid.PlayEffect(EffectIds.WaterSplash, waterCoord);
            audioManager.PlaySound(SoundNames.WaterSplash);

            gridPointer.SetObject(waterCoord, ObjectFactory.CreateEmpty());
            spriteGrid.RemoveObjectSprite(waterCoord);
        }
    }

    private static void CheckPit(SpriteGrid spriteGrid, GridPointer gridPointer, Stack<ILevelSubEvent> subEventStack, Coordinate pitCoord)
    {
        var obj = gridPointer.GetObject(pitCoord);

        if (obj.Id == ObjectIds.Player)
        {
            subEventStack.Push(new PlayerDeathSubEvent(EffectIds.PlayerDeath));
        }
        else if (obj is IEnemy && obj.Id != ObjectIds.Bat)
        {
            subEventStack.Push(new EnemyDamageSubEvent(pitCoord, EffectIds.EnemyDeath));
        }
        else if (obj.Id == ObjectIds.Rock)
        {
            var sprite = spriteGrid.GetObjectSprite(pitCoord);
            ITile tile;
            if (sprite.IdleName == RegionNames.Rock)
            {
                tile = TileFactory.CreatePitBoulderTile();
            }
            else
            {
                tile = TileFactory.CreatePitPumpkinTile();
            }
            spriteGrid.SetNewTileSprite(pitCoord, tile);
            gridPointer.SetTile(pitCoord, tile);
            spriteGrid.RemoveObjectSprite(pitCoord);
            gridPointer.SetObject(pitCoord, ObjectFactory.CreateEmpty());
        }
        else if (obj.Id != ObjectIds.Empty && obj.Id != ObjectIds.Bat && obj.Id != ObjectIds.Wall)
        {
            gridPointer.SetObject(pitCoord, ObjectFactory.CreateEmpty());
            spriteGrid.RemoveObjectSprite(pitCoord);
        }
    }

    private static void CheckLava(SpriteGrid spriteGrid, GridPointer gridPointer, Stack<ILevelSubEvent> subEventStack, Coordinate lavaCoord, IAudioManager audioManager)
    {
        var obj = gridPointer.GetObject(lavaCoord);

        if (obj.Id == ObjectIds.Player)
        {
            audioManager.PlaySound(SoundNames.LavaFizz);
            spriteGrid.RemoveObjectSprite(lavaCoord);

            subEventStack.Push(new PlayerDeathSubEvent(EffectIds.LavaSplash));
        }
        else if (obj is IEnemy)
        {
            audioManager.PlaySound(SoundNames.LavaFizz);
            spriteGrid.RemoveObjectSprite(lavaCoord);

            subEventStack.Push(new EnemyDamageSubEvent(lavaCoord, EffectIds.LavaSplash));
        }
        else if (obj.Id != ObjectIds.Empty && obj.Id != ObjectIds.Key && obj.Id != ObjectIds.Wall)
        {
            spriteGrid.PlayEffect(EffectIds.LavaSplash, lavaCoord);
            audioManager.PlaySound(SoundNames.LavaFizz);
            gridPointer.SetObject(lavaCoord, ObjectFactory.CreateEmpty());
            spriteGrid.RemoveObjectSprite(lavaCoord);
        }
    }
}