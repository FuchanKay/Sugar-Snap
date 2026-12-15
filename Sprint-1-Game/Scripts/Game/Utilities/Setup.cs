using System.IO;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;
using System.Linq;
namespace Scripts.Game;

public class Setup(ContentManager content, GameWindow window)
{
    //TODO: If there are any save file stuff that needs to be resolved it should be done here. 
    private IAudioManager AudioManager;
    private IInputManager ButtonInput;
    private IInputManager MouseInput;
    private ITextureAtlas TextureAtlas;
    private ShaderManager ShaderManager;
    private UIFontAtlas UIFontAtlas = new(content);
    private AudioLoader AudioLoader;
    private InputLoader InputLoader;
    private TextureLoader TextureLoader;
    private AnimationLoader AnimationLoader;
    private RegionLoader RegionLoader;
    public void Initialize(out SceneManager sceneManager)
    {
        ButtonInput = new KeyboardInputManager();
        MouseInput = new MouseInputManager();
        AudioManager = new AudioManager();
        ShaderManager = new ShaderManager();

        TextureAtlas = new TextureAtlas(content);

        AudioLoader = new AudioLoader(content, AudioManager);
        InputLoader = new InputLoader(ButtonInput, MouseInput);
        TextureLoader = new TextureLoader(TextureAtlas);
        AnimationLoader = new AnimationLoader(TextureAtlas);
        RegionLoader = new RegionLoader(TextureAtlas);

        AddFont();
        AnimationLoader.AddAnimations();
        RegionLoader.AddRegions();
        InitCustomLevelFileNames();
        sceneManager = new(ButtonInput, MouseInput, AudioManager, ShaderManager, TextureAtlas, UIFontAtlas, window);
        sceneManager.Init();
    }

    public void LoadContent()
    {
        AudioLoader.LoadAudio();
        InputLoader.MapDefaultInputs();
        TextureLoader.BindAllTextures();
        LoadEffects();
    }

    private void AddFont()
    {
        UIFontAtlas.MapFont(FontNames.DefaultFont, FileNames.DefaultFont);
        UIFontAtlas.MapFont(FontNames.DungeonFont, FileNames.DungeonFont);

    }

    private void LoadEffects()
    {
        ShaderManager.MapEffect(ShaderEffectNames.FogOfWar, content.Load<Effect>(FileNames.FogOfWarEffect));
    }

    private static void InitCustomLevelFileNames()
    {
        FileNames.CustomLevelFileNames.Clear();
        string folder = Path.Combine(FileNames.GetProjectDirectory(), "Content", "CustomLevels");
        if(!Directory.Exists(folder)) return;

        foreach (var file in Directory.GetFiles(folder, "*.csv"))
        {
            FileNames.CustomLevelFileNames.Add($"Content/CustomLevels/{Path.GetFileName(file)}");
        }
    }
}