using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla el color/sprite dinámico de la barra de frescura de la zanahoria
/// (Verde -> Naranja -> Rojo) y el borde rojo pulsante en cámara cuando la frescura es crítica.
/// </summary>
public class PlayerUI : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerController player;
    public Image freshnessFillImage;
    public Image lowFreshnessVignette;

    [Header("Sprites de la Barra de Frescura")]
    public Sprite greenFillSprite;
    public Sprite orangeFillSprite;
    public Sprite redFillSprite;

    [Header("Umbrales de Frescura (0 - 100)")]
    [Range(0f, 100f)] public float mediumThreshold = 50f;
    [Range(0f, 100f)] public float lowThreshold = 30f;

    [Header("Viñeta Roja en Cámara (Frescura Crítica)")]
    public Color vignetteColor = new Color(0.910f, 0.231f, 0.188f, 1f); // #E83B30 Rojo tomate
    [Range(0f, 1f)] public float maxVignetteAlpha = 0.72f;
    public float minPulseSpeed = 3f;
    public float maxPulseSpeed = 8f;
    public float fadeSpeed = 5f;

    private float currentAlpha = 0f;

    private void Awake()
    {
        if (lowFreshnessVignette != null)
        {
            if (lowFreshnessVignette.sprite == null)
            {
                lowFreshnessVignette.sprite = CreateRadialVignetteSprite(256);
            }
            lowFreshnessVignette.raycastTarget = false;
            Color c = vignetteColor;
            c.a = 0f;
            lowFreshnessVignette.color = c;
        }
    }

    private void Update()
    {
        if (player == null) return;

        float freshness = player.freshness;
        UpdateFreshnessBar(freshness);
        UpdateLowFreshnessVignette(freshness);
    }

    private void UpdateFreshnessBar(float freshness)
    {
        if (freshnessFillImage == null) return;

        // Asegura que el sprite muestre su color real (sin tintes apagados ni alpha en 0)
        freshnessFillImage.color = Color.white;

        if (freshness >= mediumThreshold)
        {
            if (greenFillSprite != null && freshnessFillImage.sprite != greenFillSprite)
                freshnessFillImage.sprite = greenFillSprite;
        }
        else if (freshness >= lowThreshold)
        {
            if (orangeFillSprite != null && freshnessFillImage.sprite != orangeFillSprite)
                freshnessFillImage.sprite = orangeFillSprite;
        }
        else
        {
            if (redFillSprite != null && freshnessFillImage.sprite != redFillSprite)
                freshnessFillImage.sprite = redFillSprite;
        }
    }

    private void UpdateLowFreshnessVignette(float freshness)
    {
        if (lowFreshnessVignette == null) return;

        float targetAlpha = 0f;
        if (freshness < lowThreshold)
        {
            // Intensidad crece progresivamente conforme la frescura baja de 30 hacia 0
            float danger = 1f - Mathf.Clamp01(freshness / Mathf.Max(1f, lowThreshold));
            float pulseSpeed = Mathf.Lerp(minPulseSpeed, maxPulseSpeed, danger);
            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * pulseSpeed);
            targetAlpha = Mathf.Lerp(0.32f, maxVignetteAlpha, danger) * pulse;
        }

        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, Time.deltaTime * fadeSpeed);
        Color c = vignetteColor;
        c.a = currentAlpha;
        lowFreshnessVignette.color = c;
    }

    /// <summary>
    /// Genera una textura radial suave: centro 100% transparente y bordes rojos intensos.
    /// </summary>
    private Sprite CreateRadialVignetteSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - half) / half;
                float ny = (y - half) / half;
                // Distancia elíptica para cubrir uniformemente bordes y esquinas 16:9
                float dist = Mathf.Sqrt(nx * nx + ny * ny);
                float alpha = Mathf.SmoothStep(0.55f, 1.25f, dist);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
