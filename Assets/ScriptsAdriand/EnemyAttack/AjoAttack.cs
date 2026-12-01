using UnityEngine;

public class AjoAttack : EnemyAttack
{
    [SerializeField]float pushSpeed = 6f; 

    protected override void Update()
    {
        base.Update();
        if(CanAttack() )
        {
        Vector3 away = player.position - transform.position;
        away.y = 0;
        player.Translate(away.normalized * pushSpeed * Time.deltaTime, Space.World);

        }
        
    }

    protected override void Attack() => DamagePlayer(damage);
}
