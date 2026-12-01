using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;
namespace Scripts.Game;

public class SnapEvent() : ILevelEvent
{
    public Stack<ILevelSubEvent> SubEventStack { get; } = [];
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager, List<LevelStateHistory> levelStateHistory)
    {
        SubEventStack.Push(new EvaluateLevelSubEvent(SubEventStack, levelStateHistory));

        var bombs = gridPointer.GetObjectPointers(ObjectIds.Bomb);
        var timedBombs = gridPointer.GetObjectPointers(ObjectIds.TimedBomb);

        SubEventStack.Push(new BlueLizardAttackSubEvent(SubEventStack, levelStateHistory));
        SubEventStack.Push(new BombSnapSubEvent(bombs, SubEventStack));
        SubEventStack.Push(new TimedBombSnapSubEvent(timedBombs, SubEventStack));
        SubEventStack.Push(new FrogHopSubEvent());
        SubEventStack.Push(new FrogHopSubEvent());
        SubEventStack.Push(new SeedGrowthSubEvent());
        SubEventStack.Push(new BugRotateSubEvent());
        SubEventStack.Push(new WarlockSwapSubEvent());
        SubEventStack.Push(new SnapAnimationSubEvent());
    }
}