using System.Collections.Generic;
namespace Scripts.Game;

using Scripts.GameComponents;

public class WarlockSwapSubEvent(Stack<ILevelSubEvent> subEventStack, bool doWandRaiseAnimation) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var warlockPointer = gridPointer.GetObjectPointers(ObjectIds.Warlock);
        bool warlockExists = warlockPointer.Count > 0;

        if(warlockExists && doWandRaiseAnimation)
        {
            audioManager.PlaySound(SoundNames.MagicSparkle);
            SubEventMethods.AnimateObject(spriteGrid, warlockPointer[0].Position, AnimationNames.WandRaise);
            subEventStack.Push(new WarlockSwapSubEvent(subEventStack, false));

            return;
        }

        if (warlockExists)
        {
            var warlock = warlockPointer[0];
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