using UnityEngine;

[CreateAssetMenu(fileName = "Oleada", menuName = "Juego/Datos de oleada")]
public class WaveData : ScriptableObject
{
    [System.Serializable]
    public class Pulse
    {
        public GameObject[] enemies;
        public float delayBefore = 3f;
    }

    public string waveName = "Oleada";      // nombre que se ve en el HUD
    public Pulse[] pulses;
    public int maxAlive = 4;
    public float speedMultiplier = 1f;
    public float lifeMultiplier = 1f;     // vida de los enemigos en esta oleada
    public float damageMultiplier = 1f;   // daño de los enemigos en esta oleada
    public int guaranteedPuddles = 2;     // charcos de curación al empezar la oleada
}