using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class ObjectSpriteManager
{
    public readonly Dictionary<Vector2, ISprite> ObjectSprites = [];
    public ISprite PlayerSprite;
    public readonly List<ISprite> NonIdleObjectSprites = [];
    private LevelContext Context;
    private ObjectSpriteFactory ObjectSpriteFactory;
    private bool ShouldReset = true;

    public void Init(GridPointer gridPointer, LevelContext context, ObjectSpriteFactory objectSpriteFactory)
    {
        Context = context;
        ObjectSpriteFactory = objectSpriteFactory;
        ShouldReset = true;

        ObjectSprites.Clear();
        NonIdleObjectSprites.Clear();

        for (int y = 0; y < context.LevelHeight; y++)
        {
            for (int x = 0; x < context.LevelWidth; x++)
            {
                var coord = new Coordinate(x, y);

                var grid = gridPointer.GetGrid(coord);
                var obj = grid.Object;

                var spriteCoord = SpriteGrid.CalculateLiteralPos(context, coord);

                if (obj.Id != ObjectIds.Empty)
                {
                    var objectSprite = objectSpriteFactory.CreateObjectSprite(obj, spriteCoord, context);
                    ObjectSprites.Add(spriteCoord, objectSprite);
                    if(obj.Id == ObjectIds.Player) PlayerSprite = objectSprite;
                }
            }
        }
    }

    public ISprite GetObjectSprite(Coordinate coord)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord);
        if (!ObjectSprites.TryGetValue(realCoord, out var sprite))
        {
            throw new ArgumentException("Grid could not be found");
        }
        return sprite;
    }

    public void SetObjectSprite(Coordinate coord, ISprite sprite)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord);

        sprite.CurrentPosition = realCoord;
        sprite.SetTargetPosition(realCoord);

        ObjectSprites.Remove(realCoord);
        ObjectSprites.Add(realCoord, sprite);
    }

    public void SetObjectSprite(Coordinate startCoord, Coordinate targetCoord, ISprite sprite)
    {
        var realStartCoord = SpriteGrid.CalculateLiteralPos(Context, startCoord);
        var realTargetCoord = SpriteGrid.CalculateLiteralPos(Context, targetCoord);

        sprite.CurrentPosition = realStartCoord;
        sprite.SetTargetPosition(realTargetCoord);

        ObjectSprites.Remove(realStartCoord);
        ObjectSprites.Add(realStartCoord, sprite);
    }

    public void SetNewObjectSprite(Coordinate coord, IObject obj)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord);
        ObjectSprites.Remove(realCoord);
        var newSprite = ObjectSpriteFactory.CreateObjectSprite(obj, realCoord, Context);
        ObjectSprites[realCoord] = newSprite;
    }

    public void RemoveObjectSprite(Coordinate coord)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord);
        ObjectSprites.Remove(realCoord);
    }

    public void StartObjectAnimation(Coordinate coord)
    {
        var sprite = GetObjectSprite(coord);
        NonIdleObjectSprites.Add(sprite);
    }

    public void Update(int dtMs)
    {
        UpdateNonIdleAnimations(dtMs);
        UpdateIdleObjects(dtMs);
    }

    public void Draw(SpriteBatch sb)
    {
        foreach (var coordAndObjSprite in ObjectSprites)
        {
            var objectSprite = coordAndObjSprite.Value;
            objectSprite.Draw(sb);
        }
    }

    public void ResizeSprites(float ratio, float oldOffsetX, float oldOffsetY, float newOffsetX, float newOffsetY)
    {
        var iteratingList = new Dictionary<Vector2, ISprite>(ObjectSprites);
        foreach(var sprite in iteratingList.Values)
        {
            ObjectSprites.Remove(sprite.CurrentPosition);
            sprite.ResizeSprite(ratio, oldOffsetX, oldOffsetY, newOffsetX, newOffsetY);
            ObjectSprites.Add(sprite.CurrentPosition, sprite);
        }
    }

    private void UpdateIdleObjects(int dtMs)
    {
        foreach(var sprite in ObjectSprites.Values)
        {
            if(NonIdleObjectSprites.Contains(sprite)) continue;
            sprite.Update(dtMs);
        }
    }

    private void UpdateNonIdleAnimations(int dtMs)
    {
        foreach (var sprite in NonIdleObjectSprites)
        {
            var isPlayer = sprite.CurrentPosition == PlayerSprite.CurrentPosition;

            ObjectSprites.Remove(sprite.CurrentPosition);
            sprite.Update(dtMs);

            if (isPlayer) PlayerSprite = sprite;

            if(!ObjectSprites.TryAdd(sprite.CurrentPosition, sprite))
            {
                ShouldReset = false;
            }
        }
        var finishedSprites = NonIdleObjectSprites.FindAll(sprite => sprite.IsFinished);
        if(ShouldReset) ResetToIdle(finishedSprites);
        NonIdleObjectSprites.RemoveAll(sprite => sprite.IsFinished);
    }

    private void ResetToIdle(List<ISprite> finishedSprites)
    {
        foreach (var sprite in finishedSprites)
        {
            ISprite idleSprite;
            if(sprite.IdleName.Contains('-'))
            {
                idleSprite = sprite.ConvertToAnimated(sprite.IdleName);
            } else
            {
                idleSprite = sprite.ConvertToStatic(sprite.IdleName);
            }

            ObjectSprites[idleSprite.CurrentPosition] = idleSprite;
        }
    }
}