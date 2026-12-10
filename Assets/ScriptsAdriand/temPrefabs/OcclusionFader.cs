using System.Collections.Generic;
using UnityEngine;

// Va en la cámara: vuelve transparentes los objetos que tapan al jugador.
public class OcclusionFader : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] LayerMask occluderMask = ~0;
    [SerializeField] float rayRadius = 0.35f;
    [SerializeField] float playerHeightOffset = 0.45f;

    readonly RaycastHit[] hitBuffer = new RaycastHit[32];
    HashSet<FadeableObject> faded = new HashSet<FadeableObject>();
    HashSet<FadeableObject> current = new HashSet<FadeableObject>();

    Camera cam;
    IsometricCamera isometricCamera;

    void Awake()
    {
        cam = GetComponent<Camera>();
        isometricCamera = GetComponent<IsometricCamera>();
    }

    void OnDisable()
    {
        ClearFaded();
    }

    void LateUpdate()
    {
        if (player == null || (isometricCamera != null && isometricCamera.IsIntroPlaying))
        {
            ClearFaded();
            return;
        }

        Vector3 target = player.position + Vector3.up * playerHeightOffset;

        Vector3 rayOrigin;
        Vector3 rayDir;
        float rayDist;

        // En cámara ortográfica los rayos de visión son paralelos a cam.transform.forward,
        // no convergen en transform.position (que puede desplazarse por SmoothDamp/lookAhead).
        if (cam != null && cam.orthographic)
        {
            rayDir = cam.transform.forward;
            rayDist = Vector3.Dot(target - cam.transform.position, rayDir);
            if (rayDist <= 0.001f)
            {
                ClearFaded();
                return;
            }
            rayOrigin = target - rayDir * rayDist;
        }
        else
        {
            Vector3 dir = target - transform.position;
            rayDist = dir.magnitude;
            if (rayDist <= 0.001f)
            {
                ClearFaded();
                return;
            }
            rayOrigin = transform.position;
            rayDir = dir / rayDist;
        }

        int hitCount = Physics.SphereCastNonAlloc(
            rayOrigin, rayRadius, rayDir, hitBuffer, rayDist, occluderMask, QueryTriggerInteraction.Ignore);

        current.Clear();
        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = hitBuffer[i].collider;
            FadeableObject obj = hitCollider.GetComponentInParent<FadeableObject>();
            if (obj == null) continue;

            // Si el jugador está parado encima del objeto, no volverlo transparente
            if (player.position.y >= hitCollider.bounds.max.y - 0.15f) continue;

            current.Add(obj);
        }

        foreach (FadeableObject obj in faded)
            if (obj != null && !current.Contains(obj)) obj.SetFaded(false);

        foreach (FadeableObject obj in current)
            obj.SetFaded(true);

        (faded, current) = (current, faded);
    }

    void ClearFaded()
    {
        if (faded.Count == 0) return;

        foreach (FadeableObject obj in faded)
            if (obj != null) obj.SetFaded(false);

        faded.Clear();
        current.Clear();
    }
}
