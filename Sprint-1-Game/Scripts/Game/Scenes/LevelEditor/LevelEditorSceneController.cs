using System;
using System.Collections.Generic;
using Gum.Forms;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;
public class LevelEditorSceneController(SceneManager sceneManager, IInputManager buttonInput, IInputManager mouseInput, IAudioManager audioManager, ITextureAtlas textureAtlas, UIFontAtlas uIFontAtlas, ShaderManager shaderManager) : ISceneController
{

    /*
    TODO: IMPLEMENT DYNAMIC SCALING FOR DIFFERENT LEVEL SIZES
    */
    public int CurrentLevelIndex = 0;
    private LevelContext Context = new()
    {
        RawSpriteWidthPx = 256,
        RawSpriteHeightPx = 256,
    };
    private GridPointer CurrentGrid = new();
    private SpriteGrid SpriteGrid;
    private LevelEditorPalette LevelEditorPalette;
    private LevelNameTextBox LevelNameTextBox;
    private readonly LevelFileParser LevelFileParser = new();
    private readonly LevelEditorGridLayoutManager LevelEditorGridLayoutManager = new();
    
    private readonly ObjectSpriteFactory ObjectSpriteFactory = new(textureAtlas);
    private readonly TileSpriteFactory TileSpriteFactory = new(textureAtlas);
    private readonly EffectSpriteFactory EffectSpriteFactory = new(textureAtlas);
    private LevelEditorHUDPanel HUD = new(uIFontAtlas);
    private LevelConfirmationHUD LevelConfirmationHUD = new(uIFontAtlas);
    private readonly List<GridPointer> UndoHistory = [];
    private readonly List<GridPointer> RedoHistory = [];
    private readonly int UndoHistoryMaxLength = 2000;
    private IBrush Brush;
    private readonly int UndoRedoBufferMs = 400;
    private int UndoBufferTimerMs = 0;
    private int RedoBufferTimeMs = 0;

    public void Init()
    {
        InitLevelEditorGrid();
        InitUI();

        LevelEditorGridLayoutManager.Init((int)HUD.PannelCornerPos.X);
        LevelEditorGridLayoutManager.LevelLayout(Context);
        InitSpriteGrid();

        UndoHistory.Clear();
        UndoHistory.Add(CurrentGrid.Clone());

        Brush = new EraserBrush(mouseInput, SpriteGrid, Context, UndoHistory, RedoHistory);
        Brush.Init(CurrentGrid);

        HUD = new(uIFontAtlas);
        HUD.Init();
    }

    public void Init(int width, int height, string tileType)
    {
        InitUI();

        Context.LevelWidth = width;
        Context.LevelHeight = height;

        LevelEditorGridLayoutManager.Init((int)HUD.PannelCornerPos.X);
        LevelEditorGridLayoutManager.LevelLayout(Context);

        CurrentGrid.Init();

        var tile = LevelFileParser.ProcessTile(tileType, 0, 0);
        var obj = ObjectFactory.CreateEmpty();
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {
                var grid = new Grid()
                {
                    Tile = tile,
                    Object = obj
                };
                CurrentGrid.SetGrid(new Coordinate(i, j), grid);
            }
        }
        
        CurrentGrid.SetObject(new Coordinate(0, 0), ObjectFactory.CreateCornerWall(Directions.North));
        CurrentGrid.SetObject(new Coordinate(width - 1, 0), ObjectFactory.CreateCornerWall(Directions.East));
        CurrentGrid.SetObject(new Coordinate(width - 1, height - 1), ObjectFactory.CreateCornerWall(Directions.South));
        CurrentGrid.SetObject(new Coordinate(0, height - 1), ObjectFactory.CreateCornerWall(Directions.West));

        for (int i = 1; i < width - 1; i++)
        {
            CurrentGrid.SetObject(new Coordinate(i, 0), ObjectFactory.CreateWall(Directions.North));
            CurrentGrid.SetObject(new Coordinate(i, height - 1), ObjectFactory.CreateWall(Directions.South));
        }
        for (int i = 1; i < height - 1; i++)
        {
            CurrentGrid.SetObject(new Coordinate(0, i), ObjectFactory.CreateWall(Directions.West));
            CurrentGrid.SetObject(new Coordinate(width - 1, i), ObjectFactory.CreateWall(Directions.East));
        }
        
        InitSpriteGrid();

