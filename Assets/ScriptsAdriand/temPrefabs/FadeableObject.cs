using System.Collections.Generic;
using UnityEngine;

// Objeto que se vuelve transparente cuando tapa al jugador (lo controla OcclusionFader).
public class FadeableObject : MonoBehaviour
{
    [SerializeField] Material fadeMaterial;
    [SerializeField] float fadedAlpha = 0.3f;
    [SerializeField] float fadeSpeed = 4f;

    Renderer[] renderers;
    Material[][] originals;
    Material[][] fadeCopies;
    bool shouldFade;
    float alpha = 1f;
    bool usingFade;

    void Awake()
    {
        if (fadeMaterial == null)
        {
            Debug.LogWarning($"{name}: FadeableObject tiene fadeMaterial sin asignar.", this);
            enabled = false;
            return;
        }

        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        List<Renderer> ownedRenderers = new List<Renderer>(allRenderers.Length);
        foreach (Renderer r in allRenderers)
        {
            // No capturar renderers que pertenecen a un FadeableObject hijo (ej. sillas bajo Table).
            if (r.GetComponentInParent<FadeableObject>(true) == this)
                ownedRenderers.Add(r);
        }

        renderers = ownedRenderers.ToArray();
        originals = new Material[renderers.Length][];
        fadeCopies = new Material[renderers.Length][];

        for (int r = 0; r < renderers.Length; r++)
        {
            originals[r] = renderers[r].sharedMaterials;
            fadeCopies[r] = new Material[originals[r].Length];

            for (int m = 0; m < originals[r].Length; m++)
                fadeCopies[r][m] = CreateFadeCopy(originals[r][m]);
        }
    }

    Material CreateFadeCopy(Material orig)
    {
        Material copy = new Material(fadeMaterial);

        if (orig != null && orig.HasProperty("_BaseMap"))
            copy.SetTexture("_BaseMap", orig.GetTexture("_BaseMap"));
        else if (copy.HasProperty("_BaseMap"))
            copy.SetTexture("_BaseMap", null);

        if (orig != null && orig.HasProperty("_BaseColor"))
            copy.SetColor("_BaseColor", orig.GetColor("_BaseColor"));

        CopyOrClearMap(copy, orig, "_BumpMap", "_NORMALMAP");
        CopyOrClearMap(copy, orig, "_MetallicGlossMap", "_METALLICSPECGLOSSMAP");
        CopyOrClearMap(copy, orig, "_OcclusionMap", "_OCCLUSIONMAP");

        return copy;
    }

    static void CopyOrClearMap(Material copy, Material orig, string propName, string keyword)
    {
        if (!copy.HasProperty(propName)) return;

        Texture tex = (orig != null && orig.HasProperty(propName)) ? orig.GetTexture(propName) : null;
        copy.SetTexture(propName, tex);

        if (tex != null)
            copy.EnableKeyword(keyword);
        else
            copy.DisableKeyword(keyword);
    }

    public void SetFaded(bool value)
    {
        shouldFade = value;
    }

    void Update()
    {
        float targetAlpha = shouldFade ? fadedAlpha : 1f;
        if (Mathf.Approximately(alpha, targetAlpha) && (usingFade == alpha < 1f)) return;

        alpha = Mathf.MoveTowards(alpha, targetAlpha, fadeSpeed * Time.deltaTime);

        if (alpha < 1f)
        {
            if (!usingFade) SwapMaterials(true);
            ApplyAlpha();
        }
        else if (usingFade)
        {
            SwapMaterials(false);
        }
    }

    void SwapMaterials(bool fade)
    {
        usingFade = fade;
        if (renderers == null) return;

        for (int r = 0; r < renderers.Length; r++)
        {
            if (renderers[r] != null)
                renderers[r].sharedMaterials = fade ? fadeCopies[r] : originals[r];
        }
    }

    void ApplyAlpha()
    {
        if (fadeCopies == null) return;

        foreach (Material[] mats in fadeCopies)
        {
            if (mats == null) continue;
            foreach (Material mat in mats)
            {
                if (mat == null || !mat.HasProperty("_BaseColor")) continue;
                Color c = mat.GetColor("_BaseColor");
                c.a = alpha;
                mat.SetColor("_BaseColor", c);
            }
        }
    }

    void OnDestroy()
    {
        if (usingFade) SwapMaterials(false);

        if (fadeCopies == null) return;
        foreach (Material[] mats in fadeCopies)
        {
            if (mats == null) continue;
            foreach (Material mat in mats)
            {
                if (mat != null) Destroy(mat);
            }
        }
    }
}
