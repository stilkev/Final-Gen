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

            // Si el jugador está justo al lado no lo desvanecemos, salvo que esté debajo
            // (por ejemplo bajo la mesa): ahí la mesa lo tapa siempre y debe verse transparente.
            Bounds b = hit.collider.bounds;
            Vector3 p = player.position;
            bool playerUnder = p.x > b.min.x && p.x < b.max.x && p.z > b.min.z && p.z < b.max.z && b.max.y > p.y + 1f;
            Vector3 closest = b.ClosestPoint(p);
            if (!playerUnder && Vector3.Distance(closest, p) < interactDistance) continue;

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
