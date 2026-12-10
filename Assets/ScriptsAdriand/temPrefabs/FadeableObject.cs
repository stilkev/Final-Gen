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
        // Solo nuestras piezas: si un hijo tiene su propio FadeableObject (las sillas de la mesa),
        // se desvanece él solo y no junto con nosotros.
        renderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(),
            r => r.GetComponentInParent<FadeableObject>() == this);
        originals = new Material[renderers.Length][];
        fadeCopies = new Material[renderers.Length][];

        // Preparamos una copia transparente de cada material con su misma textura y color.
        for (int r = 0; r < renderers.Length; r++)
        {
            originals[r] = renderers[r].sharedMaterials;
            fadeCopies[r] = new Material[originals[r].Length];

            for (int m = 0; m < originals[r].Length; m++)
            {
                Material copy = new Material(fadeMaterial);
                Material orig = originals[r][m];

                if (orig != null && orig.HasProperty("_BaseMap"))
                    copy.SetTexture("_BaseMap", orig.GetTexture("_BaseMap"));
                if (orig != null && orig.HasProperty("_BaseColor"))
                    copy.SetColor("_BaseColor", orig.GetColor("_BaseColor"));

                // Escribimos profundidad: así las piezas de dentro (repisas, cajones) no se
                // pintan por encima de la cara de delante cuando el mueble está transparente.
                copy.SetFloat("_ZWrite", 1f);

                fadeCopies[r][m] = copy;
            }
        }
    }

    // La llama OcclusionFader para indicar si debe desvanecerse.
    public void SetFaded(bool value)
    {
        if (value != shouldFade) Debug.Log($"{name} transparente: {value}");
        shouldFade = value;
    }

    void Update()
    {
        float targetAlpha = shouldFade ? fadedAlpha : 1f;
        if (Mathf.Approximately(alpha, targetAlpha) && (usingFade == alpha < 1f)) return;

        alpha = Mathf.MoveTowards(alpha, targetAlpha, fadeSpeed * Time.deltaTime);

        // Usamos los materiales transparentes solo mientras no está totalmente opaco.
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
        for (int r = 0; r < renderers.Length; r++)
            renderers[r].sharedMaterials = fade ? fadeCopies[r] : originals[r];
    }

    void ApplyAlpha()
    {
        foreach (Material[] mats in fadeCopies)
            foreach (Material mat in mats)
            {
                Color c = mat.GetColor("_BaseColor");
                c.a = alpha;
                mat.SetColor("_BaseColor", c);
            }
    }
}
