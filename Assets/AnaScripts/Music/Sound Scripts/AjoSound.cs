using UnityEngine;

public class AjoSounds : EnemySoundsBase
{
    [Header("Aura Verde (Loop 3D)")]
    public AudioSource auraSource;       // Loop = true, PlayOnAwake = false, Spatial Blend = 1
    public AudioClip magneticAuraClip;   // Ej: campo.wav

    [Header("Clips del Ajo")]
    public AudioClip damageClip;         // Ej: Daño cebolla Ajo.wav
    public AudioClip deathClip;          // Sonido propio al morir (ej: AJO.mp3)

    private void Start()
    {
        if (auraSource != null && magneticAuraClip != null)
        {
            auraSource.clip = magneticAuraClip;
            auraSource.loop = true;
            auraSource.Play();
        }
    }

    public override void PlayDamage() => PlayWithPitch(damageClip);

    public override void PlayDeath()
    {
        if (auraSource != null) auraSource.Stop();
        PlayAtPoint(deathClip);
    }
}