using System.Collections.Generic;
using UnityEngine;

// Ayuda al jugador: pone charcos de curación garantizados al empezar cada oleada
// y uno extra (ayuda silenciosa) si una pausa empieza con poca frescura.
public class PuddleSpawner : MonoBehaviour
{
    [SerializeField] GameObject puddlePrefab;
    [SerializeField] Transform[] puddlePoints;
    [Tooltip("Si la pausa empieza con menos frescura que este porcentaje, aparece un charco extra")]
    [SerializeField, Range(0f, 100f)] float extraBelowFreshness = 30f;
    [SerializeField] float maxFreshness = 100f;
    [SerializeField] PlayerController player;

    // Qué charco hay en cada punto, para no poner dos en el mismo sitio
    readonly Dictionary<Transform, GameObject> placed = new Dictionary<Transform, GameObject>();

    void Awake()
    {
        if (player == null) player = FindFirstObjectByType<PlayerController>();
    }

    // La llama el WaveManager al empezar una oleada
    public void OnWaveStarted(int amount)
    {
        List<Transform> free = FreePoints();
        for (int i = 0; i < amount && free.Count > 0; i++)
        {
            int index = Random.Range(0, free.Count);
            Place(free[index]);
            free.RemoveAt(index);
        }
    }

    // La llama el WaveManager al empezar una pausa
    public void OnPauseStarted()
    {
        if (player == null) return;
        float percent = player.freshness / maxFreshness * 100f;
        if (percent >= extraBelowFreshness) return;

        // Ayuda silenciosa: un charco en el punto libre más cercano al jugador
        Transform nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (Transform point in FreePoints())
        {
            float d = Vector3.Distance(point.position, player.transform.position);
            if (d < nearestDistance)
            {
                nearestDistance = d;
                nearest = point;
            }
        }
        if (nearest != null) Place(nearest);
    }

    List<Transform> FreePoints()
    {
        List<Transform> free = new List<Transform>();
        foreach (Transform point in puddlePoints)
        {
            if (point == null) continue;
            // Si el charco de ese punto ya se usó (se destruye), el punto vuelve a estar libre
            if (placed.TryGetValue(point, out GameObject puddle) && puddle != null) continue;
            free.Add(point);
        }
        return free;
    }

    void Place(Transform point)
    {
        if (puddlePrefab == null) return;
        placed[point] = Instantiate(puddlePrefab, point.position, puddlePrefab.transform.rotation);
    }
}
