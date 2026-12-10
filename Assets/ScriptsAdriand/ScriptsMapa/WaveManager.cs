using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

// Controla las oleadas: saca a los enemigos por pulsos, aplica la dificultad y abre la nevera al final.
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }
    public static int CurrentWave;

    [SerializeField] WaveData[] waves;
    [SerializeField] float pauseBetweenWaves = 15f;
    [SerializeField] float warningTime = 1.5f;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float minSpawnDistance = 4f;
    [SerializeField] Transform player;
    [SerializeField] Fridge fridge;
    [SerializeField] PuddleSpawner puddleSpawner;

    int alive;
    float timerStart;
    float pauseEnd;

    // Información de solo lectura para el HUD (WaveHUD la lee cada frame).
    public int WaveNumber => Finished ? waves.Length : CurrentWave + 1;
    public int TotalWaves => waves.Length;
    public string WaveName => waves[CurrentWave].waveName;
    public int Alive => alive;
    public bool InPause { get; private set; }
    public bool Finished { get; private set; }

    // Durante la oleada: tiempo jugado. Durante la pausa: segundos que faltan.
    public float TimerSeconds => InPause ? Mathf.Max(pauseEnd - Time.time, 0f) : Time.time - timerStart;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        for (int w = CurrentWave; w < waves.Length; w++)
        {
            CurrentWave = w;
            WaveData wave = waves[w];

            InPause = false;
            timerStart = Time.time;

            // Ponemos los charcos garantizados de esta oleada.
            if (puddleSpawner != null) puddleSpawner.OnWaveStarted(wave.guaranteedPuddles);

            foreach (WaveData.Pulse pulse in wave.pulses)
            {
                yield return new WaitForSeconds(pulse.delayBefore);

                // La nevera avisa antes de que salgan los enemigos.
                fridge.WarnPulse();
                yield return new WaitForSeconds(warningTime);

                // Esperamos a que haya hueco antes de sacar a cada enemigo.
                foreach (GameObject prefab in pulse.enemies)
                {
                    yield return new WaitUntil(() => alive < wave.maxAlive);
                    Spawn(prefab, wave);
                }
            }

            // La oleada termina cuando no queda ningún enemigo vivo.
            yield return new WaitUntil(() => alive <= 0);

            // Descanso entre oleadas (menos después de la última).
            if (w < waves.Length - 1)
            {
                InPause = true;
                pauseEnd = Time.time + pauseBetweenWaves;
                if (puddleSpawner != null) puddleSpawner.OnPauseStarted();
                yield return new WaitForSeconds(pauseBetweenWaves);
            }
        }

        // Victoria: reiniciamos el contador para la próxima partida y abrimos la nevera.
        Finished = true;
        CurrentWave = 0;
        fridge.Open();
    }

    void Spawn(GameObject prefab, WaveData wave)
    {
        Transform point = PickSpawnPoint();
        GameObject enemy = Instantiate(prefab, point.position, point.rotation);

        // Cada oleada hace a los enemigos más rápidos, resistentes y fuertes.
        EnemyChase movement = enemy.GetComponent<EnemyChase>();
        if (movement != null) movement.SetSpeedMultiplier(wave.speedMultiplier);

        EnemyController controller = enemy.GetComponent<EnemyController>();
        if (controller != null) controller.SetLifeMultiplier(wave.lifeMultiplier);

        EnemyAttack attack = enemy.GetComponent<EnemyAttack>();
        if (attack != null) attack.SetDamageMultiplier(wave.damageMultiplier);

        alive++;
    }

    // Elegimos un punto al azar que esté a más de minSpawnDistance del jugador.
    // Si ninguno cumple, usamos el más lejano.
    Transform PickSpawnPoint()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        if (player == null) return spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        List<Transform> valid = new List<Transform>();
        Transform farthest = spawnPoints[0];
        float farthestDistance = -1f;

        foreach (Transform point in spawnPoints)
        {
            float d = Vector3.Distance(point.position, player.position);
            if (d >= minSpawnDistance) valid.Add(point);
            if (d > farthestDistance)
            {
                farthestDistance = d;
                farthest = point;
            }
        }

        return valid.Count > 0 ? valid[UnityEngine.Random.Range(0, valid.Count)] : farthest;
    }

    // La llama EnemyController cuando un enemigo muere.
    public void OnEnemyDied()
    {
        alive = Mathf.Max(alive - 1, 0);
    }
}
