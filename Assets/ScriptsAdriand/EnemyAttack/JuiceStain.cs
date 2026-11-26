using UnityEngine;

public class JuiceStain : MonoBehaviour
{
   [SerializeField] float slowMultiplier = 0.5f; 
   [SerializeField] float lifetime = 6f;

   Transform playerInside; 
   Vector3 lasPosition; 

   void Start() => Destroy(gameObject, lifetime); 

   void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player"))
        {
            return; 
        }
        playerInside = other.transform;
        lasPosition = playerInside.position; 
    }
    
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerInside = null; 
        }
    }

    void LateUpdate()
    {
        if(playerInside != null)
        {
            Vector3 moved = playerInside.position - lasPosition; 
            moved.y = 0; 
            playerInside.position -= moved * (1 - slowMultiplier);
            lasPosition = playerInside.position; 
        }
    }
}
