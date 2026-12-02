using UnityEngine;

public class BillBoard : MonoBehaviour
{
    private void LateUpdate()
    {
        Camera camera = Camera.main; //Camera Billboard will use for reference. 
        transform.LookAt(transform.position + camera.transform.forward); //Align Billboard with Camera. 
    }

}
