using UnityEngine;

public class OnionAttack : EnemyAttack
{
  [SerializeField] OnionLayer layerPrefab; 
  [SerializeField] Transform firePoint;

  protected override void Attack()
  {
   if(layerPrefab == null )
    {
        return; 
    }
    Vector3 origin = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.5f;
        Instantiate(layerPrefab, origin, Quaternion.LookRotation(player.position - origin));
  } 
}
