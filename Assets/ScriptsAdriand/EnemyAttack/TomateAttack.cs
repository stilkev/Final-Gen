using System.Collections;
using UnityEngine;

// El tomate marca el suelo bajo el jugador y salpica jugo tras un pequeño aviso.
public class TomateAttack : EnemyAttack
{
    [SerializeField] float windup = 0.5f;
    [SerializeField] float hitRadius = 1f;
    [SerializeField] LayerMask groundMask;
    [SerializeField] GameObject warningIndicatorPrefab;
    [SerializeField] JuiceStain juiceStainPrefab;


    TomateMovement movement;


    private TomateSounds tomateSounds;

    [Header("Efecto de jugo de tomate")]
    [SerializeField] Transform spitOrigin;
    [SerializeField] float spitFlightTime = 0.32f;
    [SerializeField] Color juiceColor = new Color(0.85f, 0.06f, 0.06f, 1f);
    [SerializeField] Material customJuiceMaterial;
    [SerializeField] ParticleSystem customSpitVfxPrefab;
    [SerializeField] bool spawnStainOnHit = false;

    TomateMovement movement;
    GameObject activeMarker;


    protected override void Awake()
    {
        base.Awake();
        movement = GetComponent<TomateMovement>();

        tomateSounds = GetComponent<TomateSounds>();
    }

    void OnDestroy()
    {
        if (activeMarker != null) Destroy(activeMarker);

    }

    protected override bool CanAttack() => movement.InAttackRange;

    protected override void Attack() => StartCoroutine(JuiceAttack());

    IEnumerator JuiceAttack()
    {
        IsAttacking = true;


        // Marcamos el punto donde está el jugador ahora.
        Vector3 target = GroundPointBelow(player.position);
        GameObject marker = warningIndicatorPrefab != null ? Instantiate(warningIndicatorPrefab, target, Quaternion.identity) : null;

        yield return new WaitForSeconds(windup);

        if (marker != null) Destroy(marker);

        // Si sigue en la marca recibe daño; si se movió, queda una mancha en el suelo.
        if (Vector3.Distance(GroundPointBelow(player.position), target) <= hitRadius)
        {
            DamagePlayer(damage);
        }
        else if (juiceStainPrefab != null)
        {
            Instantiate(juiceStainPrefab, target, Quaternion.identity);
        }
        IsAttacking = false;

        tomateSounds?.PlayVomitAttack();
        Vector3 target = GroundPointBelow(player.position);

        activeMarker = warningIndicatorPrefab != null
            ? Instantiate(warningIndicatorPrefab, target, Quaternion.identity)
            : null;

        // Durante el windup, el tomate gira suavemente hacia el punto objetivo
        float elapsed = 0f;
        while (elapsed < windup)
        {
            FacePoint(target, 12f * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (activeMarker != null)
        {
            Destroy(activeMarker);
            activeMarker = null;
        }

        // Lanza el chorro de jugo de tomate rojo desde el frente del tomate hacia el objetivo
        Vector3 origin = spitOrigin != null
            ? spitOrigin.position
            : transform.position + Vector3.up * 0.45f + transform.forward * 0.35f;

        SpawnSpitEffect(origin, target);

        yield return new WaitForSeconds(spitFlightTime);

        TomatoJuiceVFX.SpawnImpactSplash(target, juiceColor, customJuiceMaterial);

        bool hitPlayer = Vector3.Distance(GroundPointBelow(player.position), target) <= hitRadius;
        if (hitPlayer)
        {
            DamagePlayer(damage);
        }

        if ((!hitPlayer || spawnStainOnHit) && juiceStainPrefab != null)
        {
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Instantiate(juiceStainPrefab, target + Vector3.up * 0.02f, randomRotation);
        }

        IsAttacking = false;
    }

    void SpawnSpitEffect(Vector3 origin, Vector3 target)
    {
        if (customSpitVfxPrefab != null)
        {
            Vector3 dir = target - origin;
            Quaternion rot = dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir.normalized) : transform.rotation;
            ParticleSystem vfx = Instantiate(customSpitVfxPrefab, origin, rot);
            Destroy(vfx.gameObject, spitFlightTime + 1f);
            return;
        }

        TomatoJuiceVFX.SpawnSpitStream(origin, target, spitFlightTime, juiceColor, customJuiceMaterial);
    }

    void FacePoint(Vector3 point, float t)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion targetRot = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Mathf.Clamp01(t));

    }

    // Buscamos el suelo justo debajo de una posición.
    Vector3 GroundPointBelow(Vector3 position)
    {
                if (Physics.Raycast(position + Vector3.up * 0.05f, Vector3.down, out RaycastHit hit, 5f, groundMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }
        return position;

        RaycastHit[] hits = Physics.RaycastAll(
            position + Vector3.up * 0.5f,
            Vector3.down,
            5f,
            groundMask,
            QueryTriggerInteraction.Ignore
        );

        float closestDistance = float.MaxValue;
        Vector3 bestPoint = position;
        bool foundGround = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null) continue;
            if (hit.collider.CompareTag("Player") || hit.collider.CompareTag("Enemy")) continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                bestPoint = hit.point;
                foundGround = true;
            }
        }

        return foundGround ? bestPoint : position;

    }
}
