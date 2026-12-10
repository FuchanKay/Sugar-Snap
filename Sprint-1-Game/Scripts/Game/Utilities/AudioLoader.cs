using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using Scripts.GameComponents;
namespace Scripts.Game;

public class AudioLoader (ContentManager content, IAudioManager audioManager)
{
    private IAudioManager AudioManager { get; } = audioManager;

    public void LoadAudio()
    {
       MapSounds();
       MapSongs();
    }

    private void MapSounds()
    {
         AudioManager.MapSound(SoundNames.Snap, content.Load<SoundEffect>(FileNames.SnapAudio), 1.0f);
        AudioManager.MapSound(SoundNames.Explosion, content.Load<SoundEffect>(FileNames.ExplosionAudio), 0.75f);
        AudioManager.MapSound(SoundNames.Pickup, content.Load<SoundEffect>(FileNames.PickupAudio), 0.75f);
        AudioManager.MapSound(SoundNames.Slash, content.Load<SoundEffect>(FileNames.SlashAudio), 0.75f);
        AudioManager.MapSound(SoundNames.MagicSparkle, content.Load<SoundEffect>(FileNames.MagicSparkleAudio), 0.75f);
        AudioManager.MapSound(SoundNames.LaserBeam, content.Load<SoundEffect>(FileNames.LaserBeamAudio), 0.5f);
        AudioManager.MapSound(SoundNames.WaterSplash, content.Load<SoundEffect>(FileNames.WaterSplashAudio), 0.5f);
        AudioManager.MapSound(SoundNames.LavaFizz, content.Load<SoundEffect>(FileNames.LavaFizzAudio), 0.75f);
        AudioManager.MapSound(SoundNames.StoneScrape, content.Load<SoundEffect>(FileNames.StoneScrapeAudio), 0.75f);
        AudioManager.MapSound(SoundNames.Death, content.Load<SoundEffect>(FileNames.DeathAudio), 0.5f);
        AudioManager.MapSound(SoundNames.IceSlide, content.Load<SoundEffect>(FileNames.IceSlideAudio), 0.1f);
    }
    
    private void MapSongs()
    {
        AudioManager.MapSong(SoundNames.Song, content.Load<Song>(FileNames.SongAudio), 0.2f);
        AudioManager.MapSong(SoundNames.WaterGurgle, content.Load<Song>(FileNames.WaterGurgleAudio), 0.5f);
        AudioManager.MapSong(SoundNames.LavaBubble, content.Load<Song>(FileNames.LavaBubbleAudio), 0.5f);
    }
}