using System.Collections;
using UnityEngine;

// Efecto al morir: el enemigo se infla, revienta y deja una mancha en el suelo. Lo llama EnemyController.Die().
public class EnemyDeathFX : MonoBehaviour
{
    [SerializeField] GameObject burstPrefab;
    [SerializeField] GameObject stainPrefab;
    [SerializeField] float inflateTime = 0.15f;
    [SerializeField] float inflateScale = 1.35f;
    [SerializeField] float stainHeight = 0.03f;

    public void Play() => StartCoroutine(Pop());

    IEnumerator Pop()
    {
        // Lo inflamos cada vez más rápido, como un globo.
        Vector3 scale = transform.localScale;
        for (float t = 0f; t < 1f; t += Time.deltaTime / inflateTime)
        {
            transform.localScale = scale * Mathf.Lerp(1f, inflateScale, t * t);
            yield return null;
        }

        // Revienta en su centro y escondemos el cuerpo y la barra de vida.
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        Bounds body = renderers.Length > 0 ? renderers[0].bounds : new Bounds(transform.position, Vector3.zero);
        foreach (Renderer r in renderers) { body.Encapsulate(r.bounds); r.enabled = false; }
        foreach (Canvas c in GetComponentsInChildren<Canvas>()) c.enabled = false;
        if (burstPrefab != null) Instantiate(burstPrefab, body.center, Quaternion.identity);

        // La mancha va en lo primero que haya debajo, sin contar al enemigo ni al jugador.
        RaycastHit[] hits = Physics.RaycastAll(body.center, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            if (stainPrefab == null || hit.transform.IsChildOf(transform) || hit.collider.GetComponentInParent<PlayerController>() != null) continue;
            Instantiate(stainPrefab, hit.point + hit.normal * stainHeight, Quaternion.identity);
            break;
        }
    }
}
