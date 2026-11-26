using UnityEngine;
using System.Collections; 
public class TomateMovement : EnemyChase
{
  [SerializeField] float attackRange = 2f;
  
  public bool InAttackRange{get; private set;}
    
    // Update is called once per frame
    protected override void Update()
    {
        InAttackRange = Vector3.Distance(transform.position, player.position) <= attackRange;
        agent.isStopped = InAttackRange; // se frena para atacar
        if(!InAttackRange)
        {
            base.Update();
        }
    }
}
