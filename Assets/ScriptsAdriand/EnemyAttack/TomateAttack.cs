using System.Collections;
using UnityEngine;

// El tomate marca el suelo bajo el jugador y salpica jugo tras un pequeño aviso.
public class TomateAttack : EnemyAttack
{
    [SerializeField] float windup = 0.5f;
    [SerializeField] float hitRadius = 1f;
    [SerializeField] LayerMask groundMask;
    [SerializeField] GameObject warningIndicatorPrefab;
    [SerializeField] JuiceStain juiceStainPrefab;

    TomateMovement movement;

    protected override void Awake()
    {
        base.Awake();
        movement = GetComponent<TomateMovement>();
    }

    protected override bool CanAttack() => movement.InAttackRange;

    protected override void Attack() => StartCoroutine(JuiceAttack());

    IEnumerator JuiceAttack()
    {
        IsAttacking = true;

        // Marcamos el punto donde está el jugador ahora.
        Vector3 target = GroundPointBelow(player.position);
        GameObject marker = warningIndicatorPrefab != null ? Instantiate(warningIndicatorPrefab, target, Quaternion.identity) : null;

        yield return new WaitForSeconds(windup);

        if (marker != null) Destroy(marker);

        // Si sigue en la marca recibe daño; si se movió, queda una mancha en el suelo.
        if (Vector3.Distance(GroundPointBelow(player.position), target) <= hitRadius)
        {
            DamagePlayer(damage);
        }
        else if (juiceStainPrefab != null)
        {
            Instantiate(juiceStainPrefab, target, Quaternion.identity);
        }
        IsAttacking = false;
    }

    // Buscamos el suelo justo debajo de una posición.
    Vector3 GroundPointBelow(Vector3 position)
    {
        if (Physics.Raycast(position + Vector3.up * 0.05f, Vector3.down, out RaycastHit hit, 5f, groundMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }
        return position;
    }
}
