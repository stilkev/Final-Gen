using UnityEngine;

public static class TomatoJuiceVFX
{
    const float SpitGravity = 22f;

    static Mesh cachedSphereMesh;
    static Material cachedDefaultMaterial;

    public static void SpawnSpitStream(
        Vector3 origin,
        Vector3 target,
        float flightTime,
        Color juiceColor,
        Material customMaterial = null)
    {
        flightTime = Mathf.Max(0.1f, flightTime);

        GameObject vfxObject = new GameObject("TomatoJuiceSpitVFX");
        vfxObject.transform.position = origin;

        Vector3 displacement = target - origin;
        Vector3 launchVelocity = new Vector3(
            displacement.x / flightTime,
            (displacement.y + 0.5f * SpitGravity * flightTime * flightTime) / flightTime,
            displacement.z / flightTime
        );

        float launchSpeed = launchVelocity.magnitude;
        if (launchSpeed > 0.001f)
        {
            vfxObject.transform.rotation = Quaternion.LookRotation(launchVelocity.normalized);
        }

        ParticleSystem ps = vfxObject.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        float emitDuration = Mathf.Clamp(flightTime * 0.5f, 0.12f, 0.25f);

        var main = ps.main;
        main.duration = emitDuration;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(flightTime * 0.9f, flightTime * 1.15f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(launchSpeed * 0.92f, launchSpeed * 1.08f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.09f, 0.22f);
        main.startColor = juiceColor;
        main.gravityModifier = SpitGravity / Mathf.Max(0.01f, Physics.gravity.magnitude);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 60;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 240f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, 10)
        });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 9f;
        shape.radius = 0.05f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0f, 0.7f),
            new Keyframe(0.25f, 1.1f),
            new Keyframe(1f, 0.45f)
        );
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        Color darkerRed = juiceColor * 0.65f;
        darkerRed.a = 1f;
        gradient.SetKeys(
            new[] { new GradientColorKey(juiceColor, 0f), new GradientColorKey(darkerRed, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.95f, 0.8f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        ConfigureRenderer(vfxObject.GetComponent<ParticleSystemRenderer>(), juiceColor, customMaterial);

        ps.Play();
        Object.Destroy(vfxObject, emitDuration + flightTime + 0.5f);
    }

    public static void SpawnImpactSplash(
        Vector3 position,
        Color juiceColor,
        Material customMaterial = null)
    {
        GameObject splashObject = new GameObject("TomatoJuiceSplashVFX");
        splashObject.transform.position = position + Vector3.up * 0.06f;

        ParticleSystem ps = splashObject.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.2f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.42f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
        main.startColor = juiceColor;
        main.gravityModifier = 1.4f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 30;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, 20)
        });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.15f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.1f));

        ConfigureRenderer(splashObject.GetComponent<ParticleSystemRenderer>(), juiceColor, customMaterial);

        ps.Play();
        Object.Destroy(splashObject, 0.8f);
    }

    static void ConfigureRenderer(ParticleSystemRenderer renderer, Color juiceColor, Material customMaterial)
    {
        if (renderer == null) return;

        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.mesh = GetSphereMesh();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.sharedMaterial = customMaterial != null ? customMaterial : GetDefaultJuiceMaterial(juiceColor);
    }

    static Mesh GetSphereMesh()
    {
        if (cachedSphereMesh != null) return cachedSphereMesh;

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        MeshFilter mf = temp.GetComponent<MeshFilter>();
        cachedSphereMesh = mf != null ? mf.sharedMesh : null;
        Object.Destroy(temp);
        return cachedSphereMesh;
    }

    static Material GetDefaultJuiceMaterial(Color juiceColor)
    {
        if (cachedDefaultMaterial == null)
        {
            Shader shader =
                Shader.Find("Universal Render Pipeline/Lit") ??
                Shader.Find("Universal Render Pipeline/Particles/Unlit") ??
                Shader.Find("Particles/Standard Unlit") ??
                Shader.Find("Standard");

            cachedDefaultMaterial = new Material(shader);
            if (cachedDefaultMaterial.HasProperty("_Smoothness"))
                cachedDefaultMaterial.SetFloat("_Smoothness", 0.85f);
            if (cachedDefaultMaterial.HasProperty("_Metallic"))
                cachedDefaultMaterial.SetFloat("_Metallic", 0.05f);
        }

        if (cachedDefaultMaterial.HasProperty("_BaseColor"))
            cachedDefaultMaterial.SetColor("_BaseColor", juiceColor);
        if (cachedDefaultMaterial.HasProperty("_Color"))
            cachedDefaultMaterial.SetColor("_Color", juiceColor);

        return cachedDefaultMaterial;
    }
}
