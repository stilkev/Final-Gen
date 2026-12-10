using UnityEngine;
using UnityEngine.Rendering;

public class CutleryPickup : MonoBehaviour
{
    public enum CutleryType
    {
        Fork,
        Knive,
        Spoon
    }

    public CutleryType cutleryType;
    public PlayerController player;

    [Header("Floor Highlight Ring")]
    [SerializeField] float ringBaseScale = 1.45f;
    [SerializeField] float ringPulseAmount = 0.18f;
    [SerializeField] float ringPulseSpeed = 3.2f;
    [SerializeField] Color ringColor = new Color(1f, 0.78f, 0.2f, 0.85f);

    static Texture2D sharedRingTexture;
    static Material sharedRingMaterial;

    CutleryProjectile projectile;
    Collider[] selfColliders;
    Collider ignoredThrower;
    float pickupBlockedUntil;
    float reenableCollisionAt;
    bool collisionIgnored;

    GameObject ringObject;
    MaterialPropertyBlock ringPropBlock;
    MeshRenderer ringRenderer;
    Collider primaryCollider;

    bool CanBePickedUp =>
        Time.time >= pickupBlockedUntil &&
        (projectile == null || !projectile.IsFlying);

    void Awake()
    {
        projectile = GetComponent<CutleryProjectile>();
        selfColliders = GetComponentsInChildren<Collider>(true);
        primaryCollider = GetComponent<Collider>();
        if (primaryCollider == null && selfColliders.Length > 0)
            primaryCollider = selfColliders[0];

        CreateHighlightRing();
    }

    public void NotifyThrownBy(Collider throwerCollider, float graceDelay = 0.45f)
    {
        pickupBlockedUntil = Time.time + graceDelay;
        reenableCollisionAt = Time.time + graceDelay + 0.6f;
        player = null;

        if (throwerCollider != null && selfColliders != null)
        {
            ignoredThrower = throwerCollider;
            foreach (Collider col in selfColliders)
            {
                if (col != null)
                    Physics.IgnoreCollision(col, throwerCollider, true);
            }
            collisionIgnored = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        TryBindPlayer(collision.gameObject);
    }

    void OnCollisionStay(Collision collision)
    {
        TryBindPlayer(collision.gameObject);
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = null;
        }
    }

    void TryBindPlayer(GameObject other)
    {
        if (!CanBePickedUp || !other.CompareTag("Player")) return;
        player = other.GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        if (collisionIgnored && (Time.time >= reenableCollisionAt || CanBePickedUp))
        {
            RestoreThrowerCollision();
        }

        if (player == null || !CanBePickedUp) return;

        switch (cutleryType)
        {
            case CutleryType.Fork:
                player.forks += 1;
                break;
            case CutleryType.Knive:
                player.knive += 1;
                break;
            case CutleryType.Spoon:
                player.spoons += 1;
                break;
        }

        PlayerSounds sounds = player.GetComponent<PlayerSounds>();
        if (sounds != null) sounds.PlayPickup();

        Destroy(gameObject);
    }

    void LateUpdate()
    {
        UpdateHighlightRing();
    }

    void RestoreThrowerCollision()
    {
        if (ignoredThrower != null && selfColliders != null)
        {
            foreach (Collider col in selfColliders)
            {
                if (col != null)
                    Physics.IgnoreCollision(col, ignoredThrower, false);
            }
        }
        ignoredThrower = null;
        collisionIgnored = false;
    }

    void CreateHighlightRing()
    {
        EnsureSharedRingAssets();
        if (sharedRingMaterial == null) return;

        ringObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
        ringObject.name = "PickupHighlightRing";
        ringObject.transform.SetParent(transform, false);

        Collider ringCol = ringObject.GetComponent<Collider>();
        if (ringCol != null) Destroy(ringCol);

        ringRenderer = ringObject.GetComponent<MeshRenderer>();
        ringRenderer.sharedMaterial = sharedRingMaterial;
        ringRenderer.shadowCastingMode = ShadowCastingMode.Off;
        ringRenderer.receiveShadows = false;

        ringPropBlock = new MaterialPropertyBlock();
        ringObject.SetActive(false);
    }

    void UpdateHighlightRing()
    {
        if (ringObject == null) return;

        bool showRing = CanBePickedUp;
        if (ringObject.activeSelf != showRing)
            ringObject.SetActive(showRing);

        if (!showRing) return;

        Bounds bounds = primaryCollider != null
            ? primaryCollider.bounds
            : new Bounds(transform.position, Vector3.one * 0.4f);

        Vector3 center = bounds.center;
        ringObject.transform.position = new Vector3(center.x, bounds.min.y + 0.03f, center.z);
        ringObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * ringPulseSpeed);
        float scale = ringBaseScale + ringPulseAmount * wave;
        ringObject.transform.localScale = new Vector3(scale, scale, 1f);

        Color pulsed = ringColor;
        pulsed.a = ringColor.a * Mathf.Lerp(0.65f, 1f, wave);
        ringPropBlock.SetColor("_BaseColor", pulsed);
        ringRenderer.SetPropertyBlock(ringPropBlock);
    }

    static void EnsureSharedRingAssets()
    {
        if (sharedRingTexture == null)
        {
            const int size = 64;
            sharedRingTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = "CutleryRingTex"
            };

            Color[] pixels = new Color[size * size];
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Soft glowing ring peaking around radius 0.72
                    float ring = Mathf.Exp(-Mathf.Pow((dist - 0.72f) / 0.14f, 2f));
                    float fill = Mathf.Clamp01(1f - dist / 0.85f) * 0.22f;
                    float alpha = Mathf.Clamp01(ring + fill) * (dist < 0.98f ? 1f : 0f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            sharedRingTexture.SetPixels(pixels);
            sharedRingTexture.Apply();
        }

        if (sharedRingMaterial == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            if (shader == null) return;

            sharedRingMaterial = new Material(shader) { name = "CutleryRingMat" };
            if (sharedRingMaterial.HasProperty("_BaseMap"))
                sharedRingMaterial.SetTexture("_BaseMap", sharedRingTexture);
            if (sharedRingMaterial.HasProperty("_MainTex"))
                sharedRingMaterial.SetTexture("_MainTex", sharedRingTexture);
            if (sharedRingMaterial.HasProperty("_Surface"))
                sharedRingMaterial.SetFloat("_Surface", 1f);
            if (sharedRingMaterial.HasProperty("_Blend"))
                sharedRingMaterial.SetFloat("_Blend", 0f);
            if (sharedRingMaterial.HasProperty("_SrcBlend"))
                sharedRingMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (sharedRingMaterial.HasProperty("_DstBlend"))
                sharedRingMaterial.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (sharedRingMaterial.HasProperty("_ZWrite"))
                sharedRingMaterial.SetFloat("_ZWrite", 0f);
            sharedRingMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            sharedRingMaterial.renderQueue = (int)RenderQueue.Transparent;
        }
    }

    void OnDestroy()
    {
        RestoreThrowerCollision();
        if (ringObject != null) Destroy(ringObject);
    }
}
