using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;

namespace Scripts.Game;

public class SnapEvent() : ILevelEvent
{
    public Stack<ILevelSubEvent> SubEventStack { get; } = [];
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        SubEventStack.Push(new EvaluateLevelSubEvent(SubEventStack));

        var bombCoords = gridPointer.GetObjectPointers(ObjectIds.Bomb).Keys.ToList();
        var timedBombCoords = gridPointer.GetObjectPointers(ObjectIds.TimedBomb).Keys.ToList();

        SubEventStack.Push(new BlueLizardAttackSubEvent(SubEventStack));
        SubEventStack.Push(new BombSnapSubEvent(bombCoords, SubEventStack));
        SubEventStack.Push(new TimedBombSnapSubEvent(timedBombCoords, SubEventStack));
        SubEventStack.Push(new FrogHopSubEvent());
        SubEventStack.Push(new FrogHopSubEvent());
        SubEventStack.Push(new SeedGrowthSubEvent());
        SubEventStack.Push(new BugRotateSubEvent());
        SubEventStack.Push(new WarlockSwapSubEvent());
        SubEventStack.Push(new SnapAnimationSubEvent());
    }
}