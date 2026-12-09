using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    public AudioSource audioSource;

    //Player sounds
    public AudioClip jump;        // Jump
    public AudioClip[] throwClips;       // throw, throw2, throw3, throw4
    public AudioClip[] pickupClips;      // Recoger1, Recoger2
    public AudioClip damageClip;         // Damage
    public AudioClip deathClip;          // Death
    public AudioClip puddleEnterClip;    // EntradaCharco
    public AudioClip puddleHealClip;     // Absorbeeeeer
    public AudioClip sniffClip;

    //Pitch variation so it do not sound repetitive. 
    public float minPitch = 0.95f;
    public float maxPitch = 1.05f;

    public void PlayJump() => PlaySingle(jump);
    public void PlayThrow() => PlayRandom(throwClips);
    public void PlayPickup() => PlayRandom(pickupClips);
    public void PlayDamage() => PlaySingle(damageClip);
    public void PlayDeath() => PlaySingle(deathClip);
    public void PlayPuddleEnter() => PlaySingle(puddleEnterClip);
    public void PlayPuddleHeal() => PlaySingle(puddleHealClip);
    public void PlaySniff() => PlaySingle(sniffClip);

    private void PlaySingle(AudioClip clip, float volume = 1f)
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clip, volume);
    }

    private void PlayRandom(AudioClip[] clips, float volume = 1f)
    {
        AudioClip chosen = clips[Random.Range(0, clips.Length)];
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(chosen, volume);
    }
}