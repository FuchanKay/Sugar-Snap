using System.Collections.Generic;
namespace Scripts.Game;

using System.Linq;
using Scripts.GameComponents;

public class WarlockSwapSubEvent(Stack<ILevelSubEvent> subEventStack, bool doWandRaiseAnimation) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var warlockPointer = gridPointer.GetObjectPointers(ObjectIds.Warlock);
        bool warlockExists = warlockPointer.Count > 0;

        if (warlockExists)
        {
            if(doWandRaiseAnimation)
            {
                audioManager.PlaySound(SoundNames.MagicSparkle);
                SubEventMethods.AnimateObject(spriteGrid, warlockPointer.First().Position, AnimationNames.WandRaise);
                subEventStack.Push(new WarlockSwapSubEvent(subEventStack, false));

                return;
            }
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

            spriteGrid.UpdatePlayerSprite(spriteGrid.GetObjectSprite(gridPointer.GetPlayerCoord()));
        }
    }
}