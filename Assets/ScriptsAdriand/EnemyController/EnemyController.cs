using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class EnemyController : MonoBehaviour
{

    [SerializeField] public float enemyLife = 30f;

    [SerializeField] float destroyDelay = 1f;
    [Tooltip("Si el enemigo cae por debajo de esta altura muere y cuenta como eliminado")]
    [SerializeField] float killY = -20f;

    //Slider linked to enemy's life. 
    public Slider enemyLifeSlider;

    public bool IsDead{get; protected set;}
    public float EnemyLife => enemyLife;
    EnemyChase movement;
    EnemyAttack attack;
    NavMeshAgent agent;

    private EnemySoundsBase enemySounds;
    Collider col;
    
    protected virtual void Awake()
    {
        movement = GetComponent<EnemyChase>();
        attack = GetComponent<EnemyAttack>();
        agent = GetComponent<NavMeshAgent>();
        col = GetComponentInChildren<Collider>();
        enemySounds = GetComponent<EnemySoundsBase>();
    }

    // La usa el WaveManager al aparecer el enemigo
    public void SetLifeMultiplier(float multiplier) => enemyLife *= multiplier;

    public virtual void TakeDamage(float damage)
    {
        Debug.Log($"{name} recibió daño: {damage}");
        if(IsDead) return;

        enemyLife = Mathf.Max(enemyLife - damage, 0f);
        if(enemyLife <= 0)
        {
            Die();
        }

        else enemySounds?.PlayDamage();
    }

    protected virtual void Die()
    {
        Debug.Log($"{name} murió");
        IsDead = true;
        enemySounds?.PlayDeath();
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

        // Lanzamos el efecto de muerte si el enemigo tiene uno.
        if (TryGetComponent(out EnemyDeathFX deathFX)) deathFX.Play();

        Destroy(gameObject, destroyDelay);
    }
    [ContextMenu("Probar daño (10)")]
    void TestDamage() => TakeDamage(10f);


    private void Update()
    {

        //if the value on enemy's slider is different from current enemy's life, update the value. 
        if (enemyLifeSlider.value != enemyLife)
        {
            enemyLifeSlider.value = enemyLife;
        }

        // Se cayó del mapa: muere y cuenta como eliminado para la oleada
        if (!IsDead && transform.position.y < killY)
        {
            Die();
            return;
        }

        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            TakeDamage(10f);
        }

        
    }
}
