using UnityEngine;

public class FireDamage : MonoBehaviour
{
    private float damage = 2.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyTest enemy = other.GetComponentInParent<EnemyTest>();
            if (enemy != null)
            {
                enemy.enemyLife = Mathf.Max(0f, enemy.enemyLife - damage * Time.deltaTime);
            }
        }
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
