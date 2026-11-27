using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class StoveInteraction : MonoBehaviour
{
    public GameObject fire;
    private bool playerIsNear = false;
    private Coroutine turnOffCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
        }
        if (playerIsNear && Keyboard.current.eKey.wasPressedThisFrame)
        {

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
        }
    }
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
    }

    IEnumerator TurnOffStove()
    {
        yield return new WaitForSeconds(7);
        fire.gameObject.SetActive(false);
        turnOffCoroutine = null;
    }

}

