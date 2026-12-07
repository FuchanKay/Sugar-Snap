using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;

namespace Scripts.Game;

public class SnapEvent() : ILevelEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager, Stack<ILevelSubEvent> subEventStack)
    {
        subEventStack.Push(new EvaluateLevelSubEvent(subEventStack));

        var bombs = gridPointer.GetObjectPointers(ObjectIds.Bomb);
        var timedBombs = gridPointer.GetObjectPointers(ObjectIds.TimedBomb);

        subEventStack.Push(new BlueLizardAttackSubEvent(subEventStack));
        subEventStack.Push(new BombSnapSubEvent(bombs, subEventStack));
        subEventStack.Push(new TimedBombSnapSubEvent(timedBombs, subEventStack));
        subEventStack.Push(new FrogHopSubEvent());
        subEventStack.Push(new FrogHopSubEvent());
        subEventStack.Push(new SeedGrowthSubEvent());
        subEventStack.Push(new BugRotateSubEvent());
        subEventStack.Push(new WarlockSwapSubEvent());
        subEventStack.Push(new SnapAnimationSubEvent());
    }
}