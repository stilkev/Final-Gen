using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using System.Collections;

// El tomate persigue al jugador, se detiene cuando está a distancia de ataque
// y salta a sillas y mesones usando los NavMesh Links.
public class TomateMovement : EnemyChase
{
    [SerializeField] float attackRange = 2f;
    [SerializeField] float maxHeightDifference = 0.8f;
    [SerializeField] float jumpHeight = 1.5f;
    [SerializeField] float jumpDuration = 0.5f;
    // El salto dura más cuanto más alto o lejos va, hasta este máximo.
    [SerializeField] float maxJumpDuration = 1.3f;
    // Pequeña pausa al aterrizar antes de seguir persiguiendo.
    [SerializeField] float landingPause = 0.15f;
    // Cuánto puede desviarse de lado al saltar (los links de la mesa son muy anchos).
    [SerializeField] float maxSideJump = 1.5f;

    public bool InAttackRange { get; private set; }

    bool jumping;

    protected override void Awake()
    {
        base.Awake();
        // Los saltos los hacemos nosotros para que tengan arco.
        agent.autoTraverseOffMeshLink = false;
        MakeJumpsExpensive();
    }

    // Saltar "cuesta" más que andar: así solo suben a una silla si de verdad acorta mucho
    // el camino (o si el jugador está encima), y no cada vez que pasan al lado.
    [SerializeField] float jumpCost = 2f;
    static bool jumpsAdjusted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetJumps() => jumpsAdjusted = false;

    void MakeJumpsExpensive()
    {
        if (jumpsAdjusted) return;
        jumpsAdjusted = true;
        foreach (NavMeshLink link in FindObjectsByType<NavMeshLink>(FindObjectsSortMode.None))
        {
            if (link.agentTypeID == agent.agentTypeID) link.costModifier = jumpCost;
        }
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
        // Animación de salto de Kevin.
        if (TryGetComponent(out EnemyController controller)) controller.PlayJumpAnimation();
        Vector3 start = transform.position;
        Vector3 landing = FindLanding();
        Vector3 end = landing + Vector3.up * agent.baseOffset;

        // Duración y arco según la altura y la distancia del salto:
        // a una silla es corto, a un mesón alto tarda más y sube más.
        float height = Mathf.Abs(end.y - start.y);
        Vector3 flat = end - start;
        flat.y = 0f;
        float size = height + flat.magnitude;
        float duration = Mathf.Clamp(jumpDuration * Mathf.Sqrt(Mathf.Max(1f, size / 2f)), jumpDuration, maxJumpDuration);
        float arc = jumpHeight + height * 0.25f;
        // Miramos hacia donde vamos a saltar.
        if (flat.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(flat.normalized);

        // Movemos con suavizado (arranca y frena suave) y sumamos una parábola para el arco.
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            // Si murió a mitad del salto, paramos.
            if (!agent.enabled) yield break;

            float s = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(start, end, s) + Vector3.up * (arc * 4f * s * (1f - s));
            yield return null;
        }

        if (!agent.enabled) yield break;
        transform.position = end;
        agent.CompleteOffMeshLink();
        // Lo dejamos justo donde cayó (CompleteOffMeshLink lo pondría en el final del link,
        // que puede ser el hueco entre la mesa y una silla).
        agent.Warp(landing);

        // Aterrizaje: se queda quieto un momento en vez de salir corriendo.
        agent.isStopped = true;
        yield return new WaitForSeconds(landingPause);
        if (agent.enabled) agent.isStopped = false;
        jumping = false;
    }

    // Elegimos dónde aterrizar. Los links son anchos (el de la mesa abarca también las sillas),
    // así que el final que da Unity puede quedar en el aire entre la mesa y una silla.
    // Buscamos el punto del otro lado que queda enfrente del tomate y que tenga suelo de verdad.
    Vector3 FindLanding()
    {
        OffMeshLinkData data = agent.currentOffMeshLinkData;
        NavMeshLink link = agent.navMeshOwner as NavMeshLink;
        if (link == null) return data.endPos;

        // Lado de salida y lado de llegada del link en el mundo.
        Vector3 a = link.transform.TransformPoint(link.startPoint);
        Vector3 b = link.transform.TransformPoint(link.endPoint);
        Vector3 here = transform.position;
        Vector3 from = (here - a).sqrMagnitude <= (here - b).sqrMagnitude ? a : b;
        Vector3 to = from == a ? b : a;

        Vector3 dir = to - from;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return data.endPos;
        Vector3 side = Vector3.Cross(Vector3.up, dir.normalized);

        // Desplazamiento lateral del tomate dentro del ancho del link.
        float half = link.width * 0.5f;
        float offset = Mathf.Clamp(Vector3.Dot(here - from, side), -half, half);

        NavMeshQueryFilter filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };

        // Si el final que eligió Unity tiene suelo y no queda muy de lado, lo usamos:
        // es el que sigue mejor el camino (por ejemplo, bajar por el lado del jugador).
        float endOffset = Vector3.Dot(data.endPos - to, side);
        if (Mathf.Abs(endOffset - offset) <= maxSideJump &&
            NavMesh.SamplePosition(data.endPos, out NavMeshHit endHit, 0.5f, filter) &&
            Mathf.Abs(endHit.position.y - to.y) < 0.4f)
        {
            return endHit.position;
        }

        // Si no, probamos enfrente y luego cada vez más a los lados hasta encontrar suelo a la altura del final.
        for (float step = 0f; step <= link.width; step += 0.25f)
        {
            for (int sign = 1; sign >= -1; sign -= 2)
            {
                float o = offset + step * sign;
                if (o < -half || o > half) continue;

                Vector3 probe = to + side * o;
                if (NavMesh.SamplePosition(probe, out NavMeshHit hit, 0.5f, filter) &&
                    Mathf.Abs(hit.position.y - to.y) < 0.4f)
                {
                    return hit.position;
                }
                if (step == 0f) break;
            }
        }
        return data.endPos;
    }
}
