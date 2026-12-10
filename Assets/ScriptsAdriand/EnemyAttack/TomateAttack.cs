using System.Collections;
using UnityEngine;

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
        Vector3 target = GroundPointBelow(player.position); 

         GameObject marker = warningIndicatorPrefab != null ? Instantiate(warningIndicatorPrefab, target, Quaternion.identity) : null;

        yield return new WaitForSeconds(windup); 
        
        if(marker != null) Destroy(marker);

        if(Vector3.Distance(GroundPointBelow(player.position),target) <= hitRadius)
        {
            DamagePlayer(damage);

        }else if(juiceStainPrefab != null)
        {
            Instantiate(juiceStainPrefab, target, Quaternion.identity);
        }
        IsAttacking = false;

    }

    Vector3 GroundPointBelow(Vector3 position)
    {
       if(Physics.Raycast(position + Vector3.up * 0.05f, Vector3.down, out RaycastHit hit, 5f, groundMask,QueryTriggerInteraction.Ignore))
       {
            return hit.point;
       }
         return position;
    }

}

