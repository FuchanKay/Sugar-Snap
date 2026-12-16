using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using Gum;
using Gum.Managers;
using Gum.Wireframe;
using GUMProject.Screens;
using System.Collections.Generic;

namespace Scripts.Game;

public class TutorialSceneController(SceneManager sceneManager, IInputManager buttonInput, IAudioManager audioManager, ShaderManager shaderManager, ITextureAtlas textureAtlas, UIFontAtlas uIFontAtlas, GameWindow window, GameClock gameClock) : ISceneController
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
    public int CurrentLevelIndex = 9;
    // Loading a SpriteFont Description using the content pipeline
    private GraphicalUiElement Screen;
    private UIFont DeathMessage = new(uIFontAtlas);
    private int EventQueueTimer = 0;
    private const int EvenetQueueInterval = 500;
    private readonly List<ILevelEvent> ScriptedEvents = [];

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
        AudioManager.SetMute(true);
        InitDeathMessage();
        QueueScriptedEvents();   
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
            Level.Update(dtMs);
            return;
        }

        if(buttonInput.IsAnyPressed() == true){
            AudioManager.SetMute(false);
            sceneManager.SwapScene(SceneNames.MainMenu);
        }


        EventQueueTimer += dtMs;
        if (Level.CanQueueEvent() && ScriptedEvents.Count > 0 && EventQueueTimer >= EvenetQueueInterval)
        {
            Level.EnqueueEvent(ScriptedEvents[0]);
            ScriptedEvents.RemoveAt(0);
            EventQueueTimer = 0;
        }

        gameClock.Update(dtMs);
        Level.Update(dtMs);
        if (Level.Context.LevelIsCompleted && !sceneManager.SceneTransition.IsActive)
        {
            sceneManager.SceneTransition.StartSceneTransition(SceneNames.MainMenu);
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

    private void InitDeathMessage()
    {
        DeathMessage.Init(FontNames.DungeonFont);
        DeathMessage.Text = "Press Z to Undo, or R to Restart";
        DeathMessage.Color = Color.DarkRed;
        DeathMessage.OriginEnum = UIFont.GenericOrigin.Center;
        float LevelScreenRatio = 4f/5f;
        DeathMessage.Pos = new Vector2(window.ClientBounds.Width * (LevelScreenRatio / 2f), window.ClientBounds.Height/2f);
    }

    private void QueueScriptedEvents()
    {
        ScriptedEvents.Clear();
        for(int i = 0; i < 3; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.West, false));
        for(int i = 0; i < 3; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.South, false));
        ScriptedEvents.Add(new PickItemEvent());
        ScriptedEvents.Add(new MovePlayerEvent(Directions.West, true));
        ScriptedEvents.Add(new PickItemEvent());
        for(int i = 0; i < 3; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.North, false));
        for(int i = 0; i < 2; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.East, false));
        ScriptedEvents.Add(new MovePlayerEvent(Directions.West, true));
        ScriptedEvents.Add(new UseItemEvent(0));
        for(int i = 0; i < 2; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.East, false));
        ScriptedEvents.Add(new UseItemEvent(1));
        ScriptedEvents.Add(new SnapEvent());
        for(int i = 0; i < 3; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.East, false));
        ScriptedEvents.Add(new SnapEvent());
        for(int i = 0; i < 2; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.South, false));
        for(int i = 0; i < 4; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.West, false));
        ScriptedEvents.Add(new PickItemEvent());
        for(int i = 0; i < 4; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.East, false));
        for(int i = 0; i < 2; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.North, false));
        for(int i = 0; i < 7; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.West, false));
        ScriptedEvents.Add(new MovePlayerEvent(Directions.North, false));
        ScriptedEvents.Add(new MovePlayerEvent(Directions.West, false));
        ScriptedEvents.Add(new SnapEvent());
        ScriptedEvents.Add(new MovePlayerEvent(Directions.North, false));
        for(int i = 0; i < 5; i++) ScriptedEvents.Add(new MovePlayerEvent(Directions.East, false));
    }
}