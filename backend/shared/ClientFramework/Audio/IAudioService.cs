namespace ProjectEclipse.ClientFramework.Audio
{
    public interface IAudioService
    {
        void SetMusicVolume(float value);
        void SetSfxVolume(float value);
        float GetMusicVolume();
        float GetSfxVolume();

        void PlayMusic(string musicId);
        void StopMusic();

        void PlaySfx(string sfxId);
    }
}
