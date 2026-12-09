using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class StoveInteraction : MonoBehaviour
{
    //HUD references:
    public GameObject stoveInteractionUI;
    public KitchenSounds kitchenSounds;

    public float stoveDuration = 14f;
    public float remainingTime = 14f;
    public bool isActive = false;
    public bool usedThisWave = false;

    //Game object that will reflect fire.
    public GameObject fire;
    
    private bool playerIsNear = false;
    private Coroutine turnOffCoroutine; //timer to turn off the stove. 

    private void Start()
    {
        remainingTime = stoveDuration;
    }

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
        if (playerIsNear && !usedThisWave && Keyboard.current.eKey.wasPressedThisFrame)
        {
            usedThisWave = true;
            isActive = true;
            fire.SetActive(true);
            kitchenSounds?.PlayStove();
            if (turnOffCoroutine != null) StopCoroutine(turnOffCoroutine);
            turnOffCoroutine = StartCoroutine(TurnOffStove());
        }
        if (stoveInteractionUI != null)
            stoveInteractionUI.SetActive(playerIsNear && !usedThisWave);
    }

    // corutine 
    IEnumerator TurnOffStove()
    {
        remainingTime = stoveDuration;
        while (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime;
            yield return null;
        }
        remainingTime = 0f;
        isActive = false;
        fire.SetActive(false);
        turnOffCoroutine = null;
    }

    public void ResetForNewWave()
    {
        usedThisWave = false;
        isActive = false;
        remainingTime = stoveDuration;
    }
}

