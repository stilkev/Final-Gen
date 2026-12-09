using System.Collections;
using UnityEngine;

// Mancha de jugo que deja el tomate al fallar: ralentiza al jugador mientras la pisa.
public class JuiceStain : MonoBehaviour
{
    [SerializeField] float slowMultiplier = 0.5f;
    [SerializeField] float lifetime = 6f;

    [SerializeField] float popInDuration = 0.12f;
    [SerializeField] float fadeOutDuration = 0.4f;

    Transform playerInside;
    Vector3 lasPosition;
    Vector3 targetScale;

    void Start()
    {
        targetScale = transform.localScale;
        StartCoroutine(AnimateStainLifecycle());
    }

    IEnumerator AnimateStainLifecycle()
    {
        float popTime = Mathf.Max(0.01f, popInDuration);
        float t = 0f;
        while (t < popTime)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / popTime);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);
            float s = Mathf.Lerp(0.2f, 1f, eased);
            transform.localScale = new Vector3(targetScale.x * s, targetScale.y, targetScale.z * s);
            yield return null;
        }
        transform.localScale = targetScale;

        float fadeTime = Mathf.Clamp(fadeOutDuration, 0f, Mathf.Max(0f, lifetime - popTime));
        float stayTime = Mathf.Max(0f, lifetime - popTime - fadeTime);
        if (stayTime > 0f)
        {
            yield return new WaitForSeconds(stayTime);
        }

        if (fadeTime > 0f)
        {
            float f = 0f;
            while (f < fadeTime)
            {
                f += Time.deltaTime;
                float s = Mathf.Lerp(1f, 0.05f, Mathf.Clamp01(f / fadeTime));
                transform.localScale = new Vector3(targetScale.x * s, targetScale.y, targetScale.z * s);
                yield return null;
            }
        }

        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }
        playerInside = other.transform;
        lasPosition = playerInside.position;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = null;
        }
    }

    void LateUpdate()
    {
        if (playerInside != null)
        {
            // Deshacemos parte del movimiento del jugador para frenarlo.
            Vector3 moved = playerInside.position - lasPosition;
            moved.y = 0;
            playerInside.position -= moved * (1 - slowMultiplier);
            lasPosition = playerInside.position;
        }
    }
}
