using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Scripts.GameComponents;

public interface IAudioManager
{
    void PlaySound(string sound);
    void PlaySong(string song);
    void StopSongs();
    void SoundVolumeUp();
    void SoundVolumeDown();
    void SongVolumeUp();
    void SongVolumeDown();
    void SetMute(bool mute);
    void MapSound(string soundName, SoundEffect soundEffect, float baseVolume);
    void MapSong(string songName, Song song, float baseVolume);
}