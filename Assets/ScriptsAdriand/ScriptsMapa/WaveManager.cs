using UnityEngine;
using System.Collections;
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
            

            foreach (WaveData.Pulse pulse in wave.pulses)
            {
                yield return new WaitForSeconds(pulse.delayBefore);

                fridge.WarnPulse();
                yield return new WaitForSeconds(warningTime);

                foreach (GameObject prefab in pulse.enemies)
                {
                    yield return new WaitUntil(() => alive < wave.maxAlive);
                    Spawn(prefab, wave.speedMultiplier);
                }
            }

            yield return new WaitUntil(() => alive <= 0);

            if (w < waves.Length - 1)
            {
                fridge.ShowPause(pauseBetweenWaves);
                yield return new WaitForSeconds(pauseBetweenWaves);
            }
        }

        CurrentWave = 0;
        fridge.Open();
    }
    void Spawn(GameObject prefab, float speedMultiplier)
    {
        Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(prefab, point.position, point.rotation);

        EnemyChase movement = enemy.GetComponent<EnemyChase>();
        if (movement != null) movement.SetSpeedMultiplier(speedMultiplier);

        alive++;
    }

    public void OnEnemyDied()
    {
        alive = Mathf.Max(alive - 1, 0);
    }

}
