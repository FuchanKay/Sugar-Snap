using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using static Scripts.Game.LevelContext;

namespace Scripts.Game;

public class SpriteGrid(ObjectSpriteFactory objectSpriteFactory, TileSpriteFactory tileSpriteFactory, EffectSpriteFactory effectSpriteFactory, ShaderManager shaderManager)
{
    private readonly ObjectSpriteManager ObjectSpriteManager = new();
    private readonly TileSpriteManager TileSpriteManager = new();
    private readonly EffectSpriteManager EffectSpriteManager = new();
    private readonly ShaderManager ShaderManager = shaderManager;
    private readonly FogManager FogManager = new();
    private LevelContext Context;
    private bool HideObjectLayer = false;
    private FogOfWarState FogOfWar;
    private bool FogOfWarOverride = false;
    private float OldGridScale;
    private float OldOffsetX;
    private float OldOffsetY;
    public readonly int PushDuration = 400;
    public readonly int SlideDuration = 300;

    public void Init(GridPointer gridPointer, LevelContext context)
    {
        ObjectSpriteManager.Init(gridPointer, context, objectSpriteFactory);
        TileSpriteManager.Init(gridPointer, context, tileSpriteFactory);
        EffectSpriteManager.Init(context, effectSpriteFactory);
        FogOfWar = context.FogOfWar;
        Context = context;
        OldGridScale = context.GridScale;
        OldOffsetX = context.PuzzleOffsetX;
        OldOffsetY = context.PuzzleOffsetY;
        SetLightedPositions(gridPointer.GetObjectPointers(ObjectIds.Firefly), context.LightsOn);
    }

    public void FogOfWarInit(GridPointer gridPointer, LevelContext context)
    {
        var revealPositions = SubEventMethods.GetListOfObjectPositions(context, gridPointer.GetObjectPointers(ObjectIds.Door));
        var togglePositions = SubEventMethods.GetListOfObjectPositions(context, gridPointer.GetObjectPointers(ObjectIds.Firefly));
        bool leaveTrail = FogOfWar == FogOfWarState.Trail;
        FogManager.Init(ObjectSpriteManager.PlayerSprite, ShaderManager.GetEffect(ShaderEffectNames.FogOfWar), leaveTrail, revealPositions, togglePositions);
    }

    public void SetLightedPositions(List<IObject> objects, bool lightsOn)
    {
        var togglePositions = SubEventMethods.GetListOfObjectPositions(Context, objects);
        FogManager.ToggleLightedPositions(togglePositions, lightsOn);
    }

    public void ResetFog()
    {
        FogManager.ResetExploredArea();
    }

    // OBJECT SPRITE METHODS
    public ISprite GetObjectSprite(Coordinate coord)
    {
        return ObjectSpriteManager.GetObjectSprite(coord);
    }

    public void SetObjectSprite(Coordinate coord, ISprite sprite)
    {
        ObjectSpriteManager.SetObjectSprite(coord, sprite);
    }

    public void SetObjectSprite(Coordinate startCoord, Coordinate targetCoord, ISprite sprite)
    {
        ObjectSpriteManager.SetObjectSprite(startCoord, targetCoord, sprite);
    }

    public void SetNewObjectSprite(Coordinate coord, IObject obj)
    {
        ObjectSpriteManager.SetNewObjectSprite(coord, obj);
    }

    public void RemoveObjectSprite(Coordinate coord)
    {
        ObjectSpriteManager.RemoveObjectSprite(coord);
    }

    public void StartObjectAnimation(Coordinate coord)
    {
        ObjectSpriteManager.StartObjectAnimation(coord);
    }

    // TILE SPRITE METHODS
    public ISprite GetTileSprite(Coordinate coord)
    {
        return TileSpriteManager.GetTileSprite(coord);
    }

    public void SetTileSprite(Coordinate coord, ISprite sprite)
    {
        TileSpriteManager.SetTileSprite(coord, sprite);
    }

    public void SetNewTileSprite(Coordinate coord, ITile tile)
    {
        TileSpriteManager.SetNewTileSprite(coord, tile);
    }

    public void StartTileAnimation(Coordinate coord)
    {
        TileSpriteManager.StartTileAnimation(coord);
    }

    public void AddIterableTileSprite(ITile tile, Coordinate startCoord, Coordinate currentCoord)
    {
        TileSpriteManager.AddIterableTileSprite(tile, startCoord, currentCoord);
    }

