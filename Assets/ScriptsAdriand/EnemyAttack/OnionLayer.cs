using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody))]
public class OnionLayer : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    [SerializeField] float damage = 5f;
    [SerializeField] float lifetime = 4f;

    [Header("Efecto borroso")]
    [SerializeField] string blurVolumeName = "VolumenBorroso";
    [SerializeField] float blurDuration = 2f;
    [SerializeField] float blurFadeTime = 0.5f;
    [SerializeField, Range(0f, 1f)] float blurWeight = 0.6f;   // intensidad del borroso (60%)
    [SerializeField] float blurImmunity = 3f;                   // segundos sin poder volver a nublarse

    // Compartido por todas las capas: hasta cuándo el jugador es inmune al borroso
    static float blurImmuneUntil;
    static bool blurActive;

    // Reinicia los estáticos al entrar en Play (por si el Domain Reload está desactivado)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetBlurState()
    {
        blurImmuneUntil = 0f;
        blurActive = false;
    }

    public void MultiplyDamage(float multiplier) => damage *= multiplier;

    bool hit;
    float destroyAt;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = transform.forward * speed;
        destroyAt = Time.time + lifetime;
    }

    void Update()
    {
        if (!hit && Time.time >= destroyAt) Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        // No usamos CompareTag("Enemy"): el tag no existe en el TagManager y Unity daría error
        if (hit || other.isTrigger || other.GetComponentInParent<EnemyController>() != null) return;

        PlayerController pc = other.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            EnemyAttack.ApplyDamage(pc, damage);
            hit = true;
            HideLayer();

            // Durante el borroso o la inmunidad posterior no se vuelve a nublar la cámara
            if (blurActive || Time.time < blurImmuneUntil)
            {
                Destroy(gameObject);
                return;
            }

            StartCoroutine(Blur());
            return;
        }

        Destroy(gameObject);
    }

    void HideLayer()
    {
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
    }

    IEnumerator Blur()
    {
        GameObject volumeObject = GameObject.Find(blurVolumeName);
        Volume volume = volumeObject != null ? volumeObject.GetComponent<Volume>() : null;

        if (volume == null)
        {
            Debug.LogWarning($"No encontré un Volume llamado '{blurVolumeName}' en la escena");
            Destroy(gameObject);
            yield break;
        }

        blurActive = true;
        volume.weight = blurWeight;
        yield return new WaitForSeconds(blurDuration);

        float t = 0f;
        while (t < blurFadeTime)
        {
            t += Time.deltaTime;
            volume.weight = blurWeight * (1f - t / blurFadeTime);
            yield return null;
        }

        volume.weight = 0f;
        blurActive = false;
        blurImmuneUntil = Time.time + blurImmunity;
        Destroy(gameObject);
    }
}