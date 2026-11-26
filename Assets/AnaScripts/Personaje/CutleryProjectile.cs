using UnityEngine;

public class CutleryProjectile : MonoBehaviour
{
    public float speed = 15f;
    private Rigidbody rb;
    private bool hasHit = false;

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
            other.gameObject.TryGetComponent<EnemyTest>(out EnemyTest enemy);
            enemy.enemyLife -= 10;
        }
           
    }
}
