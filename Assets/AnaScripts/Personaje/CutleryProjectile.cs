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

    //Every cutlery has a different damage, so on Unity we will choose the damage for each. 
    public int damage;

    void Start()
    {
        startPos = transform.position;

        //stores Cutlery rigid body in rb. 
        rb = GetComponent<Rigidbody>();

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
            rb.useGravity = true;       // enables gravity so it can fall down.
            rb.linearVelocity *= 0.2f;  // decreases velocity. 
        }
    }

    //decreases enemy's life. 
    private void OnCollisionEnter(Collision other)
    {
        //prevents from enable gravity if prefab is coliding with player. we need the gravity after a different colision. 
        if (other.gameObject.CompareTag("Player")) return;

        //so prefab can now go down. 
        rb.useGravity = true;

        //enemy will be damaged if prefab is throw to them, not if enemy pass over the prefab on the ground.
        if (other.gameObject.CompareTag("Ground")) hasHit = true;

        //do not decrease enemy's life if it was damaged previously or prefab toched ground. 
        if (hasHit ) { return; }

        //we will decrease enemy's life now.
        if (other.gameObject.CompareTag("Enemy")) 
        {


            //stores enemy's script in "enemy"
            other.gameObject.TryGetComponent<EnemyController>(out EnemyController enemy);

            //update enemy's life.

            enemy.enemyLife -= damage;
            hasHit = true;
        }
    }
}
