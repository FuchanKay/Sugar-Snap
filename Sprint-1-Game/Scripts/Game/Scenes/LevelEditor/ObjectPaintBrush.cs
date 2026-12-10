using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class ObjectPaintBrush(IInputManager buttonInput, IInputManager mouseInput, IAudioManager audioManager, SpriteGrid spriteGrid, LevelContext context, LevelContext objectGridContext, GridPointer objectSelectorGrid, ObjectSpriteFactory objectSpriteFactory, List<GridPointer> undoHistory, List<GridPointer> redoHistory) : IBrush
{
    private static readonly IObject[] ObjectPalette = [
        ObjectFactory.CreateBat(),
        ObjectFactory.CreateBlueLizard(Directions.North),
        ObjectFactory.CreateBomb(),
        ObjectFactory.CreateClosedDoor(),
        ObjectFactory.CreateCornerWall(Directions.North),
        ObjectFactory.CreateDefaultRock(),
        ObjectFactory.CreateFrog(),
        ObjectFactory.CreateInvertedCornerWall(Directions.North),
        ObjectFactory.CreateKey(),
        ObjectFactory.CreateOpenDoor(),
        ObjectFactory.CreatePlayer(),
        ObjectFactory.CreatePumpkin(),
        ObjectFactory.CreatePumpkinSeed(),
        ObjectFactory.CreateRedLizard(Directions.North),
        ObjectFactory.CreateSkeleton(),
        ObjectFactory.CreateStandaloneWall(Directions.North),
        ObjectFactory.CreateSingleStandaloneWall(Directions.North),
        ObjectFactory.CreateStandaloneWallCap(Directions.North),
        ObjectFactory.CreateStandaloneWallConnector(Directions.North),
        ObjectFactory.CreateStandaloneWallCorner(Directions.North),
        ObjectFactory.CreateTimedBomb(),
        ObjectFactory.CreateTopOfWall(Directions.North),
        ObjectFactory.CreateVineSeed(Directions.North),
        ObjectFactory.CreateWall(Directions.North),
        ObjectFactory.CreateWarlock(),
        ObjectFactory.CreateZombie()
    ];
    private IObject CurrentObject;
    private ISprite CurrentObjectSprite;
    private int ObjectIndex = 0;
    private GridPointer Grid;

    public void Init(GridPointer grid)
    {
        Grid = grid;
        CurrentObject = ObjectPalette[ObjectIndex].Clone();
        CurrentObjectSprite = objectSpriteFactory.CreateObjectSprite(CurrentObject, new Vector2(0, 0), context);
    }

    public void Update(int dtMs)
    {
        if (buttonInput.IsPressed(InputNames.RotatePaintBrush) && CurrentObject is IRotatable)
        {
            CurrentObject.Direction = Utilities.RotateClockwise(CurrentObject.Direction);
            CurrentObjectSprite.Rotation = Utilities.ToRadians(CurrentObject.Direction);
        }
        if (mouseInput.IsHeld(InputNames.Select)
            && LevelEditorMouseCoordinates.TryGetGridCoordinate(mouseInput, context, out var coord))
        {
            var obj = Grid.GetObject(coord);
            var shouldChange = obj.Id != CurrentObject.Id || obj.Direction != CurrentObject.Direction || obj.RegionName != CurrentObject.RegionName;
            if (shouldChange)
            {
                redoHistory.Clear();
                undoHistory.Add(Grid.Clone());
                var placedObject = CurrentObject.Clone();
                Grid.SetObject(coord, placedObject);
                spriteGrid.SetNewObjectSprite(coord, placedObject);
            }
        } else if (mouseInput.IsHeld(InputNames.Select) 
            && LevelEditorMouseCoordinates.TryGetGridCoordinate(mouseInput, objectGridContext, out var objCoord) && objectSelectorGrid.GetObject(objCoord).Id != ObjectIds.Empty) 
        {
            CurrentObject = objectSelectorGrid.GetObject(objCoord);
            CurrentObjectSprite = objectSpriteFactory.CreateObjectSprite(CurrentObject, new Vector2(0, 0), context);
            audioManager.PlaySound(SoundNames.Pickup);
        }
    }

    public void Draw(SpriteBatch sb)
    {
        if (LevelEditorMouseCoordinates.TryGetGridCoordinate(mouseInput, context, out var mouseCoord))
        {
            var literalPosition = SpriteGrid.CalculateLiteralPos(context, mouseCoord);
            CurrentObjectSprite.CurrentPosition = literalPosition;
        }
        else
        {
            CurrentObjectSprite.CurrentPosition = new Vector2(mouseInput.MousePositionX, mouseInput.MousePositionY);
        }
        CurrentObjectSprite.LayerDepth = 1.0f;
        CurrentObjectSprite.Draw(sb);
    }

    public void CycleRight()
    {
        ObjectIndex++;
        if (ObjectIndex >= ObjectPalette.Length) ObjectIndex = 0;
        CurrentObject = ObjectPalette[ObjectIndex].Clone();
        CurrentObjectSprite = objectSpriteFactory.CreateObjectSprite(CurrentObject, new Vector2(0, 0), context);
    }

    public void CycleLeft()
    {
        ObjectIndex--;
        if (ObjectIndex < 0) ObjectIndex = ObjectPalette.Length - 1;
        CurrentObject = ObjectPalette[ObjectIndex].Clone();
        CurrentObjectSprite = objectSpriteFactory.CreateObjectSprite(CurrentObject, new Vector2(0, 0), context);
    }

    public void SetSelection(Coordinate coord)
    {
        var obj = objectSelectorGrid.GetObject(coord);
        CurrentObject = obj.Clone();
        CurrentObjectSprite = objectSpriteFactory.CreateObjectSprite(CurrentObject, new Vector2(0, 0), context);
    }
}