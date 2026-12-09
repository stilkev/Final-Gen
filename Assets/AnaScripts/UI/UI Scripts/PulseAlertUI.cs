using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Anima el banner de alerta de pulso de la nevera con un pulso suave de escala
/// y resplandor rojo alrededor (coherente con el prototipo de UI).
/// </summary>
public class PulseAlertUI : MonoBehaviour
{
    [Header("Pulso de Escala")]
    public float pulseSpeed = 6.28f;      // ~1 ciclo por segundo
    public float scaleAmplitude = 0.04f;  // 1.00 -> 1.04

    [Header("Resplandor Rojo (Glow)")]
    public Color glowColor = new Color(0.910f, 0.231f, 0.188f, 1f); // #E83B30 Rojo tomate
    public float minGlowDistance = 2f;
    public float maxGlowDistance = 8f;
    [Range(0f, 1f)] public float minGlowAlpha = 0.25f;
    [Range(0f, 1f)] public float maxGlowAlpha = 0.80f;

    private Vector3 baseScale;
    private Outline glowOutline;
    private float timer;
    private bool initialized;

    private void Awake()
    {
        baseScale = transform.localScale;
        initialized = true;

        glowOutline = GetComponent<Outline>();
        if (glowOutline == null)
        {
            glowOutline = gameObject.AddComponent<Outline>();
        }
        glowOutline.useGraphicAlpha = true;
    }

    private void OnEnable()
    {
        if (!initialized)
        {
            baseScale = transform.localScale;
            initialized = true;
        }
        timer = 0f;
        transform.localScale = baseScale;
    }

    private void Update()
    {
        timer += Time.deltaTime * pulseSpeed;
        // Onda suave entre 0 y 1
        float wave = 0.5f - 0.5f * Mathf.Cos(timer);

        float scaleFactor = 1f + wave * scaleAmplitude;
        transform.localScale = baseScale * scaleFactor;

        if (glowOutline != null)
        {
            float dist = Mathf.Lerp(minGlowDistance, maxGlowDistance, wave);
            glowOutline.effectDistance = new Vector2(dist, dist);

            Color c = glowColor;
            c.a = Mathf.Lerp(minGlowAlpha, maxGlowAlpha, wave);
            glowOutline.effectColor = c;
        }
    }
}
