using UnityEngine;

public class TomateSounds : EnemySoundsBase
{
    [Header("Clips del Tomate")]
    public AudioClip vomitAttackClip;   // Ej: Tomate.wav (cuando va a escupir)
    public AudioClip squishDamageClip;  // Sonido squish al ser golpeado
    public AudioClip deathClip;         // al morir

    public void PlayVomitAttack() => PlayWithPitch(vomitAttackClip);
    public override void PlayDamage() => PlayWithPitch(squishDamageClip);
    public override void PlayDeath() => PlayAtPoint(deathClip);
}