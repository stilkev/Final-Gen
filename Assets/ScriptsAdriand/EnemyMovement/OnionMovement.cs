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
        float distance = away.magnitude; 

        if(distance < maxDistance )
        {

        return player.position; // lejos se acerca 

        }else if(distance >= minDistance)
        {

         return transform.position; // se queda quieto 

        }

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
}
