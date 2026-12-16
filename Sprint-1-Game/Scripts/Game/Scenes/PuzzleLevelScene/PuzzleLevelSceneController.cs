using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum;
using Gum.Managers;
using Gum.Wireframe;
using GUMProject.Screens;

namespace Scripts.Game;

public class PuzzleLevelSceneController(SceneManager sceneManager, IInputManager buttonInput, IAudioManager audioManager, ShaderManager shaderManager, ITextureAtlas textureAtlas, UIFontAtlas uIFontAtlas, GameWindow window, GameClock gameClock) : ISceneController
{
    private PuzzleLevel Level;
    private LevelFileParser LevelFileParser;
    private readonly ObjectSpriteFactory ObjectSpriteFactory = new(textureAtlas);
    private readonly TileSpriteFactory TileSpriteFactory = new(textureAtlas);
    private readonly EffectSpriteFactory EffectSpriteFactory = new(textureAtlas);
    private PuzzleLevelLayoutManager GameLayoutManager = new();
    private readonly IAudioManager AudioManager = audioManager;
    private readonly ShaderManager ShaderManager = shaderManager;
    private ILevelTransition LevelTransition;
    public int CurrentLevelIndex = 0;
    private readonly int MovementInputBufferMs = 200;
    private readonly (string Primary, string Alternate, Directions Direction, int BufferTimer)[] DirectionalInputs =
    [
        (InputNames.MoveNorth, InputNames.MoveNorthAlt, Directions.North, 200),
        (InputNames.MoveEast, InputNames.MoveEastAlt, Directions.East, 200),
        (InputNames.MoveSouth, InputNames.MoveSouthAlt, Directions.South, 200),
        (InputNames.MoveWest, InputNames.MoveWestAlt, Directions.West, 200)
    ];
    // Loading a SpriteFont Description using the content pipeline
    private GraphicalUiElement Screen;
    private UIFont DeathMessage = new(uIFontAtlas);

    public void Init()
    {
        GumService.Default.Root.Children.Clear();
        GameLayoutManager.Init(window);
        LevelFileParser = new LevelFileParser();
        Level = new PuzzleLevel(ObjectSpriteFactory, TileSpriteFactory, EffectSpriteFactory, LevelFileParser, AudioManager, ShaderManager, GameLayoutManager);
        Level.Init(CurrentLevelIndex);
        LevelTransition = new WipeTransition(Level);
        Screen = ObjectFinder.Self.GumProjectSave.Screens[0].ToGraphicalUiElement();
        Screen.AddToRoot();
        InitDeathMessage();   
    }

    public void Init(int levelIndex, bool isCustomLevelMode)
    {
        CurrentLevelIndex = levelIndex;
        GumService.Default.Root.Children.Clear();
        GameLayoutManager.Init(window);
        LevelFileParser = new LevelFileParser();
        Level = new PuzzleLevel(ObjectSpriteFactory, TileSpriteFactory, EffectSpriteFactory, LevelFileParser, AudioManager, ShaderManager, GameLayoutManager);
        Level.Init(CurrentLevelIndex, isCustomLevelMode);
        LevelTransition = new WipeTransition(Level);
        Screen = ObjectFinder.Self.GumProjectSave.Screens[0].ToGraphicalUiElement();
        Screen.AddToRoot();
        InitDeathMessage();
    }

    public void Init(GridPointer grid, LevelContext context)
    {
        GumService.Default.Root.Children.Clear();
        GameLayoutManager.Init(window);
        Level = new PuzzleLevel(ObjectSpriteFactory, TileSpriteFactory, EffectSpriteFactory, LevelFileParser, AudioManager, ShaderManager, GameLayoutManager);
        Level.Init(grid, context);
        LevelTransition = new WipeTransition(Level);
        Screen = ObjectFinder.Self.GumProjectSave.Screens[0].ToGraphicalUiElement();
        Screen.AddToRoot();
        InitDeathMessage();
    }