    public void StartIterableTile(Coordinate startCoord)
    {
        TileSpriteManager.StartIterableTile(startCoord);
    }

    // EFFECT METHODS
    public void PlayEffect(EffectIds effectId, Coordinate coord)
    {
        EffectSpriteManager.PlayEffect(effectId, coord);
    }

    public Dictionary<Vector2, ISprite> GetEffectSprites()
    {
        return EffectSpriteManager.GetEffectSprites();
    }

    public void RemoveEffect(Coordinate coord)
    {
        EffectSpriteManager.RemoveEffect(coord);
    }

    public void AddIterableEffectSprite(EffectIds effectId, Coordinate startCoord, Coordinate currentCoord, float rotation)
    {
        EffectSpriteManager.AddIterableEffectSprite(effectId, startCoord, currentCoord, rotation);
    }

    public void StartIterableEffect(Coordinate startCoord)
    {
        EffectSpriteManager.StartIterableEffect(startCoord);
    }

    public void Update(int dtMs)
    {
        ObjectSpriteManager.Update(dtMs);
        TileSpriteManager.Update(dtMs);
        EffectSpriteManager.Update(dtMs);
        if(FogOfWar != FogOfWarState.None) FogManager.Update(ObjectSpriteManager.PlayerSprite);
    }

    public void UpdatePlayerSprite(ISprite playerSprite)
    {
        ObjectSpriteManager.PlayerSprite = playerSprite;
    }

    public void Draw(SpriteBatch sb)
    {
        TileSpriteManager.Draw(sb);
        if (!HideObjectLayer) ObjectSpriteManager.Draw(sb);
        EffectSpriteManager.Draw(sb);
        if(!FogOfWarOverride && FogOfWar != FogOfWarState.None) FogManager.Draw(sb);
    }

    public bool IsIdle()
    {
        bool animObjEmpty = ObjectSpriteManager.NonIdleObjectSprites.Count == 0;
        bool animTileEmpty = TileSpriteManager.NonIdleTileSprites.Count == 0;
        bool animEffectsEmpty = EffectSpriteManager.AnimatingEffectSprites.Count == 0;

        bool iteratingEffectsEmpty = EffectSpriteManager.IteratingEffectSprites.Count == 0;
        bool iteratingTilesEmpty = TileSpriteManager.IteratingTileSprites.Count == 0;

    return animObjEmpty && animTileEmpty && animEffectsEmpty && iteratingEffectsEmpty && iteratingTilesEmpty;
    }

    public void ToggleObjectLayerHide()
    {
        HideObjectLayer = !HideObjectLayer;
    }

    public void ToggleFogOverride()
    {
        FogOfWarOverride = !FogOfWarOverride;
    }

    public static Vector2 CalculateLiteralPos(LevelContext context, Coordinate coord)
    {
        var spriteCenteringOffsetX = (int)(context.GridWidth * 0.5);
        var spriteCenteringOffsetY = (int)(context.GridHeight * 0.5);
        var spriteX = context.GridWidth * coord.X + context.PuzzleOffsetX + spriteCenteringOffsetX;
        var spriteY = context.GridHeight * coord.Y + context.PuzzleOffsetY + spriteCenteringOffsetY;

        return new Vector2(spriteX, spriteY);
    }

    public void ResizeSprites(LevelContext context, GridPointer gridPointer)
    {
        var ratio = Context.GridScale / OldGridScale;
        ObjectSpriteManager.ResizeSprites(ratio, OldOffsetX, OldOffsetY, Context.PuzzleOffsetX, Context.PuzzleOffsetY);
        TileSpriteManager.ResizeSprites(ratio, OldOffsetX, OldOffsetY, Context.PuzzleOffsetX, Context.PuzzleOffsetY);
        EffectSpriteManager.ResizeSprites(ratio, OldOffsetX, OldOffsetY, Context.PuzzleOffsetX, Context.PuzzleOffsetY);
        OldGridScale = Context.GridScale;
        OldOffsetX = Context.PuzzleOffsetX;
        OldOffsetY = Context.PuzzleOffsetY;
        var revealPositions = SubEventMethods.GetListOfObjectPositions(context, gridPointer.GetObjectPointers(ObjectIds.Door));
        var togglePositions = SubEventMethods.GetListOfObjectPositions(context, gridPointer.GetObjectPointers(ObjectIds.Firefly));
        FogManager.ResizeFog(revealPositions, togglePositions);
    }
}