using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }
    public static int CurrentWave; 

    [SerializeField] WaveData[] waves;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float pauseBetweenWaves = 15f;
    [SerializeField] float warningTime = 1.5f;
    [SerializeField] Fridge fridge;
    [Tooltip("Los enemigos nunca aparecen más cerca que esto del jugador")]
    [SerializeField] float minSpawnDistance = 4f;
    [SerializeField] Transform player;
    [SerializeField] PuddleSpawner puddleSpawner;


    int alive;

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

            fridge.ShowWave(w + 1, waves.Length);
            if (puddleSpawner != null) puddleSpawner.OnWaveStarted(wave.guaranteedPuddles);
            

            foreach (WaveData.Pulse pulse in wave.pulses)
            {
                yield return new WaitForSeconds(pulse.delayBefore);

                fridge.WarnPulse();
                yield return new WaitForSeconds(warningTime);

                foreach (GameObject prefab in pulse.enemies)
                {
                    yield return new WaitUntil(() => alive < wave.maxAlive);
                    Spawn(prefab, wave);
                }
            }

            yield return new WaitUntil(() => alive <= 0);

            if (w < waves.Length - 1)
            {
                fridge.ShowPause(pauseBetweenWaves);
                if (puddleSpawner != null) puddleSpawner.OnPauseStarted();
                yield return new WaitForSeconds(pauseBetweenWaves);
            }
        }

        CurrentWave = 0;
        fridge.Open();
    }
    void Spawn(GameObject prefab, WaveData wave)
    {
        Transform point = PickSpawnPoint();
        GameObject enemy = Instantiate(prefab, point.position, point.rotation);

        // Cada oleada hace a los enemigos más rápidos, resistentes y fuertes
        EnemyChase movement = enemy.GetComponent<EnemyChase>();
        if (movement != null) movement.SetSpeedMultiplier(wave.speedMultiplier);

        EnemyController controller = enemy.GetComponent<EnemyController>();
        if (controller != null) controller.SetLifeMultiplier(wave.lifeMultiplier);

        EnemyAttack attack = enemy.GetComponent<EnemyAttack>();
        if (attack != null) attack.SetDamageMultiplier(wave.damageMultiplier);

        alive++;
    }

    // Elige un punto al azar que esté a más de minSpawnDistance del jugador.
    // Si ninguno cumple, usa el más lejano.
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

    public void OnEnemyDied()
    {
        alive = Mathf.Max(alive - 1, 0);
    }

}
