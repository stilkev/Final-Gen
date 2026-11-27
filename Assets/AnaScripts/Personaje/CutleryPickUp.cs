using UnityEngine;
using UnityEngine.InputSystem;
public class CutleryPickup : MonoBehaviour
{
    public enum CutleryType
    {
        Fork,
        Knife,
        Spoon
    }
    public CutleryType cutleryType; // Menú desplegable en el Inspector
    private PlayerController playerNear;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = other.GetComponent<PlayerController>();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = null;
        }
    }
    private void Update()
    {
        if (playerNear == null) return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            switch (cutleryType)
            {
                case CutleryType.Fork:
                    playerNear.forks += 1;
                    break;
                case CutleryType.Knife:
                    playerNear.knive += 1;
                    break;
                case CutleryType.Spoon:
                    playerNear.spoons += 1;
                    break;
            }
            Destroy(gameObject);
        }
    }
}
