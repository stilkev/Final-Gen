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

    protected virtual Vector3 GetTarget() => player.position; 
    public void SetSpeedMultiplier(float multiplier)
    {
        agent.speed = speed * multiplier;
    }

    // Update is called once per frame

}
