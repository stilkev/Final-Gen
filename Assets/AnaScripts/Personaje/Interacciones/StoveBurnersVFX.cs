using UnityEngine;

/// <summary>
/// Genera y anima efectos de fuego estilizado low-poly en los 4 fogones de FreeStove.
/// Se activa automáticamente cada vez que StoveInteraction llama a fire.SetActive(true).
/// </summary>
public class StoveBurnersVFX : MonoBehaviour
{
    [Header("Posición de los 4 Fogones (espacio local de Fire)")]
    [Tooltip("Separación izquierda/derecha entre fogones")]
    public float burnerSpacingX = 0.28f;
    [Tooltip("Separación frente/atrás entre fogones")]
    public float burnerSpacingZ = 0.28f;
    [Tooltip("Altura local de la base de los fogones dentro del objeto Fire")]
    public float burnerOffsetY = -0.35f;

    [Header("Estilo y Animación")]
    [Range(0.2f, 2.5f)] public float flameScale = 1.0f;
    public float flickerSpeed = 10f;
    public bool hidePlaceholderCube = true;

    [Header("Luz Dinámica")]
    public bool enableFireLight = true;
    public float lightIntensity = 2.6f;
    public float lightRange = 4.5f;

    private Transform vfxRoot;
    private Transform[] outerFlames;
    private Transform[] midFlames;
    private Transform[] innerFlames;
    private Transform[] gasRings;
    private Light fireLight;
    private float[] phaseOffsets;
    private float igniteTimer;
    private bool built;

    // Paleta oficial de Vegetables Attack
    private static readonly Color ColorRed    = new Color(0.910f, 0.231f, 0.188f, 1f); // #E83B30 Rojo tomate
    private static readonly Color ColorOrange = new Color(1.000f, 0.584f, 0.110f, 1f); // #FF951C Naranja
    private static readonly Color ColorYellow = new Color(1.000f, 0.796f, 0.157f, 1f); // #FFCB28 Amarillo
    private static readonly Color ColorGas    = new Color(0.196f, 0.788f, 0.937f, 1f); // #32C9EF Azul agua

    private void Awake()
    {
        if (hidePlaceholderCube)
        {
            MeshRenderer mr = GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;
        }
        BuildBurners();
    }

    private void OnEnable()
    {
        if (!built) BuildBurners();
        igniteTimer = 0f;

        if (vfxRoot != null)
        {
            foreach (ParticleSystem ps in vfxRoot.GetComponentsInChildren<ParticleSystem>(true))
            {
                ps.Clear();
                ps.Play();
            }
        }
    }

    private void Update()
    {
        if (!built || outerFlames == null) return;

        igniteTimer += Time.deltaTime;
        // Pop-in elástico de encendido (0 -> 1.2 -> 1.0 en 0.22s)
        float tIgnite = Mathf.Clamp01(igniteTimer / 0.22f);
        float ignitePop = tIgnite < 0.7f
            ? Mathf.Lerp(0f, 1.22f, tIgnite / 0.7f)
            : Mathf.Lerp(1.22f, 1f, (tIgnite - 0.7f) / 0.3f);

        float t = Time.time * flickerSpeed;

        for (int i = 0; i < 4; i++)
        {
            float p = phaseOffsets[i];
            float waveA = Mathf.Sin(t + p);
            float waveB = Mathf.Cos(t * 1.43f + p * 1.7f);
            float waveC = Mathf.Sin(t * 2.15f + p * 0.6f);

            float s = flameScale * ignitePop;

            // Llama exterior roja: baile amplio y rotación suave
            if (outerFlames[i] != null)
            {
                outerFlames[i].localScale = new Vector3(
                    (0.13f + waveB * 0.018f) * s,
                    (0.24f + waveA * 0.055f) * s,
                    (0.13f - waveB * 0.018f) * s
                );
                outerFlames[i].localRotation = Quaternion.Euler(
                    waveB * 7f,
                    (Time.time * 95f + p * 60f) % 360f,
                    waveC * 7f
                );
            }

            // Llama media naranja: más rápida y vibrante
            if (midFlames[i] != null)
            {
                midFlames[i].localScale = new Vector3(
                    (0.095f - waveA * 0.012f) * s,
                    (0.18f + waveC * 0.045f) * s,
                    (0.095f + waveA * 0.012f) * s
                );
                midFlames[i].localRotation = Quaternion.Euler(
                    -waveC * 9f,
                    (-Time.time * 130f + p * 45f) % 360f,
                    waveA * 9f
                );
            }

            // Núcleo amarillo brillante
            if (innerFlames[i] != null)
            {
                innerFlames[i].localScale = new Vector3(
                    (0.055f + waveC * 0.008f) * s,
                    (0.105f + waveB * 0.025f) * s,
                    (0.055f + waveC * 0.008f) * s
                );
            }

            // Brasa cálida compacta en la base del fogón (naranja/rojo)
            if (gasRings[i] != null)
            {
                float ringPulse = 1f + waveA * 0.08f;
                gasRings[i].localScale = new Vector3(0.11f * ringPulse * s, 0.015f * s, 0.11f * ringPulse * s);
            }
        }

        if (fireLight != null)
        {
            fireLight.intensity = (lightIntensity + Mathf.Sin(t * 1.8f) * 0.45f) * ignitePop;
        }
    }

