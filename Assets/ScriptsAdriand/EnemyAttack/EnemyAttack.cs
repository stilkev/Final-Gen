using UnityEngine;

// Base de los ataques de todos los enemigos. Cada verdura implementa su propio Attack().
public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float cooldown = 2f;
    [SerializeField] protected float range = 3f;

    protected Transform player;
    protected PlayerController playerController;
    EnemyController enemyController;
    float nextAttackTime;

    protected bool IsAttacking { get; set; }

    // Invulnerabilidad compartida por todos los enemigos: 0.5 s después de cada golpe.
    const float InvulnerabilityTime = 0.5f;
    static float playerInvulnerableUntil;

    protected virtual void Awake()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;
        playerController = playerObject.GetComponent<PlayerController>();
        enemyController = GetComponent<EnemyController>();
    }

    // Animación de ataque: cada verdura la llama al empezar su Attack().
    protected void PlayAttackAnimation() => enemyController?.PlayAttackAnimation();

    protected virtual void Update()
    {
        // Atacamos solo si no está ocupado, pasó el cooldown, tiene turno y está en rango.
        if (IsAttacking || Time.time < nextAttackTime || !HasAttackTurn() || !CanAttack()) return;
        nextAttackTime = Time.time + cooldown;
        Attack();
    }

    // La usa el WaveManager al aparecer el enemigo para que pegue más fuerte.
    protected float DamageMultiplier { get; private set; } = 1f;
    public void SetDamageMultiplier(float multiplier)
    {
        DamageMultiplier = multiplier;
        damage *= multiplier;
    }

    // Máximo 3 atacantes a la vez (AttackLimiter).
    protected bool HasAttackTurn() => AttackLimiter.CanAttack(transform, player.position);

    protected virtual bool CanAttack() =>
        Vector3.Distance(transform.position, player.position) <= range;

    protected abstract void Attack();


    protected bool DamagePlayer(float amount) => ApplyDamage(playerController, amount);
    public static bool ApplyDamage(PlayerController target, float amount)
    {
        if (target == null || Time.time < playerInvulnerableUntil) return false;

        Debug.Log($"Daño: -{amount}  |  Frescura: {target.freshness:F1}");
        playerInvulnerableUntil = Time.time + InvulnerabilityTime;
        target.freshness = Mathf.Max(target.freshness - amount, 0f);
        target.GetComponent<PlayerSounds>()?.PlayDamage();
        return true;
    }


}
