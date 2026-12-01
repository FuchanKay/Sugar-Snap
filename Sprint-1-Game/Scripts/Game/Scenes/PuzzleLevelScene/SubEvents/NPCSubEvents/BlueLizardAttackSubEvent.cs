using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;
namespace Scripts.Game;

public class BlueLizardAttackSubEvent(Stack<ILevelSubEvent> subEventStack, List<LevelStateHistory> levelStateHistory) : CheckEnemiesAttackSubEvent(subEventStack, levelStateHistory)
{
    public override void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var blueLizards = gridPointer.GetObjectPointers(ObjectIds.BlueLizard);
        foreach (var blueLizard in blueLizards)
        {
            LaserBlastAttack(spriteGrid, gridPointer, blueLizard.Position, EffectIds.BlueLaserBeam, audioManager);
        }
    }
}