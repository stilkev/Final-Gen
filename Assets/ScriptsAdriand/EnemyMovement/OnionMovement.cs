using UnityEngine;
using UnityEngine.AI;

public class OnionMovement : EnemyChase
{
    [SerializeField] float minDistance = 6f;
    [SerializeField] float maxDistance = 7f;
    [SerializeField] float fleeDistance = 3f;

    protected override void Awake()
    {
        base.Awake();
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
        if (distance > maxDistance) return player.position;     // lejos: se acerca
        if (distance >= minDistance) return transform.position; // en rango: se queda quieto

        Vector3 flee = transform.position + away.normalized * fleeDistance; // se aleja
        return NavMesh.SamplePosition(flee,out NavMeshHit hit, 2f, agent.areaMask)
        ? hit.position 
        : transform.position; // si no hay espacio se queda quieto
    }
    
    void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f; 
        if(direction.sqrMagnitude > 0.01f)
        {
         transform.rotation = Quaternion.LookRotation(direction);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }
}
