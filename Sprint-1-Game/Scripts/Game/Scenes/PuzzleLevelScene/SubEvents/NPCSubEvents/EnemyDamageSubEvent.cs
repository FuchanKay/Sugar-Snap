using System.Linq;
using Scripts.GameComponents;
namespace Scripts.Game;

public class EnemyDamageSubEvent(Coordinate enemyCoord, EffectIds effectId) : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var obj = gridPointer.GetObject(enemyCoord);
        if (!gridPointer.EnemyReferences.Contains(obj)) return;
        
        var enemy = obj as IEnemy;
        enemy.Health--;
        if (enemy.Health == 0)
        {
            audioManager.PlaySound(SoundNames.Death);
            KillEnemy(spriteGrid, gridPointer, effectId);
        }
    }

    private void KillEnemy(SpriteGrid spriteGrid, GridPointer gridPointer, EffectIds effectId)
    {
        spriteGrid.PlayEffect(effectId, enemyCoord);
        var doorPointers = gridPointer.GetObjectPointers(ObjectIds.Door);
        var door = doorPointers.First() as DoorObject;
        bool closedDoorExists = doorPointers.Count > 0 && !door.IsOpen;
        if (gridPointer.EnemyReferences.Count == 1 && closedDoorExists)
        {
            var obj = ObjectFactory.CreateKey();
            gridPointer.SetObject(enemyCoord, obj);
            spriteGrid.SetNewObjectSprite(enemyCoord, obj);
        }
        else
        {
            gridPointer.SetObject(enemyCoord, ObjectFactory.CreateEmpty());
            spriteGrid.RemoveObjectSprite(enemyCoord);
        }
    }
}