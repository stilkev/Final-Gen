using UnityEngine;
using UnityEngine.InputSystem;
public class FaucetInteract : MonoBehaviour
{
    public GameObject puddles;
    public float targetY = -0.32f;
    private bool playerIsNear = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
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
            Vector3 newPos = puddles.transform.position;
            newPos.y = targetY;
            puddles.transform.position = newPos;
        }
    }
}
