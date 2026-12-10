using UnityEngine;

public class OnionSounds : EnemySoundsBase
{
    [Header("Clips de la Cebolla")]
    public AudioClip attackClip;   // Ej: Cebolla.wav o Cebolla2.mp3
    public AudioClip damageClip;   // al recibir daño
    public AudioClip deathClip;    // Sonido propio al morir

    public void PlayAttack() => PlayWithPitch(attackClip);
    public override void PlayDamage() => PlayWithPitch(damageClip);
    public override void PlayDeath() => PlayAtPoint(deathClip);
}