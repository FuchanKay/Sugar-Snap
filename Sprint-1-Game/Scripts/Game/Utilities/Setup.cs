using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Scripts.GameComponents;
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
    private GraphicsLoader GraphicsLoader;
    public void Initialize(out SceneManager sceneManager)
    {
        ButtonInput = new KeyboardInputManager();
        MouseInput = new MouseInputManager();
        AudioManager = new AudioManager();
        ShaderManager = new ShaderManager();

        TextureAtlas = new TextureAtlas(content);

        AudioLoader = new AudioLoader(content, AudioManager);
        InputLoader = new InputLoader(ButtonInput, MouseInput);
        GraphicsLoader = new GraphicsLoader(TextureAtlas);

        AddFont();
        sceneManager = new(ButtonInput, MouseInput, AudioManager, ShaderManager, TextureAtlas, UIFontAtlas, window);
        sceneManager.Init();
    }

    public void LoadContent()
    {
        AudioLoader.LoadAudio();
        InputLoader.MapDefaultInputs();
        GraphicsLoader.LoadGraphics();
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
}