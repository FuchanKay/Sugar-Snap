using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Scripts.GameComponents;
namespace Scripts.Game;

public class RemoveLasersSubEvent() : ILevelSubEvent
{
    public void Execute(SpriteGrid spriteGrid, GridPointer gridPointer, InventoryManager inventoryManager, LevelContext context, IAudioManager audioManager)
    {
        var effectSprites = spriteGrid.GetEffectSprites();
        var iteratingList = new Dictionary<Vector2, ISprite>(effectSprites);
        foreach (var pair in iteratingList)
        {
            var sprite = pair.Value;
            if (sprite.IdleName == RegionNames.LaserBeam) effectSprites.Remove(pair.Key);
        }

        var redLizards = gridPointer.GetObjectPointers(ObjectIds.RedLizard);
        var blueLizards = gridPointer.GetObjectPointers(ObjectIds.BlueLizard);
        List<IObject> allLizards = [.. redLizards, .. blueLizards];

        foreach (var lizard in allLizards)
        {
            var lizardSprite = spriteGrid.GetObjectSprite(lizard.Position);
            lizardSprite.SetState(RegionNames.ToIdleRegionName(lizard.Direction));
            lizardSprite.IdleName = RegionNames.ToIdleRegionName(lizard.Direction);
        }
    }
}