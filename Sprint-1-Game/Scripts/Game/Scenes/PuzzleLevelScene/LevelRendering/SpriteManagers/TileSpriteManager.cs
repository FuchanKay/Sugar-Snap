using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class TileSpriteManager
{
    public readonly Dictionary<Vector2, ISprite> TileSprites = [];
    public readonly List<ISprite> NonIdleTileSprites = [];
    public readonly Dictionary<Vector2, List<ISprite>> IterableTileSprites = [];
    public readonly List<List<ISprite>> IteratingTileSprites = [];
    private int IterableTimer;
    private LevelContext Context;
    private TileSpriteFactory TileSpriteFactory;

    public void Init(GridPointer gridPointer, LevelContext context, TileSpriteFactory tileSpriteFactory)
    {
        Context = context;
        TileSpriteFactory = tileSpriteFactory;

        TileSprites.Clear();
        NonIdleTileSprites.Clear();
        IterableTileSprites.Clear();
        IteratingTileSprites.Clear();

        for (int y = 0; y < context.LevelHeight; y++)
        {
            for (int x = 0; x < context.LevelWidth; x++)
            {
                var coord = new Coordinate(x, y);

                var grid = gridPointer.GetGrid(coord);
                var tile = grid.Tile;

                var spriteCoord = SpriteGrid.CalculateLiteralPos(context, coord);

                TileSprites.Add(spriteCoord, tileSpriteFactory.CreateTileSprite(tile, spriteCoord, context));
            }
        }
    }
    public ISprite GetTileSprite(Coordinate coord)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord);
        if (!TileSprites.TryGetValue(realCoord, out var sprite))
        {
            throw new ArgumentException("Grid could not be found");
        }
        return sprite;
    }

    public void SetTileSprite(Coordinate coord, ISprite sprite)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord);

        sprite.CurrentPosition = realCoord;
        sprite.SetTargetPosition(realCoord);

        TileSprites.Remove(realCoord);
        TileSprites.Add(realCoord, sprite);
    }

    public void SetNewTileSprite(Coordinate coord, ITile tile)
    {
        var realCoord = SpriteGrid.CalculateLiteralPos(Context, coord); ;

        TileSprites.Remove(realCoord);
        var newSprite = TileSpriteFactory.CreateTileSprite(tile, realCoord, Context);
        TileSprites[realCoord] = newSprite;
    }

    public void StartTileAnimation(Coordinate coord)
    {
        var sprite = GetTileSprite(coord);

        NonIdleTileSprites.Add(sprite);
    }

    public void AddIterableTileSprite(ITile tile, Coordinate startCoord, Coordinate currentCoord)
    {
        var realStartCoord = SpriteGrid.CalculateLiteralPos(Context, startCoord); ;
        var realCurrentCoord = SpriteGrid.CalculateLiteralPos(Context, currentCoord);

        var sprite = TileSpriteFactory.CreateTileSprite(tile, realCurrentCoord, Context);

        if (!IterableTileSprites.TryGetValue(realStartCoord, out var spriteList))
        {
            spriteList = [];
            IterableTileSprites.Add(realStartCoord, spriteList);
        }

        spriteList.Add(sprite);
    }

    public void StartIterableTile(Coordinate startCoord)
    {
        var realStartCoord = SpriteGrid.CalculateLiteralPos(Context, startCoord);

        var spriteList = IterableTileSprites[realStartCoord];
        IterableTileSprites.Remove(realStartCoord);

        IteratingTileSprites.Add(spriteList);
    }

    public void Update(int dtMs)
    {
        IterableTimer++;
        UpdateNonIdleAnimations(dtMs);
        UpdateIdleTiles(dtMs);
        if (IterableTimer % 4 == 0)
        {
            UpdateIterableTiles();
        }
    }

    public void Draw(SpriteBatch sb)
    {
        foreach (var coordAndTileSprite in TileSprites)
        {
            var tileSprite = coordAndTileSprite.Value;
            tileSprite.Draw(sb);
        }
    }

    public void ResizeSprites(float ratio, float oldOffsetX, float oldOffsetY, float newOffsetX, float newOffsetY)
    {
        var tilesList = new Dictionary<Vector2, ISprite>(TileSprites);
        foreach(var sprite in tilesList.Values)
        {
            TileSprites.Remove(sprite.CurrentPosition);
            sprite.ResizeSprite(ratio, oldOffsetX, oldOffsetY, newOffsetX, newOffsetY);
            TileSprites.Add(sprite.CurrentPosition, sprite);
        }

        var iterablesList = new Dictionary<Vector2, List<ISprite>>(IterableTileSprites);
        foreach(var pair in iterablesList)
        {
            var list = pair.Value;
            var startPos = pair.Key;
            foreach(var sprite in list)
            {
                sprite.ResizeSprite(ratio, oldOffsetX, oldOffsetY, newOffsetX, newOffsetY);
            }
            IterableTileSprites.Remove(startPos);

            startPos.X = newOffsetX + (startPos.X - oldOffsetX) * ratio;
            startPos.Y = newOffsetY + (startPos.Y - oldOffsetY) * ratio;

            IterableTileSprites.Add(startPos, list);
        }

        var iteratingList = new List<List<ISprite>>(IteratingTileSprites);
        foreach(var list in iteratingList)
        {
            foreach(var sprite in list)
            {
                sprite.ResizeSprite(ratio, oldOffsetX, oldOffsetY, newOffsetX, newOffsetY);
            }
        }
    }

    private void UpdateNonIdleAnimations(int dtMs)
    {
        foreach (var sprite in NonIdleTileSprites)
        {
            TileSprites.Remove(sprite.CurrentPosition);
            sprite.Update(dtMs);
            TileSprites[sprite.CurrentPosition] = sprite;
        }
        var finishedSprites = NonIdleTileSprites.FindAll(sprite => sprite.IsFinished);
        ResetToIdle(finishedSprites);
    }

    private void UpdateIdleTiles(int dtMs)
    {
        foreach (var sprite in TileSprites.Values)
        {
            if(NonIdleTileSprites.Contains(sprite)) continue;
            sprite.Update(dtMs);
        }
    }

    private void ResetToIdle(List<ISprite> finishedSprites)
    {
        foreach (var sprite in finishedSprites)
        {
            NonIdleTileSprites.Remove(sprite);

            ISprite idleSprite;
            if(sprite.IdleName.Contains('-'))
            {
                idleSprite = sprite.ConvertToAnimated(sprite.IdleName);
            } else
            {
                idleSprite = sprite.ConvertToStatic(sprite.IdleName);
            }

            TileSprites[idleSprite.CurrentPosition] = idleSprite;
        }
        finishedSprites.Clear();
    }

    private void UpdateIterableTiles()
    {
        foreach (var spriteList in IteratingTileSprites)
        {
            var sprite = spriteList[0];
            spriteList.Remove(sprite);

            TileSprites.Remove(sprite.CurrentPosition);
            TileSprites[sprite.CurrentPosition] = sprite;
        }
        var finishedIterables = IteratingTileSprites.RemoveAll(spriteList => spriteList.Count == 0);
    }
}