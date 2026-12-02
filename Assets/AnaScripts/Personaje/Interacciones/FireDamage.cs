using UnityEngine;

public class FireDamage : MonoBehaviour
{
    //fire damage.
    private float damage = 2.5f;

    //Checks if player or enemy are coliding with fire. 
    private void OnTriggerStay(Collider other)
    {
        // if it is the enemy, reduces enemy's life.
        if (other.CompareTag("Enemy"))
        {
            EnemyTest enemy = other.GetComponentInParent<EnemyTest>();
            if (enemy != null)
            {
                enemy.enemyLife = Mathf.Max(0f, enemy.enemyLife - damage * Time.deltaTime);
            }
        }

        // if it is the player, reduces player's freshness. 
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.freshness = Mathf.Max(0f, player.freshness - damage * Time.deltaTime);
            }
        }
    }
}
