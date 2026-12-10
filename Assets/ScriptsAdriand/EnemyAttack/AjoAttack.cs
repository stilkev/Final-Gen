using UnityEngine;
using UnityEngine.AI;

public class AjoAttack : EnemyAttack
{
    [SerializeField, Range(1f, 6f)] float smellRadius = 3.5f;
    [SerializeField] float pushSpeed = 6f;
    [SerializeField] Transform smellVisual;
    private PlayerSounds playerSounds;

    protected override void Awake()
    {
        base.Awake();
        playerSounds = player.GetComponent<PlayerSounds>();
        range = smellRadius;

        // Evitamos que el ajo se acerque demasiado al jugador.
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) agent.stoppingDistance = smellRadius * 0.4f;

        // Ajustamos el círculo al tamaño del aura.
        if (smellVisual != null)
            smellVisual.localScale = new Vector3(smellRadius * 2f, 0.01f, smellRadius * 2f) / transform.lossyScale.x;
    }

    protected override void Update()
    {
        base.Update();
        // Solo empuja si tiene turno de ataque (máximo 3 atacantes a la vez).
        if (!HasAttackTurn() || !CanAttack()) return;

        // Empujamos al jugador en dirección contraria al ajo.
        Vector3 away = player.position - transform.position;
        away.y = 0f;
        player.Translate(away.normalized * pushSpeed * Time.deltaTime, Space.World);
    }


    protected override void Attack()
    {
        if (DamagePlayer(damage))
        {
            playerSounds?.PlaySniff();
            PlayAttackAnimation();
        }
    }


    // Mostramos el rango del aura en la Scene.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.6f, 0.9f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, smellRadius);
    }
}
