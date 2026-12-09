using UnityEngine;

public class Cutlerysounds : MonoBehaviour

{
    public AudioSource audioSource;
    public AudioClip[] pickupClips;
   
    public void PlayPickup() => PlayRandom(pickupClips);

    //Pitch variation so it do not sound repetitive. 
    public float minPitch = 0.95f;
    public float maxPitch = 1.05f;

    private void PlayRandom(AudioClip[] clips, float volume = 1f)
    {
        AudioClip chosen = clips[Random.Range(0, clips.Length)];
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(chosen, volume);
    }
}
