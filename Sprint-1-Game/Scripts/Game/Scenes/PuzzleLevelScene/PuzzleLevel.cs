using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

namespace Scripts.Game;

public class PuzzleLevel(ObjectSpriteFactory objectSpriteFactory, TileSpriteFactory tileSpriteFactory, EffectSpriteFactory effectSpriteFactory, LevelFileParser levelFileParser, IAudioManager audioManager, ShaderManager shaderManager, GameLayoutManager gameLayoutManager)
{
    private readonly List<ILevelEvent> EventQueue = [];
    public LevelContext Context;
    public GridPointer CurrentGridPointer;
    public InventoryManager CurrentInventoryManager;
    public LevelStateHistory LevelStateHistory;
    public IAudioManager AudioManager = audioManager;
    public List<LevelStateHistory> UndoHistory = [];
    private readonly int UndoHistoryMaxLength = 200;
    public readonly SpriteGrid SpriteGrid = new(objectSpriteFactory, tileSpriteFactory, effectSpriteFactory, shaderManager);
    private readonly int MaxEventsQueued = 2;
    private ILevelEvent CurrentEvent = new MovePlayerEvent(Directions.East, false);
    private string[] LevelFile;
    private GridPointer LevelStart;

    public void Init(int levelIndex)
    {
        UndoHistory.Clear();
        EventQueue.Clear();
        CurrentEvent.SubEventStack.Clear();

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
        };

        var levelFileName = FileNames.LevelFileNames[levelIndex];
        LevelFile = LevelFileParser.ParseLevelFile(levelFileName);
        Context.LevelName = levelFileParser.GetLevelName(LevelFile);
        Context.LevelWidth = levelFileParser.GetLevelWidth(LevelFile);
        Context.LevelHeight = levelFileParser.GetLevelHeight(LevelFile);
        Context.FogOfWar = levelFileParser.GetFogOfWar(LevelFile);

        gameLayoutManager.LevelLayout(Context);
        CurrentGridPointer = levelFileParser.CreateGrids(LevelFile);
        SpriteGrid.Init(CurrentGridPointer, Context);
        SpriteGrid.FogOfWarInit();
        CurrentInventoryManager = new InventoryManager();
        LevelStateHistory = new LevelStateHistory(CurrentGridPointer, CurrentInventoryManager);
    }

    public void Init(GridPointer grid, LevelContext context)
    {
        LevelStart = grid.Clone();
        UndoHistory.Clear();
        CurrentEvent.SubEventStack.Clear();
        Context = context;
        Context.LevelEditorMode = true;
        CurrentGridPointer = grid;
        SpriteGrid.Init(CurrentGridPointer, Context);
        CurrentInventoryManager = new InventoryManager();
        LevelStateHistory = new LevelStateHistory(CurrentGridPointer, CurrentInventoryManager);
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

    private void TryExecuteEvent()
    {
        if (!SpriteGrid.IsIdle() || Context.PlayerIsDead) return;

        var CurrentEventIsFinished = CurrentEvent.SubEventStack.Count == 0;
        if (CurrentEventIsFinished) LevelStateHistory.GridPointer.ObjectsJustMoved.Clear();
        if (CurrentEventIsFinished && EventQueue.Count > 0)
        {
            PushCurrentLevelStateHistory();

            CurrentEvent = EventQueue[0];
            EventQueue.RemoveAt(0);

            CurrentEvent.Execute(SpriteGrid, LevelStateHistory.GridPointer, LevelStateHistory.InventoryManager, Context, AudioManager);
            CurrentEventIsFinished = CurrentEvent.SubEventStack.Count == 0;
        }

        var maxSubEventsToExecute = 500;
        while (!CurrentEventIsFinished && SpriteGrid.IsIdle() && maxSubEventsToExecute > 0)
        {
            var subEvent = CurrentEvent.SubEventStack.Pop();
            subEvent.Execute(SpriteGrid, LevelStateHistory.GridPointer, LevelStateHistory.InventoryManager, Context, AudioManager);
            CurrentEventIsFinished = CurrentEvent.SubEventStack.Count == 0;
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
        LevelStateHistory = UndoHistory[top];
        UndoHistory.RemoveAt(top);
        SpriteGrid.Init(LevelStateHistory.GridPointer, Context);
        CurrentEvent.SubEventStack.Clear();
        EventQueue.Clear();

        Context.PlayerIsDead = false;
    }

    public void RestartLevel()
    {
        PushCurrentLevelStateHistory();

        if (!Context.LevelEditorMode)
        {
            LevelStateHistory.GridPointer = levelFileParser.CreateGrids(LevelFile);
        }
        else
        {
            LevelStateHistory.GridPointer = LevelStart.Clone();
        }
        LevelStateHistory.InventoryManager = new InventoryManager();
        SpriteGrid.Init(LevelStateHistory.GridPointer, Context);
        SpriteGrid.FogOfWarInit();

        CurrentEvent.SubEventStack.Clear();
        EventQueue.Clear();
        Context.PlayerIsDead = false;
    }

    public void ToggleObjectHide()
    {
        SpriteGrid.ToggleObjectLayerHide();
    }

    private void PushCurrentLevelStateHistory()
    {
        var clone = LevelStateHistory.Clone();
        UndoHistory.Add(clone);
        if (UndoHistory.Count > UndoHistoryMaxLength) UndoHistory.RemoveAt(0);
    }
}