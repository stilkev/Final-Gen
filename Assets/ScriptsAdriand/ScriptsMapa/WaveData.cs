using UnityEngine;

// Datos de una oleada. Se crea desde Create > Juego > Datos de oleada.
[CreateAssetMenu(fileName = "Oleada", menuName = "Juego/Datos de oleada")]
public class WaveData : ScriptableObject
{
    // Grupo de enemigos que aparece junto.
    [System.Serializable]
    public class Pulse
    {
        public GameObject[] enemies;
        public float delayBefore = 3f;
    }

    // Nombre que se ve en el HUD.
    public string waveName = "Oleada";
    public Pulse[] pulses;
    public int maxAlive = 4;

    // Qué tan fuertes salen los enemigos en esta oleada.
    public float speedMultiplier = 1f;
    public float lifeMultiplier = 1f;
    public float damageMultiplier = 1f;

    // Charcos de curación al empezar la oleada.
    public int guaranteedPuddles = 2;
}