    private void BuildBurners()
    {
        if (built) return;
        built = true;

        GameObject rootObj = new GameObject("StoveBurners_VFX");
        rootObj.transform.SetParent(transform, false);
        rootObj.transform.localPosition = Vector3.zero;
        rootObj.transform.localRotation = Quaternion.identity;

        // Compensa la escala no uniforme de Fire para que las llamas no salgan aplastadas
        Vector3 parentScale = transform.localScale;
        rootObj.transform.localScale = new Vector3(
            parentScale.x != 0f ? 1f / parentScale.x : 1f,
            parentScale.y != 0f ? 1f / parentScale.y : 1f,
            parentScale.z != 0f ? 1f / parentScale.z : 1f
        );
        vfxRoot = rootObj.transform;

        Mesh flameMesh = CreateLowPolyFlameMesh();
        Mesh ringMesh = CreateGasRingMesh();

        Material matRed    = CreateEmissiveMaterial(ColorRed, 1.35f);
        Material matOrange = CreateEmissiveMaterial(ColorOrange, 1.75f);
        Material matYellow = CreateEmissiveMaterial(ColorYellow, 2.2f);
        Material matEmber  = CreateEmissiveMaterial(ColorOrange, 1.35f);
        Material matSpark  = CreateParticleMaterial();

        Vector3[] offsets = new Vector3[]
        {
            new Vector3(-burnerSpacingX * parentScale.x, burnerOffsetY * parentScale.y, -burnerSpacingZ * parentScale.z),
            new Vector3( burnerSpacingX * parentScale.x, burnerOffsetY * parentScale.y, -burnerSpacingZ * parentScale.z),
            new Vector3(-burnerSpacingX * parentScale.x, burnerOffsetY * parentScale.y,  burnerSpacingZ * parentScale.z),
            new Vector3( burnerSpacingX * parentScale.x, burnerOffsetY * parentScale.y,  burnerSpacingZ * parentScale.z),
        };

        outerFlames  = new Transform[4];
        midFlames    = new Transform[4];
        innerFlames  = new Transform[4];
        gasRings     = new Transform[4];
        phaseOffsets = new float[] { 0f, 1.6f, 3.1f, 4.7f };

        for (int i = 0; i < 4; i++)
        {
            GameObject burner = new GameObject($"Fogon_{i + 1}");
            burner.transform.SetParent(vfxRoot, false);
            burner.transform.localPosition = offsets[i];

            // 1. Base cálida de brasa en el fogón (#FF951C)
            gasRings[i] = CreateMeshChild(burner.transform, "EmberBase", ringMesh, matEmber, Vector3.zero);

            // 2. Tres capas de llama low-poly (Rojo -> Naranja -> Amarillo)
            outerFlames[i] = CreateMeshChild(burner.transform, "Flame_Red",    flameMesh, matRed,    new Vector3(0f, 0.01f, 0f));
            midFlames[i]   = CreateMeshChild(burner.transform, "Flame_Orange", flameMesh, matOrange, new Vector3(0f, 0.02f, 0f));
            innerFlames[i] = CreateMeshChild(burner.transform, "Flame_Yellow", flameMesh, matYellow, new Vector3(0f, 0.025f, 0f));

            // 3. Partículas de chispas / brasas subiendo
            CreateSparks(burner.transform, matSpark);
        }

        if (enableFireLight)
        {
            GameObject lightObj = new GameObject("StoveFireLight");
            lightObj.transform.SetParent(vfxRoot, false);
            lightObj.transform.localPosition = new Vector3(0f, (burnerOffsetY * parentScale.y) + 0.35f, 0f);
            fireLight = lightObj.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = ColorOrange;
            fireLight.intensity = lightIntensity;
            fireLight.range = lightRange;
            fireLight.shadows = LightShadows.None;
        }
    }

