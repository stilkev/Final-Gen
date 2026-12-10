using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] protected float speed = 3f;
    [SerializeField] protected float repathInterval = 0.25f;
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
     if(timer > 0f)
        {
            return;
        }
        timer = repathInterval; // para que la ruta no se calcule cada frame
        agent.SetDestination(GetTarget());
    }

    [Tooltip("Distancia a la que espera el enemigo cuando ya hay 3 atacando")]
    [SerializeField] protected float waitDistance = 5f;

    // Se apunta a la lista de atacantes mientras está vivo (al morir se desactiva este script)
    protected virtual void OnEnable() => AttackLimiter.Register(transform);
    protected virtual void OnDisable() => AttackLimiter.Unregister(transform);

    protected virtual Vector3 GetTarget()
    {
        if (AttackLimiter.CanAttack(transform, player.position)) return player.position;

        // Ya hay 3 atacando: rodea al jugador a waitDistance, moviéndose un poco de lado
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = Vector3.forward;
        Vector3 side = Vector3.Cross(Vector3.up, away.normalized);
        return player.position + away.normalized * waitDistance + side * 1.5f;
    }
    public void SetSpeedMultiplier(float multiplier)
    {
        agent.speed = speed * multiplier;
    }

    // Update is called once per frame

}
