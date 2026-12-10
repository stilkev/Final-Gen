using UnityEngine;
using UnityEngine.AI;

public class AjoAttack : EnemyAttack
{
    [SerializeField] float smellRadius = 3.5f;
    [SerializeField] float pushSpeed = 6f;
    [SerializeField] Transform smellVisual;

    protected override void Awake()
    {
        base.Awake();
        range = smellRadius;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) agent.stoppingDistance = smellRadius * 0.4f;

        if (smellVisual != null)
            smellVisual.localScale = new Vector3(smellRadius * 2f, 0.01f, smellRadius * 2f) / transform.lossyScale.x;
    }

    protected override void Update()
    {
        base.Update();
        if (!HasAttackTurn() || !CanAttack()) return;

        Vector3 away = player.position - transform.position;
        away.y = 0f;
        player.Translate(away.normalized * pushSpeed * Time.deltaTime, Space.World);
    }

    protected override void Attack() => DamagePlayer(damage);

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.6f, 0.9f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, smellRadius);
    }
}
