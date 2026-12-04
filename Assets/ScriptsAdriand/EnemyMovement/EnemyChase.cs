using UnityEngine;
using UnityEngine.AI;

// Movimiento base de los enemigos: persiguen al jugador con el NavMesh.
public class EnemyChase : MonoBehaviour
{
    [SerializeField] protected float speed = 3f;
    [SerializeField] protected float repathInterval = 0.25f;
    [SerializeField] protected float waitDistance = 5f;

    protected NavMeshAgent agent;
    protected Transform player;
    float timer;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    protected virtual void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return;
        }

        // Recalculamos la ruta cada cierto tiempo, no cada frame.
        timer = repathInterval;
        agent.SetDestination(GetTarget());
    }

    // Se apunta a la lista de atacantes mientras está vivo (al morir se desactiva este script).
    protected virtual void OnEnable() => AttackLimiter.Register(transform);
    protected virtual void OnDisable() => AttackLimiter.Unregister(transform);

    // Punto al que va el enemigo. Cada verdura puede cambiarlo.
    protected virtual Vector3 GetTarget()
    {
        if (AttackLimiter.CanAttack(transform, player.position)) return player.position;

        // Ya hay 3 atacando: rodeamos al jugador a waitDistance, moviéndonos un poco de lado.
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = Vector3.forward;
        Vector3 side = Vector3.Cross(Vector3.up, away.normalized);
        return player.position + away.normalized * waitDistance + side * 1.5f;
    }

    // La usa el WaveManager al aparecer el enemigo para hacerlo más rápido.
    public void SetSpeedMultiplier(float multiplier)
    {
        agent.speed = speed * multiplier;
    }
}
