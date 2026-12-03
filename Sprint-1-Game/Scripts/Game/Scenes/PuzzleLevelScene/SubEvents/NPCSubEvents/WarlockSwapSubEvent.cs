using System.Linq;
namespace Scripts.Game;

using Scripts.GameComponents;

public class WarlockSwapSubEvent() : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var warlockPointer = gridPointer.GetObjectPointers(ObjectIds.Warlock);
        bool warlockExists = warlockPointer.Count > 0;

        if (warlockExists)
        {
            audioManager.PlaySound(SoundNames.MagicSparkle);
            var warlock = warlockPointer.First();
            var playerCoord = gridPointer.GetPlayerCoord();
            var playerObj = gridPointer.GetObject(playerCoord);

            var playerSprite = spriteGrid.GetObjectSprite(playerCoord);
            var warlockSprite = spriteGrid.GetObjectSprite(warlock.Position);

            spriteGrid.PlayEffect(EffectIds.WarlockSpell, warlock.Position);
            spriteGrid.PlayEffect(EffectIds.WarlockSpell, playerCoord);
            spriteGrid.SetObjectSprite(warlock.Position, playerSprite);
            spriteGrid.SetObjectSprite(playerCoord, warlockSprite);
            gridPointer.SetObject(warlock.Position, playerObj);
            gridPointer.SetObject(playerCoord, warlock);
        }
    }
}