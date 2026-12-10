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
        AudioSource.PlayClipAtPoint(clip, transform.position, volume);
    }
}