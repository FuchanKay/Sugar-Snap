using System.Collections.Generic;
namespace Scripts.Game;

using Scripts.GameComponents;

public class BombExplosionSubEvent(List<IObject> bombs, Stack<ILevelSubEvent> subEventStack) : ILevelSubEvent
{
    protected List<IObject> Bombs = bombs;
    public virtual void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        foreach (var bomb in Bombs)
        {
            ExplodeBomb(bomb.Position, spriteGrid, gridPointer, context, audioManager);
        }
    }

    protected void ExplodeBomb(Coordinate bombCoord, SpriteGrid spriteGrid, GridPointer gridPointer, LevelContext context, IAudioManager audioManager)
    {
        gridPointer.SetObject(bombCoord, ObjectFactory.CreateEmpty());
        spriteGrid.RemoveObjectSprite(bombCoord);
        spriteGrid.PlayEffect(EffectIds.Explosion, bombCoord);
        audioManager.PlaySound(SoundNames.Explosion);

        const int explosionRadius = 1;
        for (int x = -explosionRadius; x <= explosionRadius; x++)
        {
            for (int y = -explosionRadius; y <= explosionRadius; y++)
            {
                var targetCoord = new Coordinate(bombCoord.X + x, bombCoord.Y + y);
                var targetObj = gridPointer.GetObject(targetCoord);

                if (targetObj.Id == ObjectIds.Player)
                {
                    subEventStack.Push(new PlayerDeathSubEvent(EffectIds.PlayerDeath));
                }
                else if (targetObj is IEnemy)
                {
                    subEventStack.Push(new EnemyDamageSubEvent(targetCoord, EffectIds.EnemyDeath));
                }
                else if (targetObj is IDestructible)
                {
                    gridPointer.SetObject(targetCoord, ObjectFactory.CreateEmpty());
                    spriteGrid.RemoveObjectSprite(targetCoord);
                }
            }
        }
    }
}