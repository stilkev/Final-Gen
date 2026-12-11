using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the 3D credits stage, darkens the level lighting while CreditsMenu is open,
/// hides the 2D menu background, and restores everything on close.
/// </summary>
public class CreditsStageController : MonoBehaviour
{
    [Header("Stage & Camera")]
    [SerializeField] private GameObject creditsStage;
    [SerializeField] private GameObject mainMenuBackgroundPanel;
    [SerializeField] private Transform[] characterModels;

    [Header("Dark Lighting Settings")]
    [SerializeField] private float sceneLightMultiplier = 0.08f;
    [SerializeField] private float darkAmbientIntensity = 0.08f;
    [SerializeField] private float darkReflectionIntensity = 0.1f;

    [Header("Idle Motion")]
    [SerializeField] private float bobAmplitude = 0.05f;
    [SerializeField] private float bobSpeed = 1.6f;

    private readonly List<(Light light, float intensity)> savedLights = new List<(Light, float)>();
    private UnityEngine.Rendering.AmbientMode savedAmbientMode;
    private float savedAmbientIntensity;
    private float savedReflectionIntensity;
    private Color savedAmbientLight;
    private bool lightingSaved;
    private Vector3[] baseLocalPositions;

    private void OnEnable()
    {
        if (mainMenuBackgroundPanel != null)
            mainMenuBackgroundPanel.SetActive(false);

        if (creditsStage != null)
            creditsStage.SetActive(true);

        ApplyDarkLighting();
        CacheBasePositions();
    }

    private void OnDisable()
    {
        if (creditsStage != null)
            creditsStage.SetActive(false);

        if (mainMenuBackgroundPanel != null)
            mainMenuBackgroundPanel.SetActive(true);

        RestoreLighting();
    }

    private void ApplyDarkLighting()
    {
        savedLights.Clear();
        foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (creditsStage != null && l.transform.IsChildOf(creditsStage.transform))
                continue;
            savedLights.Add((l, l.intensity));
            l.intensity *= sceneLightMultiplier;
        }

        savedAmbientMode = RenderSettings.ambientMode;
        savedAmbientIntensity = RenderSettings.ambientIntensity;
        savedReflectionIntensity = RenderSettings.reflectionIntensity;
        savedAmbientLight = RenderSettings.ambientLight;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientIntensity = darkAmbientIntensity;
        RenderSettings.reflectionIntensity = darkReflectionIntensity;
        RenderSettings.ambientLight = new Color(0.015f, 0.015f, 0.03f, 1f);
        lightingSaved = true;
    }

    private void RestoreLighting()
    {
        if (!lightingSaved) return;

        foreach (var entry in savedLights)
        {
            if (entry.light != null)
                entry.light.intensity = entry.intensity;
        }
        savedLights.Clear();

        RenderSettings.ambientMode = savedAmbientMode;
        RenderSettings.ambientIntensity = savedAmbientIntensity;
        RenderSettings.reflectionIntensity = savedReflectionIntensity;
        RenderSettings.ambientLight = savedAmbientLight;
        lightingSaved = false;
    }

    private void CacheBasePositions()
    {
        if (characterModels == null) return;
        baseLocalPositions = new Vector3[characterModels.Length];
        for (int i = 0; i < characterModels.Length; i++)
        {
            if (characterModels[i] != null)
                baseLocalPositions[i] = characterModels[i].localPosition;
        }
    }

    private void Update()
    {
        if (characterModels == null || baseLocalPositions == null) return;

        float t = Time.unscaledTime;
        for (int i = 0; i < characterModels.Length; i++)
        {
            if (characterModels[i] == null) continue;
            Vector3 p = baseLocalPositions[i];
            p.y += Mathf.Sin(t * bobSpeed + i * 0.9f) * bobAmplitude;
            characterModels[i].localPosition = p;
        }
    }
}
