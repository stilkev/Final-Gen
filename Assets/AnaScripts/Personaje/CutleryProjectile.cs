using UnityEngine;

public class CutleryProjectile : MonoBehaviour
{
    private float speed = 60f;
    private Rigidbody rb;
    private bool hasHit = false;
    public int damage;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        
    }

   
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player")) return;

        rb.useGravity = true;

        if (hasHit ) { return; }

        hasHit = true;

        if (other.gameObject.CompareTag("Enemy")) 
        {
            other.gameObject.TryGetComponent<EnemyController>(out EnemyController enemy);
            enemy.enemyLife -= damage;
        }
    }
}
