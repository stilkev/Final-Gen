using UnityEngine;
using System.Collections;

// El tomate persigue al jugador, se detiene cuando está a distancia de ataque
// y salta a sillas y mesones usando los NavMesh Links.
public class TomateMovement : EnemyChase
{
    [SerializeField] float attackRange = 2f;
    [SerializeField] float maxHeightDifference = 0.8f;
    [SerializeField] float jumpHeight = 1.5f;
    [SerializeField] float jumpDuration = 0.5f;

    public bool InAttackRange { get; private set; }

    bool jumping;

    protected override void Awake()
    {
        base.Awake();
        // Los saltos los hacemos nosotros para que tengan arco.
        agent.autoTraverseOffMeshLink = false;
    }

    protected override void Update()
    {
        // Si llegó a un link, saltamos al otro lado.
        if (agent.isOnOffMeshLink && !jumping) StartCoroutine(Jump());

        // Mientras salta no ataca.
        if (jumping)
        {
            InAttackRange = false;
            return;
        }

        // Nos frenamos para atacar; si no, seguimos persiguiendo.
        InAttackRange = IsPlayerInRange();
        agent.isStopped = InAttackRange;
        if (!InAttackRange)
        {
            base.Update();
        }
    }

    // Medimos en horizontal y solo si estamos a la misma altura,
    // así no se queda atacando desde abajo cuando el jugador sube al mesón.
    bool IsPlayerInRange()
    {
        Vector3 offset = player.position - transform.position;
        if (Mathf.Abs(offset.y) > maxHeightDifference) return false;
        offset.y = 0f;
        return offset.magnitude <= attackRange;
    }

    IEnumerator Jump()
    {
        jumping = true;
        Vector3 start = transform.position;
        Vector3 end = agent.currentOffMeshLinkData.endPos + Vector3.up * agent.baseOffset;

        // Movemos en línea recta y sumamos una parábola para el arco.
        for (float t = 0f; t < 1f; t += Time.deltaTime / jumpDuration)
        {
            // Si murió a mitad del salto, paramos.
            if (!agent.enabled) yield break;

            transform.position = Vector3.Lerp(start, end, t) + Vector3.up * (jumpHeight * 4f * t * (1f - t));
            yield return null;
        }

        if (agent.enabled) agent.CompleteOffMeshLink();
        jumping = false;
    }
}
