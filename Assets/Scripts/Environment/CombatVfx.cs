using UnityEngine;

/// <summary>Small procedural combat effects; no external particle assets required.</summary>
public static class CombatVfx
{
    public static void MuzzleFlash(Vector3 position, Vector2 direction, float chargePower = 0f)
    {
        float chargeScale = Mathf.Lerp(1f, 3f, Mathf.Clamp01(chargePower));
        Spawn(position, direction, new Color(1f, 0.72f, 0.22f), 18, 0.2f, 3.15f * chargeScale, 0.54f * chargeScale, 1.125f * chargeScale);
    }

    public static void Explosion(Vector3 position, float radius)
    {
        Spawn(position, Vector2.up, new Color(1f, 0.28f, 0.06f), 72, 0.85f, Mathf.Max(1f, radius * 0.35f) * 2.2f, 4.375f, 19.25f);
        Spawn(position, Vector2.up, new Color(1f, 0.82f, 0.28f), 42, 0.55f, Mathf.Max(0.6f, radius * 0.22f) * 2.2f, 1.75f, 7.875f);
    }

    public static void Impact(Vector3 position, Vector2 direction)
    {
        Spawn(position, direction, new Color(1f, 0.82f, 0.45f), 5, 0.12f, 0.45f, 0.05f, 0.18f);
    }

    private static void Spawn(Vector3 position, Vector2 direction, Color color, int count,
        float lifetime, float speed, float size, float sizeEnd)
    {
        GameObject effectObject = new GameObject("Combat VFX");
        effectObject.transform.position = position;
        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        // Prevent the default Play On Awake from starting the system before configuration.
        var main = particles.main;
        main.playOnAwake = false;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        main.duration = lifetime;
        main.loop = false;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = size;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = count * 2;
        var emission = particles.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
        var shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 35f;
        shape.radius = 0.06f;
        effectObject.transform.up = direction.sqrMagnitude > 0.001f ? (Vector3)direction.normalized : Vector3.up;
        var colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 0.35f), new GradientColorKey(color, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.45f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = gradient;
        var sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);
        ParticleSystemRenderer particleRenderer = particles.GetComponent<ParticleSystemRenderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            Material effectMaterial = new Material(shader);
            if (effectMaterial.HasProperty("_BaseColor")) effectMaterial.SetColor("_BaseColor", Color.white);
            if (effectMaterial.HasProperty("_Color")) effectMaterial.SetColor("_Color", Color.white);
            particleRenderer.material = effectMaterial;
        }
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        particles.Play();
        Object.Destroy(effectObject, lifetime + 0.2f);
    }
}