    private Transform CreateMeshChild(Transform parent, string name, Mesh mesh, Material mat, Vector3 localPos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer mr = obj.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
        return obj.transform;
    }

    private void CreateSparks(Transform parent, Material mat)
    {
        GameObject psObj = new GameObject("Sparks_VFX");
        psObj.transform.SetParent(parent, false);
        psObj.transform.localPosition = new Vector3(0f, 0.05f, 0f);

        ParticleSystem ps = psObj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 1f;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.85f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.065f);
        main.startColor = new ParticleSystem.MinMaxGradient(ColorOrange, ColorYellow);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 24;

        var emission = ps.emission;
        emission.rateOverTime = 10f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 18f;
        shape.radius = 0.065f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        ps.Play();
    }

    private Material CreateEmissiveMaterial(Color color, float boost)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        Material mat = new Material(shader);
        Color hdr = color * boost;
        hdr.a = 1f;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", hdr);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", hdr);
        return mat;
    }

    private Material CreateParticleMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");

        Material mat = new Material(shader);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
        return mat;
    }

    /// <summary>Crea una llama low-poly facetada de 6 caras con pivote en la base.</summary>
    private Mesh CreateLowPolyFlameMesh()
    {
        Mesh mesh = new Mesh { name = "LowPolyFlameMesh" };
        int sides = 6;
        Vector3[] verts = new Vector3[sides + 2];
        verts[0] = Vector3.zero;                 // Base
        verts[sides + 1] = new Vector3(0f, 1f, 0f); // Punta superior

        for (int i = 0; i < sides; i++)
        {
            float ang = (i / (float)sides) * Mathf.PI * 2f;
            float r = (i % 2 == 0) ? 0.55f : 0.42f;
            verts[i + 1] = new Vector3(Mathf.Cos(ang) * r, 0.34f, Mathf.Sin(ang) * r);
        }

        int[] tris = new int[sides * 6];
        int idx = 0;
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            // Cono inferior
            tris[idx++] = 0;
            tris[idx++] = next + 1;
            tris[idx++] = i + 1;
            // Cono superior
            tris[idx++] = sides + 1;
            tris[idx++] = i + 1;
            tris[idx++] = next + 1;
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        return mesh;
    }

    /// <summary>Crea un disco octogonal low-poly para el aro de gas azul en cada fogón.</summary>
    private Mesh CreateGasRingMesh()
    {
        Mesh mesh = new Mesh { name = "LowPolyGasRingMesh" };
        int sides = 8;
        Vector3[] verts = new Vector3[sides + 1];
        verts[0] = Vector3.zero;
        for (int i = 0; i < sides; i++)
        {
            float ang = (i / (float)sides) * Mathf.PI * 2f;
            verts[i + 1] = new Vector3(Mathf.Cos(ang) * 0.5f, 0f, Mathf.Sin(ang) * 0.5f);
        }

        int[] tris = new int[sides * 3];
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            tris[i * 3] = 0;
            tris[i * 3 + 1] = next + 1;
            tris[i * 3 + 2] = i + 1;
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        return mesh;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = ColorOrange;
        Vector3 s = transform.localScale;
        Vector3[] localOffsets = new Vector3[]
        {
            new Vector3(-burnerSpacingX, burnerOffsetY, -burnerSpacingZ),
            new Vector3( burnerSpacingX, burnerOffsetY, -burnerSpacingZ),
            new Vector3(-burnerSpacingX, burnerOffsetY,  burnerSpacingZ),
            new Vector3( burnerSpacingX, burnerOffsetY,  burnerSpacingZ),
        };
        foreach (Vector3 p in localOffsets)
        {
            Gizmos.DrawWireSphere(transform.TransformPoint(p), 0.08f);
        }
    }
}