        UndoHistory.Clear();
        UndoHistory.Add(CurrentGrid.Clone());

        Brush = new EraserBrush(mouseInput, SpriteGrid, Context, UndoHistory, RedoHistory);
        Brush.Init(CurrentGrid);

        HUD = new(uIFontAtlas);
        HUD.Init();
    }

    public void Init(int index)
    {
        CurrentLevelIndex = index;
        Init();
    }

    public void Init(LevelState levelState)
    {
        CurrentGrid = levelState.GridPointer.Clone();
        Context = levelState.Context.Clone();
        InitUI();

        LevelEditorGridLayoutManager.Init((int)HUD.PannelCornerPos.X);
        LevelEditorGridLayoutManager.LevelLayout(Context);
        InitSpriteGrid();

        UndoHistory.Clear();
        UndoHistory.Add(CurrentGrid.Clone());

        Brush = new EraserBrush(mouseInput, SpriteGrid, Context, UndoHistory, RedoHistory);
        Brush.Init(CurrentGrid);

        HUD = new(uIFontAtlas);
        HUD.Init();
    }

    public void Update(int dtMs)
    {
        SpriteGrid.Update(dtMs);

        if (!LevelNameTextBox.IsFocused())
        {
            UpdateLevelEditorInputs(dtMs);
        } 
        
        if (LevelNameTextBox.CheckAndResetNameConfirmation())
        {
            Save();
        }

        LevelConfirmationHUD.Update(dtMs);
    }

    public void Draw(SpriteBatch sb)
    {
        Brush.Draw(sb);
        SpriteGrid.Draw(sb);
        LevelEditorPalette.ObjectSelectorSpriteGrid.Draw(sb);
        LevelEditorPalette.TileSelectorSpriteGrid.Draw(sb);
        HUD.Draw(sb);
        LevelConfirmationHUD.Draw(sb);
    }

    private void Undo()
    {
        var top = UndoHistory.Count - 1;
        RedoHistory.Add(CurrentGrid);
        CurrentGrid = UndoHistory[top];
        UndoHistory.RemoveAt(top);
        SpriteGrid.Init(CurrentGrid, Context);
        Brush.Init(CurrentGrid);
    }
    private void Redo()
    {
        var top = RedoHistory.Count - 1;
        UndoHistory.Add(CurrentGrid);
        CurrentGrid = RedoHistory[top];
        RedoHistory.RemoveAt(top);
        SpriteGrid.Init(CurrentGrid, Context);
        Brush.Init(CurrentGrid);
    }

    private void Save()
    {
        Context.LevelName = LevelNameTextBox.GetLevelName();
        string message;
        if(LevelConfirmationHUD.IsValidLevel(CurrentGrid, Context))
        {
            LevelFileWriter.WriteLevelFile(CurrentGrid, Context);
            message = "Level Saved Successfully!";
        } else
        {
            message = LevelConfirmationHUD.GetErrorMessage();;
        }

        LevelConfirmationHUD.SetText(message);
        LevelNameTextBox.ClearLevelName();
    }

    private void InitLevelEditorGrid()
    {
        CurrentGrid.Init();
        var levelFileName = FileNames.CustomLevelFileNames[CurrentLevelIndex];
        string[] levelFile = LevelFileParser.ParseLevelFile(levelFileName);
        Context.LevelName = LevelFileParser.GetLevelName(levelFile);
        Context.LevelWidth = LevelFileParser.GetLevelWidth(levelFile);
        Context.LevelHeight = LevelFileParser.GetLevelHeight(levelFile);
        CurrentGrid = LevelFileParser.CreateGrids(levelFile);

    }

    private void InitSpriteGrid()
    {
        SpriteGrid = new(ObjectSpriteFactory, TileSpriteFactory, EffectSpriteFactory, shaderManager);
        SpriteGrid.Init(CurrentGrid, Context);
    }

    private void InitUI()
    {
        Gum.GumService.Default.Root.Children.Clear();
        LevelEditorPalette = new(ObjectSpriteFactory, TileSpriteFactory, EffectSpriteFactory, shaderManager, audioManager, sceneManager);
        LevelEditorPalette.Init();
        LevelEditorPalette.CreateLevelEditorPanel();
        LevelNameTextBox = new();
        LevelNameTextBox.CreateLevelNameTextBox();
        LevelConfirmationHUD = new(uIFontAtlas);
        LevelConfirmationHUD.Init();
    }

    private void UpdateLevelEditorInputs(int dtMs)
    {
        Brush.Update(dtMs);

        var objCoord = Coordinate.Zero;
        var tileCoord = Coordinate.Zero;
        var clickedObjectSelector = mouseInput.IsPressed(InputNames.Select) && LevelEditorMouseCoordinates.TryGetGridCoordinate(mouseInput, LevelEditorPalette.ObjectSelectorContext, out objCoord);
        var clickedTileSelector = mouseInput.IsPressed(InputNames.Select) && LevelEditorMouseCoordinates.TryGetGridCoordinate(mouseInput, LevelEditorPalette.TileSelectorContext, out tileCoord);
        var objNotEmpty = LevelEditorPalette.ObjectSelectorGrid.GetObject(objCoord).Id != ObjectIds.Empty;
        var tileNotEmpty = LevelEditorPalette.TileSelectorGrid.GetTile(tileCoord).Id != TileIds.Empty;
        

        if (UndoHistory.Count > UndoHistoryMaxLength) UndoHistory.RemoveAt(0);

        if (buttonInput.IsPressed(InputNames.ToggleObjectView))
        {
            SpriteGrid.ToggleObjectLayerHide();
        }
        else if (buttonInput.IsPressed(InputNames.EraserBrushMode) || mouseInput.IsPressed(InputNames.EraserBrushMode))
        {
            Brush = new EraserBrush(mouseInput, SpriteGrid, Context, UndoHistory, RedoHistory);
            Brush.Init(CurrentGrid);
        }
        else if (buttonInput.IsPressed(InputNames.ObjectPaintBrushMode) || clickedObjectSelector)
        {
            Brush = new ObjectPaintBrush(buttonInput, mouseInput, audioManager, SpriteGrid, Context, LevelEditorPalette.ObjectSelectorContext, LevelEditorPalette.ObjectSelectorGrid, ObjectSpriteFactory, UndoHistory, RedoHistory);
            Brush.Init(CurrentGrid);
            if(clickedObjectSelector && objNotEmpty) Brush.SetSelection(objCoord);
        }
        else if (buttonInput.IsPressed(InputNames.TileBrushMode) || clickedTileSelector)
        {
            Brush = new TilePaintBrush(buttonInput, mouseInput, audioManager, SpriteGrid, Context, LevelEditorPalette.TileSelectorContext, LevelEditorPalette.TileSelectorGrid, TileSpriteFactory, UndoHistory, RedoHistory);
            Brush.Init(CurrentGrid);
            if(clickedTileSelector && tileNotEmpty) Brush.SetSelection(tileCoord);
        }
        else if (buttonInput.IsPressed(InputNames.Undo) && UndoHistory.Count > 0)
        {
            Undo();
            UndoBufferTimerMs = UndoRedoBufferMs;
        }
        else if (buttonInput.IsHeld(InputNames.Undo) && UndoHistory.Count > 0)
        {
            UndoBufferTimerMs -= dtMs;
            if (UndoBufferTimerMs <= 0) Undo();
        }
        else if (buttonInput.IsPressed(InputNames.Redo) && RedoHistory.Count > 0)
        {
            Redo();
            RedoBufferTimeMs = UndoRedoBufferMs;
        }
        else if (buttonInput.IsHeld(InputNames.Redo) && RedoHistory.Count > 0)
        {
            RedoBufferTimeMs -= dtMs;
            if (RedoBufferTimeMs <= 0) Redo();
        }
        else if (buttonInput.IsPressed(InputNames.CycleBrushLeft))
        {
            Brush.CycleLeft();
        }
        else if (buttonInput.IsPressed(InputNames.CycleBrushRight))
        {
            Brush.CycleRight();
        }
        else if (buttonInput.IsPressed(InputNames.PlayLevel))
        {
            sceneManager.PlayEditorLevel(CurrentGrid, Context);
        }
        else if (buttonInput.IsPressed(InputNames.Save))
        {
            Save();
        }
        if (buttonInput.IsReleased(InputNames.Undo))
        {
            UndoBufferTimerMs = UndoRedoBufferMs;
        }
        if (buttonInput.IsReleased(InputNames.Redo))
        {
            RedoBufferTimeMs = UndoRedoBufferMs;
        }
    }
}