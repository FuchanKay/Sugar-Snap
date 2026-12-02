namespace Scripts.Game;

using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework.Media;
using Scripts.GameComponents;

public class PickItemSubEvent(Stack<ILevelSubEvent> subEventStack) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var playerCoord = gridPointer.GetPlayerCoord();
        var playerObj = gridPointer.GetObject(playerCoord);
        var playerDirection = playerObj.Direction;
        var targetCoord = playerCoord + Coordinate.ToCoordinate(playerDirection);

        var itemGrid = gridPointer.GetGrid(targetCoord);
        var itemObj = itemGrid.Object;
        var itemTile = itemGrid.Tile;
        
        if (itemObj.IsPickable)
        {
            if (inventoryManager.AddItem(itemObj))
            {
                PickupObject(gridPointer, spriteGrid, audioManager, targetCoord);
            }
            return;
        }
        else if (itemTile.Id == TileIds.VineSeed)
        {
            PickupObjectFromTile(ObjectFactory.CreateVineSeed(itemTile.Direction), TileFactory.CreateDirtTile(), inventoryManager, gridPointer, spriteGrid, targetCoord, audioManager);
        }
        else if (itemTile.Id == TileIds.PumpkinSeed)
        {
            PickupObjectFromTile(ObjectFactory.CreatePumpkinSeed(), TileFactory.CreateDirtTile(), inventoryManager, gridPointer, spriteGrid, targetCoord, audioManager);
        }
        else if (itemObj.Id == ObjectIds.Key)
        {
            PickupObject(gridPointer, spriteGrid, audioManager, targetCoord);
            subEventStack.Push(new OpenExitSubEvent());
        }
    }

    private static void PickupObjectFromTile(IObject itemObj, ITile tile, InventoryManager inventoryManager, GridPointer gridPointer, SpriteGrid spriteGrid, Coordinate targetCoord, IAudioManager audioManager)
    {
        if (inventoryManager.AddItem(itemObj))
        {
            gridPointer.SetTile(targetCoord, tile);
            spriteGrid.SetNewTileSprite(targetCoord, tile);
            audioManager.PlaySound(SoundNames.Pickup);
        }
    }

    private static void PickupObject(GridPointer gridPointer, SpriteGrid spriteGrid, IAudioManager audioManager, Coordinate targetCoord)
    {
        gridPointer.SetObject(targetCoord, ObjectFactory.CreateEmpty());
        spriteGrid.RemoveObjectSprite(targetCoord);
        audioManager.PlaySound(SoundNames.Pickup);
    }
}