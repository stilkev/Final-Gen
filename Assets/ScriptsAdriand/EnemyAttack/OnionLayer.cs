using UnityEngine;

public class OnionLayer : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    [SerializeField] float damage = 5f;
    [SerializeField] float lifetime = 4f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);

    }
    
    void OnTriggerEnter(Collider other)
    {
         if (other.isTrigger || other.CompareTag("Enemy")) return;

        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerController playerController))
        {
            EnemyAttack.ApplyDamage(playerController, damage);
            // Aquí se llamará al efecto borroso cuando hagan esa tarea.
        }

        Destroy(gameObject);
    }
}
