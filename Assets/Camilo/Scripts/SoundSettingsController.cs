using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

/// <summary>
/// Conecta los sliders de sonido (General, Música y SFX) con los parámetros expuestos
/// de MainAudioMixer (MasterVolume, MusicVolume, SFXVolume) y guarda las preferencias en PlayerPrefs.
/// </summary>
public class SoundSettingsController : MonoBehaviour
{
    private const string KeyMaster = "MasterVolume";
    private const string KeyMusic = "MusicVolume";
    private const string KeySFX = "SFXVolume";

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mainMixer;

    [Header("Sliders")]
    [SerializeField] private Slider generalSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if (generalSlider != null) generalSlider.onValueChanged.AddListener(SetMasterVolume);
        if (musicSlider != null) musicSlider.onValueChanged.AddListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    private void Start()
    {
        ApplySavedVolumes();
    }

    public static void ApplySavedVolumesToMixer(AudioMixer mixer)
    {
        if (mixer == null) return;
        ApplyMixerFloat(mixer, KeyMaster, PlayerPrefs.GetFloat(KeyMaster, 1f));
        ApplyMixerFloat(mixer, KeyMusic, PlayerPrefs.GetFloat(KeyMusic, 1f));
        ApplyMixerFloat(mixer, KeySFX, PlayerPrefs.GetFloat(KeySFX, 1f));
    }

    private void OnEnable()
    {
        ApplySavedVolumes();
    }

    private void ApplySavedVolumes()
    {
        float master = PlayerPrefs.GetFloat(KeyMaster, 1f);
        float music = PlayerPrefs.GetFloat(KeyMusic, 1f);
        float sfx = PlayerPrefs.GetFloat(KeySFX, 1f);

        if (generalSlider != null) generalSlider.SetValueWithoutNotify(master);
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(music);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfx);

        ApplyMixerFloat(KeyMaster, master);
        ApplyMixerFloat(KeyMusic, music);
        ApplyMixerFloat(KeySFX, sfx);
    }

    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat(KeyMaster, value);
        ApplyMixerFloat(KeyMaster, value);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(KeyMusic, value);
        ApplyMixerFloat(KeyMusic, value);
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(KeySFX, value);
        ApplyMixerFloat(KeySFX, value);
    }

    private void ApplyMixerFloat(string paramName, float linearValue)
    {
        ApplyMixerFloat(mainMixer, paramName, linearValue);
    }

    private static void ApplyMixerFloat(AudioMixer mixer, string paramName, float linearValue)
    {
        if (mixer == null) return;
        float dB = linearValue <= 0.0001f ? -80f : Mathf.Log10(Mathf.Clamp01(linearValue)) * 20f;
        mixer.SetFloat(paramName, dB);
    }

    private void OnDestroy()
    {
        if (generalSlider != null) generalSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
    }
}
