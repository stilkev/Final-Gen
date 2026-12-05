using UnityEngine;
using UnityEngine.InputSystem;
public class FaucetInteract : MonoBehaviour

{
    //HUD references:
    public GameObject faucetInteractionUI;
    public KitchenSounds kitchenSounds;
    public GameObject waterVfx;

    public GameObject puddles; //Game Object with puddles to show. 
    public float targetY = -0.32f; // on this Y, puddles will be shown.
    private bool playerIsNear = false;
    public bool usedThisWave = false;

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
        if (playerIsNear && !usedThisWave && Keyboard.current.eKey.wasPressedThisFrame)
        {
            usedThisWave = true; //info for UI.

            Vector3 newPos = puddles.transform.position;
            newPos.y = targetY;
            puddles.transform.position = newPos;
            if (waterVfx != null)
            {
                waterVfx.SetActive(false);
                waterVfx.SetActive(true);
            }
            kitchenSounds?.PlayFaucet();
        }
        if (faucetInteractionUI != null)
            faucetInteractionUI.SetActive(playerIsNear && !usedThisWave);
    }

    public void ResetForNewWave()
    {
        usedThisWave = false;
    }
}
