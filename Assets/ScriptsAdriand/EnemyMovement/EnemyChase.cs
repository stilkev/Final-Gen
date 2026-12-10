using UnityEngine;
using UnityEngine.AI;

// Movimiento base de los enemigos: persiguen al jugador con el NavMesh.
public class EnemyChase : MonoBehaviour
{
    [SerializeField] protected float speed = 3f;
    [SerializeField] protected float repathInterval = 0.25f;
    [SerializeField] protected float waitDistance = 5f;

    protected NavMeshAgent agent;
    protected Transform player;
    float timer;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    protected virtual void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return;
        }

        // Recalculamos la ruta cada cierto tiempo, no cada frame.
        timer = repathInterval;
        agent.SetDestination(GetTarget());
    }

    // Se apunta a la lista de atacantes mientras está vivo (al morir se desactiva este script).
    protected virtual void OnEnable() => AttackLimiter.Register(transform);
    protected virtual void OnDisable() => AttackLimiter.Unregister(transform);

    // Punto al que va el enemigo. Cada verdura puede cambiarlo.
    protected virtual Vector3 GetTarget()
    {
        // Vamos al suelo que hay bajo el jugador, no a su posición:
        // si salta junto a una silla, su punto más cercano del NavMesh sería el asiento
        // y los tomates subirían y bajarían sin parar.
        Vector3 playerGround = PlayerGroundPoint();
        if (AttackLimiter.CanAttack(transform, player.position)) return playerGround;

        // Si está encima de un mueble y el jugador abajo, primero baja yendo hacia él.
        if (transform.position.y - playerGround.y > 1.5f) return playerGround;

        // Ya hay 3 atacando: rodeamos al jugador a waitDistance, moviéndonos un poco de lado.
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = Vector3.forward;
        Vector3 side = Vector3.Cross(Vector3.up, away.normalized);
        Vector3 wanted = playerGround + away.normalized * waitDistance + side * 1.5f;

        // En las esquinas ese punto cae detrás de la pared: lo recortamos al suelo alcanzable.
        return ClampToReachable(playerGround, wanted);
    }

    // Punto del suelo (o del mueble) que hay justo debajo del jugador.
    protected Vector3 PlayerGroundPoint()
    {
        RaycastHit[] hits = Physics.RaycastAll(player.position + Vector3.up * 0.1f, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        Vector3 point = player.position;
        foreach (RaycastHit hit in hits)
        {
            // Saltamos al propio jugador y a los enemigos.
            if (hit.collider.transform.IsChildOf(player) || hit.collider.CompareTag("Enemy")) continue;
            if (hit.distance < best)
            {
                best = hit.distance;
                point = hit.point;
            }
        }
        return point;
    }

    NavMeshPath testPath;

    // Devuelve un destino al que el enemigo puede llegar de verdad.
    // Así nunca queda dentro de una pared, encima del muro o fuera de la sala.
    protected Vector3 ClampToReachable(Vector3 from, Vector3 to)
    {
        NavMeshQueryFilter filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        if (testPath == null) testPath = new NavMeshPath();

        // Si el punto está en el NavMesh, a la misma altura (no encima de una silla o un mueble)
        // y se llega andando, sirve tal cual.
        if (NavMesh.SamplePosition(to, out NavMeshHit end, 1.5f, filter) &&
            Mathf.Abs(end.position.y - to.y) < 1f &&
            HasFlatPath(end.position, filter))
        {
            return end.position;
        }

        // Si no (detrás de la pared, fuera de la sala...), recorremos el suelo desde "from"
        // hacia el punto y nos quedamos en el último sitio alcanzable.
        if (NavMesh.SamplePosition(from, out NavMeshHit start, 2f, filter))
        {
            NavMesh.Raycast(start.position, to, out NavMeshHit edge, filter);
            if (HasFlatPath(edge.position, filter)) return edge.position;
        }

        // Si para llegar tendría que subir o bajar de un mueble, mejor espera donde está.
        return transform.position;
    }

    // Hay camino completo y sin saltos (ninguna esquina cambia de altura).
    // Así los que esperan no suben y bajan de las sillas sin parar.
    bool HasFlatPath(Vector3 point, NavMeshQueryFilter filter)
    {
        if (!NavMesh.CalculatePath(transform.position, point, filter, testPath) ||
            testPath.status != NavMeshPathStatus.PathComplete) return false;

        float y = testPath.corners.Length > 0 ? testPath.corners[0].y : transform.position.y;
        foreach (Vector3 corner in testPath.corners)
        {
            if (Mathf.Abs(corner.y - y) > 1f) return false;
        }
        return true;
    }

    // La usa el WaveManager al aparecer el enemigo para hacerlo más rápido.
    public void SetSpeedMultiplier(float multiplier)
    {
        agent.speed = speed * multiplier;
    }
}