    public void Update(int dtMs)
    {
        if (LevelTransition.IsActive)
        {
            LevelTransition.Update(dtMs);
            Level.EventQueue.Clear();
            Level.Update(dtMs);
            return;
        }
        else if (sceneManager.SceneTransition.IsActive)
        {
            Level.EventQueue.Clear();
            Level.Update(dtMs);
            return;
        }
        if (CheckDirectionalInput(dtMs, out var direction))
        {
            var lockMove = buttonInput.IsHeld(InputNames.LShift);
            Level.EnqueueEvent(new MovePlayerEvent(direction, lockMove));
        }
        else if (buttonInput.IsPressed(InputNames.ChangeLevel) && !Level.Context.LevelEditorMode && !Level.Context.CustomLevelMode)
        {
            CurrentLevelIndex = (CurrentLevelIndex + 1) % FileNames.LevelFileNames.Length;
            Level.Init(CurrentLevelIndex);
        }
        else if (buttonInput.IsPressed(InputNames.Snap))
        {
            Level.EnqueueEvent(new SnapEvent());
        }
        else if (buttonInput.IsPressed(InputNames.UseItem1))
        {
            Level.EnqueueEvent(new UseItemEvent(0));
        }
        else if (buttonInput.IsPressed(InputNames.UseItem2))
        {
            Level.EnqueueEvent(new UseItemEvent(1));
        }
        else if (buttonInput.IsPressed(InputNames.UseItem3))
        {
            Level.EnqueueEvent(new UseItemEvent(2));

        }
        else if (buttonInput.IsPressed(InputNames.PickItem))
        {
            Level.EnqueueEvent(new PickItemEvent());

        }
        else if (buttonInput.IsPressed(InputNames.ResetLevel))
        {
            Level.RestartLevel();
        }
        else if (buttonInput.IsPressed(InputNames.FogOverride))
        {
            Level.ToggleFogOverride();
        }
        else if (buttonInput.IsPressed(InputNames.Undo))
        {
            Level.Undo();
        }
        else if (buttonInput.IsPressed(InputNames.ToggleObjectView))
        {
            Level.ToggleObjectHide();
        }
        else if (buttonInput.IsPressed(InputNames.PlayLevel) && Level.Context.LevelEditorMode)
        {
            sceneManager.EditLevel(Level.LevelStart);
        }
        
        gameClock.Update(dtMs);
        Level.Update(dtMs);

        if (Level.Context.LevelIsCompleted && Level.Context.LevelEditorMode)
        {
            sceneManager.EditLevel(Level.LevelStart);
        }
        if(Level.Context.LevelIsCompleted && Level.Context.CustomLevelMode)
        {
            sceneManager.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
        }
        else if (Level.Context.LevelIsCompleted && !sceneManager.SceneTransition.IsActive)
        {
            CurrentLevelIndex += 1;
            if (CurrentLevelIndex >= FileNames.LevelFileNames.Length)
            {
                sceneManager.SceneTransition.StartSceneTransition(SceneNames.GameCredits);
            }
            else
            {
                LevelTransition.StartLevelTransition(CurrentLevelIndex);
            }
        }
        foreach(var item in GumService.Default.Root.Children)
        {
            if(item is InteractiveGue asInteractiveGue)
            {
                (asInteractiveGue.FormsControlAsObject as ILevelScreen)?.FetchLevel(Level);
                (asInteractiveGue.FormsControlAsObject as IClockScreen)?.FetchClock(gameClock);
                (asInteractiveGue.FormsControlAsObject as IUpdateScreen)?.Update(dtMs);
                
            }
        }
    }
    public void Draw(SpriteBatch sb)
    {
        Level.Draw(sb);
        if(Level.Context.PlayerIsDead) DeathMessage.Draw(sb);
        if(LevelTransition.IsActive) LevelTransition.Draw(sb);
    }

    private bool CheckDirectionalInput(int dtMs, out Directions directionToMove)
    {
        for (int i = 0; i < 4; i++)
        {
            var primaryInput = DirectionalInputs[i].Primary;
            var altInput = DirectionalInputs[i].Alternate;
            var direction = DirectionalInputs[i].Direction;
            if (buttonInput.IsPressed(primaryInput) || buttonInput.IsPressed(altInput))
            {
                directionToMove = direction;
                return true;
            }
            else if (buttonInput.IsHeld(primaryInput) || buttonInput.IsHeld(altInput))
            {
                DirectionalInputs[i].BufferTimer -= dtMs;
                if (DirectionalInputs[i].BufferTimer < 0 && Level.SubEventStackIsEmpty())
                {
                    DirectionalInputs[i].BufferTimer = MovementInputBufferMs;
                    directionToMove = direction;
                    return true;
                } 
            }
            else if (buttonInput.IsReleased(primaryInput) || buttonInput.IsReleased(altInput))
            {
                DirectionalInputs[i].BufferTimer = MovementInputBufferMs;
            }
        }
        
        directionToMove = Directions.North;
        return false;
    }

    private void InitDeathMessage()
    {
        DeathMessage.Init(FontNames.DungeonFont);
        DeathMessage.Text = "Press Z to Undo, or R to Restart";
        DeathMessage.Color = Color.DarkRed;
        DeathMessage.OriginEnum = UIFont.GenericOrigin.Center;
        float LevelScreenRatio = 4f/5f;
        DeathMessage.Pos = new Vector2(window.ClientBounds.Width * (LevelScreenRatio / 2f), window.ClientBounds.Height/2f);
    }
}