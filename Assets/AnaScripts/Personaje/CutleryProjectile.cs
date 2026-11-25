using UnityEngine;

public class CutleryProjectile : MonoBehaviour
{
    public float speed = 15f;
    private Rigidbody rb;
    public float lifetime = 5f;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

   
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        // Evita destruirse al rozar al propio jugador o un charco
        if (!other.CompareTag("Enemy")) return;
        // Aquí luego puedes agregar daño a enemigos si other.CompareTag("Enemy")
        Destroy(gameObject);
    }
}
