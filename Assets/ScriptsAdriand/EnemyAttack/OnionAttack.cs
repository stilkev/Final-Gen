using UnityEngine;

// La cebolla ataca a distancia lanzando capas.
public class OnionAttack : EnemyAttack
{
    [SerializeField] OnionLayer layerPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float minAttackDistance = 3f;


    OnionSounds onionSounds;

    protected override void Awake()
    {
        base.Awake();
        onionSounds = GetComponent<OnionSounds>();
    }

    protected override bool CanAttack()
  {
    float d = Vector3.Distance(transform.position, player.position);
    return d >= minAttackDistance && d <= range;
  }

  protected override void Attack()
  {
   if(layerPrefab == null )

    {
        float d = Vector3.Distance(transform.position, player.position);
        return d >= minAttackDistance && d <= range;
    }

  }
    protected override void Attack()
    {
        if (layerPrefab == null)
        {
            return;
        }

        onionSounds?.PlayAttack();

        Vector3 origin = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.5f;
        OnionLayer layer = Instantiate(layerPrefab, origin, Quaternion.LookRotation(player.position - origin));

        // La capa también pega más fuerte según la oleada.
        layer.MultiplyDamage(DamageMultiplier);
    }
}
