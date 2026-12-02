using UnityEngine;
using UnityEngine.InputSystem;
public class CutleryPickup : MonoBehaviour
{
    public enum CutleryType
    {
        Fork,
        Knive,
        Spoon
    }
    public CutleryType cutleryType; // Menú desplegable en el Inspector
    public PlayerController player;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.gameObject.GetComponentInParent<PlayerController>();
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = null;
        }
    }
    private void Update()
    {
        if (player == null) return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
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
            Destroy(gameObject);
        }
    }
}
