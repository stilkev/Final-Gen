using UnityEngine;

public class BillBoard : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void LateUpdate()
    {
        Camera camera = Camera.main;
        transform.LookAt(transform.position + camera.transform.forward);
        
    }

}
