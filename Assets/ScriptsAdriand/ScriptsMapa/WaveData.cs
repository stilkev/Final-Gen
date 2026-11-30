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

    public Pulse[] pulses;
    public int maxAlive = 4;
    public float speedMultiplier = 1f;
}