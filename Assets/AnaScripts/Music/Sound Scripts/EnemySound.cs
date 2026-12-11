using UnityEngine;

public abstract class EnemySoundsBase : MonoBehaviour
{
    public AudioSource audioSource;
    public float minPitch = 0.95f;
    public float maxPitch = 1.05f;

    public virtual void PlayDamage() { }
    public virtual void PlayDeath() { }

    protected void PlayWithPitch(AudioClip clip, float volume = 1f)
    {
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip, volume);
    }

    protected void PlayAtPoint(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        // Evita que el sonido se corte cuando EnemyController.Die() hace Destroy()
        // y respeta el AudioMixerGroup del enemigo.
        GameObject tempGo = new GameObject($"TempAudio_{clip.name}");
        tempGo.transform.position = transform.position;
        AudioSource tempSource = tempGo.AddComponent<AudioSource>();
        tempSource.clip = clip;
        tempSource.volume = volume;
        tempSource.spatialBlend = 1f;
        if (audioSource != null)
            tempSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
        tempSource.Play();
        Destroy(tempGo, clip.length + 0.1f);
    }
}