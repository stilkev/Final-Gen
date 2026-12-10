using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float distance = 9f;
    [SerializeField] float smoothTime = 0.3f;
    [SerializeField] float lookAheadDistance = 2f;
    [SerializeField] float lookAheadSpeed = 3f;

    Vector3 velocity;
    Vector3 lastTargetPos;
    Vector3 lookAhead;

    void Start()
    {
        if (target != null) lastTargetPos = target.position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Calculamos hacia dónde se movió el jugador en este frame.
        Vector3 move = target.position - lastTargetPos;
        move.y = 0f;
        lastTargetPos = target.position;

        // Adelantamos la cámara en esa dirección (o volvemos al centro si está quieto).
        Vector3 lookAheadGoal = move.sqrMagnitude > 0.00001f
            ? move.normalized * lookAheadDistance
            : Vector3.zero;

        lookAhead = Vector3.Lerp(lookAhead, lookAheadGoal, lookAheadSpeed * Time.deltaTime);

        // Movemos la cámara suavemente manteniendo su ángulo.
        Vector3 desired = target.position + lookAhead - transform.forward * distance;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
