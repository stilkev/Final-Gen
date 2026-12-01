using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float cooldown = 2f;
    [SerializeField] protected float range = 3f;

    protected Transform player;
    protected PlayerController playerController;
    float nextAttackTime;

    protected bool IsAttacking { get; set; }

    // Invulnerabilidad compartida por todos los enemigos: 0.5 s después de cada golpe
    const float InvulnerabilityTime = 0.5f;
    static float playerInvulnerableUntil;

    protected virtual void Awake()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;
        playerController = playerObject.GetComponent<PlayerController>();
    }

    protected virtual void Update()
    {
        if (IsAttacking || Time.time < nextAttackTime || !CanAttack()) return;
        nextAttackTime = Time.time + cooldown;
        Attack();
    }

    protected virtual bool CanAttack() =>
        Vector3.Distance(transform.position, player.position) <= range;

    protected abstract void Attack();

    protected void DamagePlayer(float amount) => ApplyDamage(playerController, amount);

    // Pública y estática para que la use también la capa de cebolla
    public static void ApplyDamage(PlayerController target, float amount)
    {   
        if (target == null || Time.time < playerInvulnerableUntil) return;
        Debug.Log($"Daño: -{amount}  |  Frescura: {target.freshness:F1}");
        playerInvulnerableUntil = Time.time + InvulnerabilityTime;
        target.freshness = Mathf.Max(target.freshness - amount, 0f);
    }
}