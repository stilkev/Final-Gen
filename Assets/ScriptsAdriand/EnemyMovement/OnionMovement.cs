using UnityEngine;
using UnityEngine.AI;

// La cebolla mantiene la distancia: se acerca si está lejos y huye si el jugador se acerca.
public class OnionMovement : EnemyChase
{
    [SerializeField] float minDistance = 6f;
    [SerializeField] float maxDistance = 7f;
    [SerializeField] float fleeDistance = 3f;

    protected override void Awake()
    {
        base.Awake();
        // Giramos la cebolla nosotros para que siempre mire al jugador.
        agent.updateRotation = false;
    }

    protected override void Update()
    {
        base.Update();
        LookAtPlayer();
    }

    protected override Vector3 GetTarget()
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        float distance = away.magnitude;
        Debug.Log($"Cebolla a {distance:F1}  (min {minDistance}, max {maxDistance})");

        // Lejos: se acerca. En rango: se queda quieta.
        if (distance > maxDistance) return player.position;
        if (distance >= minDistance) return transform.position;

        // Muy cerca: se aleja (si no hay espacio en el NavMesh, se queda quieta).
        Vector3 flee = transform.position + away.normalized * fleeDistance;
        return NavMesh.SamplePosition(flee, out NavMeshHit hit, 2f, agent.areaMask)
            ? hit.position
            : transform.position;
    }

    void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    // Mostramos las distancias en la Scene (amarillo = mínima, rojo = máxima).
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }
}
