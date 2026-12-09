using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class CutleryPickup : MonoBehaviour
{
    //We will choose in Unity the cutlery type for every prefab
    public enum CutleryType
    {
        Fork,
        Knive,
        Spoon
    }
    public CutleryType cutleryType;

    //we will store PlayerController script in player variable. 
    public PlayerController player;


    //Checks if cutlery is colliding with player. 
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //if it is the player, save Player's script in "player"
            player = collision.gameObject.GetComponentInParent<PlayerController>();
        }
    }

    //checks if player has gone. 
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = null;
        }
    }

    //if we have the player's script it is bc player is near, so if it is near, adds cutlery to player's inventory. 
    private void Update()
    {
        if (player == null) return;
        {
            //checks which cutlery prefab is and adds cutlery to player's inventory. 
            switch (cutleryType)
            {
                
                case CutleryType.Fork:
                    player.forks += 1;
                    break;
                case CutleryType.Knive:
                    player.knive += 1;
                    break;
                case CutleryType.Spoon:
                    player.spoons += 1;
                    break;
            }

            player.GetComponent<PlayerSounds>().PlayPickup();

            //Then, destroy game object. "player has picked up cutlery"
            Destroy(gameObject);
        }
    }
}
