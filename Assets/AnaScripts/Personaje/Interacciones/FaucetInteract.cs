using UnityEngine;
using UnityEngine.InputSystem;
public class FaucetInteract : MonoBehaviour

{
    //HUD references:
    public GameObject faucetInteractionUI;

    public GameObject puddles; //Game Object with puddles to show. 
    public float targetY = -0.32f; // on this Y, puddles will be shown.
    private bool playerIsNear = false;

    //Checks if player is near
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
        }
    }

    //checks if player has gone. 
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
        }
    }

    //shows puddles.
    private void Update()
    {
        //If player is near and press E, show puddles. 
        if (playerIsNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Vector3 newPos = puddles.transform.position;
            newPos.y = targetY;
            puddles.transform.position = newPos;
        }

        //shows interact message if player is near.
        faucetInteractionUI.SetActive(playerIsNear);
    }
}
