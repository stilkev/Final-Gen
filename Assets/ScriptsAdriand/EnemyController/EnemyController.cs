using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;


// Vida y muerte de los enemigos. Avisa al WaveManager cuando uno muere.

using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] public float enemyLife = 30f;
    [SerializeField] float destroyDelay = 1f;
    [SerializeField] float killY = -20f;


    public bool IsDead { get; protected set; }

    //Slider linked to enemy's life. 
    public Slider enemyLifeSlider;

  

    public float EnemyLife => enemyLife;
    EnemyChase movement;
    EnemyAttack attack;
    NavMeshAgent agent;



    private EnemySoundsBase enemySounds;

    [Header("Animaciones")]
    // Si lo dejamos vacío, buscamos el Animator en el enemigo o en su modelo hijo.
    [SerializeField] Animator animator;
    [SerializeField] string attackTrigger = "Attack";
    [SerializeField] string damageTrigger = "Damage";
    [SerializeField] string dieTrigger = "Die";

    Collider col;

    protected virtual void Awake()
    {
        movement = GetComponent<EnemyChase>();
        attack = GetComponent<EnemyAttack>();
        agent = GetComponent<NavMeshAgent>();
        col = GetComponentInChildren<Collider>();
        enemySounds = GetComponent<EnemySoundsBase>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    // Lo llaman los scripts de ataque de cada enemigo.
    public void PlayAttackAnimation()
    {
        if (!IsDead) SetAnimTrigger(attackTrigger);
    }

    // Lanzamos el trigger solo si el Animator lo tiene, así no salen avisos en consola.
    void SetAnimTrigger(string trigger)
    {
        if (HasTrigger(trigger)) animator.SetTrigger(trigger);
    }

    bool HasTrigger(string trigger)
    {
        if (animator == null || animator.runtimeAnimatorController == null || string.IsNullOrEmpty(trigger)) return false;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger && p.name == trigger) return true;
        }
        return false;
    }

    // La usa el WaveManager al aparecer el enemigo.
    public void SetLifeMultiplier(float multiplier) => enemyLife *= multiplier;

    public virtual void TakeDamage(float damage)
    {
        Debug.Log($"{name} recibió daño: {damage}");
        if (IsDead) return;

        enemyLife = Mathf.Max(enemyLife - damage, 0f);
        if (enemyLife <= 0)
        {
            Die();
        }

        else
        {
            enemySounds?.PlayDamage();
            SetAnimTrigger(damageTrigger);
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{name} murió");
        IsDead = true;

        // Avisamos a la oleada para que descuente este enemigo.

        enemySounds?.PlayDeath();

        // Animación de muerte. destroyDelay debe durar lo mismo que el clip.
        if (HasTrigger(attackTrigger)) animator.ResetTrigger(attackTrigger);
        if (HasTrigger(damageTrigger)) animator.ResetTrigger(damageTrigger);
        SetAnimTrigger(dieTrigger);

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnEnemyDied();
        }

        // Apagamos movimiento, ataque y colisiones antes de destruirlo.
        if (movement != null)
        {
            movement.enabled = false;
        }
        if (attack != null)
        {
            attack.StopAllCoroutines();
            attack.enabled = false;
        }
        if (agent != null)
        {
            agent.enabled = false;
        }
        if (col != null)
        {
            col.enabled = false;
        }

        // Lanzamos el efecto de muerte si el enemigo tiene uno.
        if (TryGetComponent(out EnemyDeathFX deathFX)) deathFX.Play();

        Destroy(gameObject, destroyDelay);
    }

    // Prueba desde el menú del componente en el Inspector.
    [ContextMenu("Probar daño (10)")]
    void TestDamage() => TakeDamage(10f);


    private void Update()
    {

        // Se cayó del mapa: muere y cuenta como eliminado para la oleada.
        // Si la vida llegó a 0 por cualquier vía (cubiertos, fuego...), muere.
        if (!IsDead && enemyLife <= 0f)
        {
             Die();
            return;
        }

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

        // Tecla K para probar daño.
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            TakeDamage(10f);
        }

        
    }
}
