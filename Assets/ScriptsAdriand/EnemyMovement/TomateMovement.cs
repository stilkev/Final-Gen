using UnityEngine;
using System.Collections;

// El tomate persigue al jugador y se detiene cuando está a distancia de ataque.
public class TomateMovement : EnemyChase
{
    [SerializeField] float attackRange = 2f;

    public bool InAttackRange { get; private set; }

    protected override void Update()
    {
        // Nos frenamos para atacar; si no, seguimos persiguiendo.
        InAttackRange = Vector3.Distance(transform.position, player.position) <= attackRange;
        agent.isStopped = InAttackRange;
        if (!InAttackRange)
        {
            base.Update();
        }
    }
}
