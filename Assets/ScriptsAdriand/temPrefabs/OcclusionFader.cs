using System.Collections.Generic;
using UnityEngine;

// Va en la cámara: vuelve transparentes los objetos que tapan al jugador.
public class OcclusionFader : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float playerHeightOffset = 0.25f;
    [SerializeField] LayerMask occluderMask = ~0;
    [SerializeField] float rayRadius = 0.3f;
    [SerializeField] float interactDistance = 1f;

    HashSet<FadeableObject> faded = new HashSet<FadeableObject>();
    HashSet<FadeableObject> current = new HashSet<FadeableObject>();

    void LateUpdate()
    {
        if (player == null) return;

        // Lanzamos un rayo grueso de la cámara al jugador.
        Vector3 target = player.position + Vector3.up * playerHeightOffset;
        Vector3 dir = target - transform.position;

        RaycastHit[] hits = Physics.SphereCastAll(transform.position, rayRadius, dir.normalized,
            dir.magnitude, occluderMask, QueryTriggerInteraction.Ignore);
        Debug.DrawLine(transform.position, target, Color.red);
        foreach (RaycastHit h in hits)
            Debug.Log($"El rayo toca: {h.collider.name}");

        // Guardamos los objetos que tapan al jugador en este frame.
        current.Clear();
        foreach (RaycastHit hit in hits)
        {
            FadeableObject obj = hit.collider.GetComponentInParent<FadeableObject>();
            if (obj == null) continue;

            Vector3 closest = hit.collider.bounds.ClosestPoint(player.position);
            if (Vector3.Distance(closest, player.position) < interactDistance) continue;

            current.Add(obj);
        }

        // Los que ya no tapan vuelven a ser opacos; los que tapan se desvanecen.
        foreach (FadeableObject obj in faded)
            if (!current.Contains(obj)) obj.SetFaded(false);

        foreach (FadeableObject obj in current)
            obj.SetFaded(true);

        (faded, current) = (current, faded);
    }
}
