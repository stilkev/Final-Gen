using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class StoveInteraction : MonoBehaviour
{
    //HUD references:
    public GameObject stoveInteractionUI;

    //Game object that will reflect fire.
    public GameObject fire;
    private bool playerIsNear = false;
    private Coroutine turnOffCoroutine; //timer to turn off the stove. 

    //Checks if player is near.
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

    //Enable fire Game Object if player is near and E key is pressed. 
    private void Update()
    {

        if (playerIsNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            fire.gameObject.SetActive(true);
            if (turnOffCoroutine != null)
            {
                StopCoroutine(turnOffCoroutine);
            }
            turnOffCoroutine = StartCoroutine(TurnOffStove()); ;
        }
        
        stoveInteractionUI.SetActive(playerIsNear);
    }

    // corutine 
    IEnumerator TurnOffStove()
    {
        yield return new WaitForSeconds(7);
        fire.gameObject.SetActive(false);
        turnOffCoroutine = null;
    }

}

