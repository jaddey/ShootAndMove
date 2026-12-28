using System.Collections.Generic;
using UnityEngine;

/// <summary>Damages any IDamageable actor standing in a spilled-liquid trigger.</summary>
[RequireComponent(typeof(Collider2D))]
public class LiquidPoolHazard : MonoBehaviour
{
    [SerializeField, Min(0f)] private float damagePerTick = 8f;
    [SerializeField, Min(0.05f)] private float tickInterval = 0.5f;
    [SerializeField, Min(0f)] private float lifetime = 8f;
    private readonly Dictionary<IDamageable, float> nextDamage = new Dictionary<IDamageable, float>();

    private Texture2D visualTexture;
    private Sprite visualSprite;
    private Material visualMaterial;

    private void Awake()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
        CreateVisibleLiquid();
        if (lifetime > 0f) Destroy(gameObject, lifetime);
    }

    private void CreateVisibleLiquid()
    {
        // Use a SpriteRenderer rather than a 3D mesh: it is reliably visible in a 2D scene
        // regardless of mesh winding, material surface settings, or camera-facing normals.
        GameObject visual = new GameObject("Visible Poison Spill");
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = new Vector3(0f, 0f, 0.02f);
        visual.transform.localScale = new Vector3(0.65f, 0.46f, 1f);

        const int resolution = 128;
        visualTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        visualTexture.name = "Poison Spill Runtime Texture";
        visualTexture.filterMode = FilterMode.Bilinear;
        visualTexture.wrapMode = TextureWrapMode.Clamp;
        Color[] pixels = new Color[resolution * resolution];
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = (x + 0.5f) / resolution * 2f - 1f;
                float ny = (y + 0.5f) / resolution * 2f - 1f;
                float angle = Mathf.Atan2(ny, nx);
                float wobble = 0.055f * Mathf.Sin(angle * 5f + 0.7f)
                             + 0.035f * Mathf.Sin(angle * 9f - 1.2f)
                             + 0.02f * Mathf.Sin(angle * 13f);
                float distance = Mathf.Sqrt(nx * nx + ny * ny);
                float edge = 0.94f + wobble;
                float alpha = Mathf.Clamp01((edge - distance) * 28f);
                float centerGlow = 0.78f + 0.22f * Mathf.Clamp01(1f - distance);
                pixels[y * resolution + x] = new Color(0.18f * centerGlow, 1f, 0.06f, alpha * 0.92f);
            }
        }
        visualTexture.SetPixels(pixels);
        visualTexture.Apply();

        visualSprite = Sprite.Create(visualTexture, new Rect(0f, 0f, resolution, resolution),
            new Vector2(0.5f, 0.5f), 64f);
        SpriteRenderer spriteRenderer = visual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = visualSprite;
        spriteRenderer.color = new Color(0.28f, 1f, 0.08f, 0.9f);
        spriteRenderer.sortingOrder = 5;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader != null)
        {
            visualMaterial = new Material(shader);
            spriteRenderer.material = visualMaterial;
        }
    }

    private void OnDestroy()
    {
        if (visualSprite != null) Destroy(visualSprite);
        if (visualTexture != null) Destroy(visualTexture);
        if (visualMaterial != null) Destroy(visualMaterial);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target == null || !target.IsAlive) return;
        float next;
        if (nextDamage.TryGetValue(target, out next) && Time.time < next) return;
        Vector2 direction = ((Vector2)other.bounds.center - (Vector2)transform.position).normalized;
        target.TakeDamage(damagePerTick, direction, 0f);
        nextDamage[target] = Time.time + tickInterval;
    }
}