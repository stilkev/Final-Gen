using UnityEngine;

public class CutleryProjectile : MonoBehaviour
{
    //speed which cutlery will be throw.
    private float speed = 60f;

    //get acces to cutlery's rigid Body. 
    private Rigidbody rb;

    //checks if cutlery has hit enemy, if yes, stop damaging. 
    private bool hasHit = false;

    //Every cutlery has a different damage, so on Unity we will choose the damage for each. 
    public int damage;

    void Start()
    {
        //stores Cutlery rigid body in rb. 
        rb = GetComponent<Rigidbody>();

        //it faces the positive Z axis and  and stores the initial velocity. 
        rb.linearVelocity = transform.forward * speed;
    }

    //Decreses enemy's life. 
    private void OnCollisionEnter(Collision other)
    {
        //prevents from enable gravity if prefab is coliding with player. we need the gravity after a different colision. 
        if (other.gameObject.CompareTag("Player")) return;

        //so prefab can now go down. 
        rb.useGravity = true;

        //enemy will be damaged if prefab is throw to them, not if enemy pass over the prefab on the ground.
        if (other.gameObject.CompareTag("Ground")) hasHit = true;

        //do not decress enemy's life if it was damaged previously or prefab toched ground. 
        if (hasHit ) { return; }

        //we will decress enemy's life now.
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
