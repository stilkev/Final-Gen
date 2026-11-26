using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 10f;
    [SerializeField] private float smoothTime = 5f;

    Vector3 velocity;
   
    void LateUpdate()
    {
        if(target == null)
        {
            return;
        }
            Vector3 desired = target.position - transform.forward * distance;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime); 
    }
}
