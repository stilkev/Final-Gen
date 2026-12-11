using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Manages adaptive, beat-synchronized music across waves in AnaScene3.
/// Runs all wave tracks in sample-locked sync and performs smooth equal-power
/// crossfades so Wave 1 -> Wave 2 -> Wave 3 feels like a single continuous score
/// building in tension and urgency.
/// </summary>
public class WaveMusicManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private AudioMixerGroup musicMixerGroup;

    [Header("Wave Music Clips (Order: Wave 1, Wave 2, Wave 3)")]
    [SerializeField] private AudioClip[] waveClips = new AudioClip[3];

    [Header("Transition & Mix Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 0.85f;
    [Range(0.25f, 1f)]
    [SerializeField] private float pauseVolumeMultiplier = 0.72f;
    [Range(0f, 1f)]
    [SerializeField] private float finishedVolumeMultiplier = 0.75f;
    [SerializeField] private float crossfadeDuration = 2.5f;
    [SerializeField] private float pauseFadeDuration = 1.5f;

    private AudioSource[] sources;
    private float[] weights;
    private int currentTargetIndex = 0;
    private float currentPauseGain = 1f;
    private bool initialized;

    private void Start()
    {
        if (waveManager == null)
            waveManager = WaveManager.Instance;

        InitializeSources();
    }

    private void InitializeSources()
    {
        if (waveClips == null || waveClips.Length == 0)
            return;

        int count = waveClips.Length;
        sources = new AudioSource[count];
        weights = new float[count];

        int startWaveIndex = GetDesiredTrackIndex();
        currentTargetIndex = startWaveIndex;

        double dspStart = AudioSettings.dspTime + 0.08;

        for (int i = 0; i < count; i++)
        {
            GameObject child = new GameObject($"WaveMusicLayer_{i + 1}");
            child.transform.SetParent(transform, false);

            AudioSource src = child.AddComponent<AudioSource>();
            src.outputAudioMixerGroup = musicMixerGroup;
            src.clip = waveClips[i];
            src.playOnAwake = false;
            src.loop = true;
            src.spatialBlend = 0f; // 2D non-positional music
            src.priority = 0;      // Highest priority so SFX never steal music voices
            src.volume = (i == startWaveIndex) ? masterVolume : 0.0005f;

            if (waveClips[i] != null)
            {
                src.PlayScheduled(dspStart);
            }

            sources[i] = src;
            weights[i] = (i == startWaveIndex) ? 1f : 0f;
        }

        currentPauseGain = 1f;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (waveManager == null)
            waveManager = WaveManager.Instance;

        int desiredIndex = GetDesiredTrackIndex();
        if (desiredIndex != currentTargetIndex)
        {
            SyncSourceTimeSamples(desiredIndex, currentTargetIndex);
            currentTargetIndex = desiredIndex;
        }

        float dt = Time.unscaledDeltaTime;
        float fadeRate = (crossfadeDuration > 0.01f) ? (dt / crossfadeDuration) : 1f;

        float weightSum = 0f;
        for (int i = 0; i < weights.Length; i++)
        {
            float target = (i == currentTargetIndex) ? 1f : 0f;
            weights[i] = Mathf.MoveTowards(weights[i], target, fadeRate);
            weightSum += weights[i];
        }

        float targetPauseGain = 1f;
        if (waveManager != null)
        {
            if (waveManager.Finished)
                targetPauseGain = finishedVolumeMultiplier;
            else if (waveManager.InPause)
                targetPauseGain = pauseVolumeMultiplier;
        }

        float pauseRate = (pauseFadeDuration > 0.01f) ? (dt / pauseFadeDuration) : 1f;
        currentPauseGain = Mathf.MoveTowards(currentPauseGain, targetPauseGain, pauseRate);

        float effectiveMaster = masterVolume * currentPauseGain;
        float normFactor = (weightSum > 0.0001f) ? (1f / weightSum) : 1f;

        for (int i = 0; i < sources.Length; i++)
        {
            if (sources[i] == null || sources[i].clip == null)
                continue;

            // Keep an inaudible floor (0.0005f) so Unity never virtualizes inactive layers out of sync
            float normalizedWeight = Mathf.Clamp01(weights[i] * normFactor);
            float equalPowerGain = Mathf.Sqrt(normalizedWeight);
            sources[i].volume = Mathf.Max(0.0005f, equalPowerGain * effectiveMaster);
        }

        MaintainPhaseSync();
    }

    private int GetDesiredTrackIndex()
    {
        if (waveManager == null || sources == null || sources.Length == 0)
            return 0;

        if (waveManager.Finished)
            return 0;

        int index = Mathf.Clamp(waveManager.WaveNumber - 1, 0, waveClips.Length - 1);
        return index;
    }

    private void SyncSourceTimeSamples(int targetIndex, int referenceIndex)
    {
        if (sources == null || targetIndex < 0 || targetIndex >= sources.Length)
            return;

        AudioSource refSrc = FindPlayingReference(referenceIndex);
        AudioSource targetSrc = sources[targetIndex];
        if (refSrc == null || targetSrc == null || targetSrc.clip == null)
            return;

        int refSamples = refSrc.timeSamples;
        if (refSamples >= 0 && refSamples < targetSrc.clip.samples)
        {
            if (Mathf.Abs(targetSrc.timeSamples - refSamples) > 128)
            {
                targetSrc.timeSamples = refSamples;
            }
        }
    }

    private void MaintainPhaseSync()
    {
        AudioSource refSrc = FindPlayingReference(currentTargetIndex);
        if (refSrc == null)
            return;

        int refSamples = refSrc.timeSamples;
        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource src = sources[i];
            if (src == null || src == refSrc || !src.isPlaying || src.clip == null)
                continue;

            int diff = Mathf.Abs(src.timeSamples - refSamples);
            // Ignore wrap-around boundary mismatch within half a second
            int clipSamples = src.clip.samples;
            if (diff > 240 && diff < clipSamples - 24000 && refSamples < clipSamples)
            {
                src.timeSamples = refSamples;
            }
        }
    }

    private AudioSource FindPlayingReference(int preferredIndex)
    {
        if (preferredIndex >= 0 && preferredIndex < sources.Length &&
            sources[preferredIndex] != null && sources[preferredIndex].isPlaying)
        {
            return sources[preferredIndex];
        }

        for (int i = 0; i < sources.Length; i++)
        {
            if (sources[i] != null && sources[i].isPlaying)
                return sources[i];
        }

        return null;
    }
}
