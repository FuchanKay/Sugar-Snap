using System.Collections.Generic;
using System.Linq;
using Scripts.GameComponents;
namespace Scripts.Game;

public class BlueLizardAttackSubEvent(Stack<ILevelSubEvent> subEventStack) : CheckEnemiesAttackSubEvent(subEventStack)
{
    public override void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var lizardCoords = gridPointer.GetObjectPointers(ObjectIds.BlueLizard).Keys.ToList();
        foreach (var lizardCoord in lizardCoords)
        {
            LaserBlastAttack(spriteGrid, gridPointer, lizardCoord, EffectIds.BlueLaserBeam, audioManager);
        }
    }
}