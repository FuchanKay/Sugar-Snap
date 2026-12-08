using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;

namespace Scripts.Game;

public class SnapEvent() : ILevelEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager, Stack<ILevelSubEvent> subEventStack)
    {
        SubEventMethods.AnimateObject(spriteGrid, gridPointer.GetPlayerCoord(), AnimationNames.PlayerSnap);
        audioManager.PlaySound(SoundNames.Snap);

        subEventStack.Push(new EvaluateLevelSubEvent(subEventStack));
        subEventStack.Push(new BlueLizardAttackSubEvent(subEventStack));
        subEventStack.Push(new BombSubEvent(subEventStack));
        subEventStack.Push(new FrogHopSubEvent());
        subEventStack.Push(new FrogHopSubEvent());
        subEventStack.Push(new SeedGrowthSubEvent());
        subEventStack.Push(new BugRotateSubEvent());
        subEventStack.Push(new WarlockSwapSubEvent(subEventStack, true));
        subEventStack.Push(new LightToggleSubEvent());
    }
}