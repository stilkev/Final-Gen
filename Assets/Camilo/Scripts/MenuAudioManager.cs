
using UnityEngine;

public class MenuAudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("UI Sound Effects")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip backSound;
    [SerializeField] private AudioClip playSound;
    [SerializeField] private AudioClip pauseSound;
    [SerializeField] private AudioClip resumeSound;

    private void Start()
    {
        if (musicSource != null && musicSource.outputAudioMixerGroup != null)
            SoundSettingsController.ApplySavedVolumesToMixer(musicSource.outputAudioMixerGroup.audioMixer);
        else if (sfxSource != null && sfxSource.outputAudioMixerGroup != null)
            SoundSettingsController.ApplySavedVolumesToMixer(sfxSource.outputAudioMixerGroup.audioMixer);
    }

    public void PlayHover()
    {
        PlaySFX(hoverSound);
    }

    public void PlayClick()
    {
        PlaySFX(clickSound);
    }

    public void PlayBack()
    {
        PlaySFX(backSound);
    }

    public void PlayStart()
    {
        PlaySFX(playSound);
    }

    public void PlayPause()
    {
        PlaySFX(pauseSound);
    }

    public void PlayResume()
    {
        PlaySFX(resumeSound);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlayMusic()
    {
        if (musicSource != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }
}
