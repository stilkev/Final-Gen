using System.Collections.Generic;
using UnityEngine;

public class OcclusionFader : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] LayerMask occluderMask = ~0;
    [SerializeField] float rayRadius = 0.6f;
    [SerializeField] float playerHeightOffset = 0.45f;

    HashSet<FadeableObject> faded = new HashSet<FadeableObject>();
    HashSet<FadeableObject> current = new HashSet<FadeableObject>();

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 target = player.position + Vector3.up * playerHeightOffset;
        Vector3 dir = target - transform.position;

        RaycastHit[] hits = Physics.SphereCastAll(transform.position, rayRadius, dir.normalized,
            dir.magnitude, occluderMask, QueryTriggerInteraction.Ignore);
            Debug.DrawLine(transform.position, target, Color.red);
             foreach (RaycastHit h in hits)
             Debug.Log($"El rayo toca: {h.collider.name}");

        current.Clear();
        foreach (RaycastHit hit in hits)
        {
            FadeableObject obj = hit.collider.GetComponentInParent<FadeableObject>();
            if (obj == null) continue;

            // Si el jugador está parado encima del objeto, no volverlo transparente
            if (player.position.y >= hit.collider.bounds.max.y - 0.15f) continue;

            current.Add(obj);
        }

        foreach (FadeableObject obj in faded)
            if (!current.Contains(obj)) obj.SetFaded(false);

        foreach (FadeableObject obj in current)
            obj.SetFaded(true);

        (faded, current) = (current, faded);
    }
}