using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class PuzzleLevel(ObjectSpriteFactory objectSpriteFactory, TileSpriteFactory tileSpriteFactory, EffectSpriteFactory effectSpriteFactory, LevelFileParser levelFileParser, IAudioManager audioManager, ShaderManager shaderManager, PuzzleLevelLayoutManager gameLayoutManager)
{
    public readonly List<ILevelEvent> EventQueue = [];
    private readonly Stack<ILevelSubEvent> SubEventStack = [];
    public LevelContext Context;
    public LevelState PreviousLevelState;
    public LevelState CurrentLevelState;
    public IAudioManager AudioManager = audioManager;
    public List<LevelState> UndoHistory = [];
    private readonly int UndoHistoryMaxLength = 200;
    public readonly SpriteGrid SpriteGrid = new(objectSpriteFactory, tileSpriteFactory, effectSpriteFactory, shaderManager);
    private readonly int MaxEventsQueued = 2;
    private bool CustomLevelMode = false;
    public ILevelEvent CurrentEvent = new MovePlayerEvent(Directions.East, false);
    private string[] LevelFile;
    public LevelState LevelStart { get; private set; }

    public void Init(int levelIndex)
    {
        UndoHistory.Clear();
        EventQueue.Clear();
        SubEventStack.Clear();

        Context = new()
        {
            RawSpriteWidthPx = 256,
            RawSpriteHeightPx = 256,
            GridScale = 0.25f,
            PuzzleOffsetX = 400,
            PuzzleOffsetY = 50,
            PlayerIsDead = false,
            LevelIsCompleted = false,
            LevelEditorMode = false,
            CustomLevelMode = CustomLevelMode
        };
        string levelFileName;
        if(!Context.CustomLevelMode) levelFileName = FileNames.LevelFileNames[levelIndex];
        else levelFileName = FileNames.CustomLevelFileNames[levelIndex];
        LevelFile = LevelFileParser.ParseLevelFile(levelFileName);
        Context.LevelName = levelFileParser.GetLevelName(LevelFile);
        Context.LevelWidth = levelFileParser.GetLevelWidth(LevelFile);
        Context.LevelHeight = levelFileParser.GetLevelHeight(LevelFile);
        Context.FogOfWar = levelFileParser.GetFogOfWar(LevelFile);

        gameLayoutManager.LevelLayout(Context);
        CurrentLevelState = new LevelState(levelFileParser.CreateGrids(LevelFile), new InventoryManager(), Context);
        SpriteGrid.Init(CurrentLevelState.GridPointer, Context);
        SpriteGrid.FogOfWarInit(CurrentLevelState.GridPointer, Context);
        StartAmbientNoise();
    }

    public void Init(int levelIndex, bool isCustomLevelMode)
    {
        CustomLevelMode = isCustomLevelMode;
        Init(levelIndex);
    }

    public void Init(GridPointer grid, LevelContext context)
    {    
        UndoHistory.Clear();
        SubEventStack.Clear();
        Context = context.Clone();
        Context.LevelEditorMode = true;
        gameLayoutManager.LevelLayout(Context);
        CurrentLevelState = new LevelState(grid, new InventoryManager(), context);
        LevelStart = CurrentLevelState.Clone();
        SpriteGrid.Init(grid, Context);
        StartAmbientNoise();
    }

    public void Update(int dtMs)
    {
        TryExecuteEvent();
        SpriteGrid.Update(dtMs);
    }

    public void Draw(SpriteBatch sb)
    {
        SpriteGrid.Draw(sb);
    }

    public void EnqueueEvent(ILevelEvent levelEvent)
    {
        if (EventQueue.Count < MaxEventsQueued)
        {
            EventQueue.Add(levelEvent);
        }
    }

    public void ToggleFogOverride()
    {
        SpriteGrid.ToggleFogOverride();
    }

    private void TryExecuteEvent()
    {
        if (!SpriteGrid.IsIdle() || Context.PlayerIsDead) return;

        var CurrentEventIsFinished = SubEventStackIsEmpty();
        if (CurrentEventIsFinished) CurrentLevelState.GridPointer.ClearJustMovedObjects();
        if (CurrentEventIsFinished && EventQueue.Count > 0)
        {
            PushCurrentLevelStateHistory();

            CurrentEvent = EventQueue[0];
            EventQueue.RemoveAt(0);

            CurrentEvent.Execute(SpriteGrid, CurrentLevelState.GridPointer, CurrentLevelState.InventoryManager, Context, AudioManager, SubEventStack);
            CurrentEventIsFinished = SubEventStackIsEmpty();
        }

        var maxSubEventsToExecute = 500;
        while (!CurrentEventIsFinished && SpriteGrid.IsIdle() && maxSubEventsToExecute > 0)
        {
            var subEvent = SubEventStack.Pop();
            subEvent.Execute(SpriteGrid, CurrentLevelState.GridPointer, CurrentLevelState.InventoryManager, Context, AudioManager);
            CurrentEventIsFinished = SubEventStackIsEmpty();
            maxSubEventsToExecute--;
        }
    }

    public void Undo()
    {
        var canUndo = UndoHistory.Count > 0;
        if (!canUndo)
        {
            return;
        }
        var top = UndoHistory.Count - 1;
        CurrentLevelState = UndoHistory[top];
        Context = CurrentLevelState.Context;
        UndoHistory.RemoveAt(top);
        SpriteGrid.Init(CurrentLevelState.GridPointer, Context);
        SubEventStack.Clear();
        EventQueue.Clear();

        Context.PlayerIsDead = false;
    }

    public void RestartLevel()
    {
        PushCurrentLevelStateHistory();

        if (!Context.LevelEditorMode)
        {
            CurrentLevelState.GridPointer = levelFileParser.CreateGrids(LevelFile);
        }
        else
        {
            CurrentLevelState = LevelStart.Clone();
        }
        Context.PlayerIsDead = false;
        Context.LightsOn = false;
        CurrentLevelState.InventoryManager = new InventoryManager();
        SpriteGrid.Init(CurrentLevelState.GridPointer, Context);
        SpriteGrid.ResetFog();

        SubEventStack.Clear();
        EventQueue.Clear();
    }

    public void ToggleObjectHide()
    {
        SpriteGrid.ToggleObjectLayerHide();
    }

    public bool SubEventStackIsEmpty()
    {
        return SubEventStack.Count == 0;
    }

    public bool CanQueueEvent()
    {
        return EventQueue.Count < MaxEventsQueued;
    }

    private void PushCurrentLevelStateHistory()
    {
        var clone = CurrentLevelState.Clone();
        if (UndoHistory.Count == 0)
        {
            UndoHistory.Add(clone);
        }
        else if (UndoHistory.Count > 0)
        {
            var last = UndoHistory[UndoHistory.Count - 1];
            if (!CurrentLevelState.Equals(last))
            {
                UndoHistory.Add(CurrentLevelState.Clone());
            }
        }
        if (UndoHistory.Count > UndoHistoryMaxLength) UndoHistory.RemoveAt(0);
    }

    private void StartAmbientNoise()
    {
        AudioManager.StopSongs();
        var gridPointer = CurrentLevelState.GridPointer;
        if(gridPointer.GetTilePointers(TileIds.Water).Count > 0)
        {
            AudioManager.PlaySong(SoundNames.WaterGurgle);
        } 
        else if(gridPointer.GetTilePointers(TileIds.Lava).Count > 0)
        {
            AudioManager.PlaySong(SoundNames.LavaBubble);
        }
    }
}