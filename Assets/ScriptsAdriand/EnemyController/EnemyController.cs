using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem; 
public class EnemyController : MonoBehaviour
{
     [SerializeField] protected float enemyLife = 30f;
    [SerializeField] float destroyDelay = 1f;

    public bool IsDead{get; protected set;}
    EnemyChase movement;
    EnemyAttack attack;
    NavMeshAgent agent; 
    Collider col;
    
    protected virtual void Awake()
    {
        movement = GetComponent<EnemyChase>();
        attack = GetComponent<EnemyAttack>();
        agent = GetComponent<NavMeshAgent>();
        col = GetComponent<Collider>();
    }

    public virtual void TakeDamage(float damage)
    {
        Debug.Log($"{name} recibió daño: {damage}");
        if(IsDead) return;

        enemyLife = Mathf.Max(enemyLife - damage, 0f);
        if(enemyLife <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{name} murió");
        IsDead = true;
        if (WaveManager.Instance != null)
        {
           WaveManager.Instance.OnEnemyDied(); 
        }
        
        if(movement != null)
        {
            movement.enabled = false;
        }
        if(attack != null)
        {
            attack.StopAllCoroutines();
            attack.enabled = false;
        }
        if(agent != null)
        {
            agent.enabled = false;
        }
        if(col != null)
        {
            col.enabled = false;    
        }

        Destroy(gameObject, destroyDelay);
    }
    [ContextMenu("Probar daño (10)")]
    void TestDamage() => TakeDamage(10f);

    private void Update()
    {
        if(Keyboard.current.kKey.wasPressedThisFrame)
        {
            TakeDamage(10f);
        }
    }
}
