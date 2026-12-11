using UnityEngine;

public class CutleryProjectile : MonoBehaviour
{
    //Range, prefab will be throw. 
    private float maxRange = 10f;

    // Whit this vector, we can track cutlery's position.
    private Vector3 startPos;

    //speed which cutlery will be throw.
    private float speed = 60f;

    //get access to cutlery's rigid Body. 
    private Rigidbody rb;

    //checks if cutlery has hit enemy, if yes, stop damaging. 
    private bool hasHit = false;
    private bool hasImpacted = false;

    //Every cutlery has a different damage, so on Unity we will choose the damage for each. 
    public int damage;

    public bool IsFlying => rb != null && !rb.useGravity;

    void Start()
    {
        startPos = transform.position;

        //stores Cutlery rigid body in rb. 
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        //it faces the positive Z axis and  and stores the initial velocity. 
        rb.linearVelocity = transform.forward * speed;
    }

    void Update()
    {
        // if cutlery has gravity it is bc it already colided with something, so stop tracking position.
        if (rb.useGravity) return;

        //if distance is more than max Range:
        if (Vector3.Distance(startPos, transform.position) >= maxRange)
        {
            hasHit = true;              // Stop hitting
            EnablePostFlightPhysics();
            rb.linearVelocity *= 0.2f;  // decreases velocity. 
        }
    }

    void FixedUpdate()
    {
        if (!hasImpacted || rb == null) return;

        // Keep fallen cutlery flat on the ground so it doesn't wedge at awkward angles.
        Vector3 euler = rb.rotation.eulerAngles;
        Quaternion flatRot = Quaternion.Euler(0f, euler.y, 0f);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, flatRot, Time.fixedDeltaTime * 10f));
    }

    private void EnablePostFlightPhysics()
    {
        rb.useGravity = true;
        rb.linearDamping = 1.5f;
        rb.angularDamping = 4f;
        hasImpacted = true;
    }

    //decreases enemy's life. 
    private void OnCollisionEnter(Collision other)
    {
        //prevents from enable gravity if prefab is coliding with player. we need the gravity after a different colision. 
        if (other.gameObject.CompareTag("Player")) return;

        bool firstImpact = !hasImpacted;
        EnablePostFlightPhysics();

        if (firstImpact && other.contactCount > 0)
        {
            Vector3 normal = other.GetContact(0).normal;
            Vector3 vel = rb.linearVelocity;
            Vector3 horiz = new Vector3(vel.x, 0f, vel.z);
            if (horiz.sqrMagnitude > 25f)
                horiz = horiz.normalized * 5f;

            // Small upward pop when hitting a floor surface so it doesn't spear/bury into the floor.
            float vy = normal.y > 0.5f ? Mathf.Clamp(Mathf.Abs(vel.y) * 0.2f, 1.5f, 3.5f) : vel.y * 0.3f;
            rb.linearVelocity = new Vector3(horiz.x, vy, horiz.z);
            rb.angularVelocity *= 0.1f;
        }

        //enemy will be damaged if prefab is throw to them, not if enemy pass over the prefab on the ground.
        if (other.gameObject.CompareTag("Ground")) hasHit = true;

        //do not decrease enemy's life if it was damaged previously or prefab toched ground. 
        if (hasHit ) { return; }

        //we will decrease enemy's life now.
        EnemyController enemy = other.gameObject.GetComponentInParent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            hasHit = true;
        }
    }
}
