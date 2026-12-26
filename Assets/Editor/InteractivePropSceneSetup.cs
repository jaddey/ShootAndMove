using UnityEditor;
using UnityEngine;
using System.IO;

/// <summary>
/// Creates reusable interactive prop prefabs in Assets/Prefabs.
/// Does not open, modify or place anything in a scene.
/// </summary>
public static class InteractivePropSceneSetup
{
    private const string OutputFolder = "Assets/Prefabs";
    private const string MaterialFolder = "Assets/Materials/InteractiveProps";

    [MenuItem("Tools/ShootAndMove/Create Interactive Prop Prefabs")]
    public static void CreatePropPrefabs()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Stop Play Mode before generating prop prefabs.");
            return;
        }

        EnsureFolder("Assets/Materials");
        EnsureFolder(MaterialFolder);

        GameObject barrelSource = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Barell.prefab");
        GameObject boxSource = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Box.prefab");
        if (barrelSource == null || boxSource == null)
        {
            Debug.LogError("Could not load Barell.prefab or Box.prefab. No prefabs were created.");
            return;
        }

        CreateFromSource(barrelSource, "BlueBarrel", "BlueBarrel_Material",
            new Color(0.08f, 0.28f, 0.82f), 12f, 60f, false, 0f, 0f, 0f, 1f, 8f);
        CreateFromSource(barrelSource, "ExplosiveBarrel", "ExplosiveBarrel_Material",
            new Color(0.82f, 0.12f, 0.08f), 12f, 45f, true, 3.2f, 55f, 9f, 1f, 8f);
        CreateFromSource(boxSource, "ReinforcedCrate", "ReinforcedCrate_Material",
            new Color(0.42f, 0.48f, 0.53f), 55f, 180f, false, 0f, 0f, 0f, 1f, 8f);
        CreateLiquidFlask(boxSource);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Interactive prop prefabs are ready in Assets/Prefabs. No scene objects were placed.");
    }

    private static void CreateFromSource(GameObject source, string prefabName, string materialName,
        Color tint, float mass, float health, bool explosive, float radius, float explosionDamage,
        float explosionForce, float impulseMultiplier, float collisionDamage)
    {
        string prefabPath = OutputFolder + "/" + prefabName + ".prefab";
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = prefabName;
        PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
        if (body == null) body = instance.AddComponent<Rigidbody2D>();
        ConfigureBody(body, mass);

        DestructibleObject oldDamage = instance.GetComponent<DestructibleObject>();
        if (oldDamage != null) Object.DestroyImmediate(oldDamage);

        ConfigureInteractiveProp(instance, health, explosive, radius, explosionDamage,
            explosionForce, impulseMultiplier, collisionDamage);

        Material material = CreateTintMaterial(source, materialName, tint);
        if (material != null)
        {
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterial = material;
        }

        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        Object.DestroyImmediate(instance);
    }

    private static void CreateLiquidFlask(GameObject materialSource)
    {
        const string prefabPath = OutputFolder + "/LiquidFlask.prefab";
        GameObject flask = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        flask.name = "LiquidFlask";
        Object.DestroyImmediate(flask.GetComponent<Collider>());

        // A replaceable 3D placeholder silhouette with 2D physics for the top-down game.
        flask.transform.localScale = new Vector3(0.65f, 1.05f, 0.45f);
        CapsuleCollider2D collider = flask.AddComponent<CapsuleCollider2D>();
        collider.direction = CapsuleDirection2D.Vertical;
        collider.size = new Vector2(0.9f, 1.6f);

        Rigidbody2D body = flask.AddComponent<Rigidbody2D>();
        ConfigureBody(body, 2.5f);
        ConfigureInteractiveProp(flask, 30f, false, 0f, 0f, 0f, 1.4f, 4f);

        Material glassTint = CreateTintMaterial(materialSource, "LiquidFlask_Material",
            new Color(0.12f, 0.72f, 0.68f, 1f));
        Renderer renderer = flask.GetComponent<Renderer>();
        if (renderer != null && glassTint != null) renderer.sharedMaterial = glassTint;

        // A small colored insert represents the liquid; it can be replaced with a proper mesh later.
        GameObject liquid = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        liquid.name = "LiquidPlaceholder";
        Object.DestroyImmediate(liquid.GetComponent<Collider>());
        liquid.transform.SetParent(flask.transform, false);
        liquid.transform.localPosition = new Vector3(0f, -0.12f, -0.08f);
        liquid.transform.localRotation = Quaternion.identity;
        liquid.transform.localScale = new Vector3(0.42f, 0.22f, 0.42f);

        Material liquidMaterial = CreateTintMaterial(materialSource, "FlaskLiquid_Material",
            new Color(0.08f, 0.9f, 0.35f, 1f));
        Renderer liquidRenderer = liquid.GetComponent<Renderer>();
        if (liquidRenderer != null && liquidMaterial != null) liquidRenderer.sharedMaterial = liquidMaterial;

        PrefabUtility.SaveAsPrefabAsset(flask, prefabPath);
        Object.DestroyImmediate(flask);
    }

    private static void ConfigureBody(Rigidbody2D body, float mass)
    {
        body.mass = mass;
        body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.None;
        body.freezeRotation = false;
    }

    private static void ConfigureInteractiveProp(GameObject instance, float health, bool explosive,
        float radius, float explosionDamage, float explosionForce, float impulseMultiplier, float collisionDamage)
    {
        InteractiveProp prop = instance.GetComponent<InteractiveProp>();
        if (prop == null) prop = instance.AddComponent<InteractiveProp>();

        SerializedObject serialized = new SerializedObject(prop);
        serialized.FindProperty("_maxHealth").floatValue = health;
        serialized.FindProperty("_destroyOnZeroHealth").boolValue = true;
        serialized.FindProperty("_damageImpulseMultiplier").floatValue = impulseMultiplier;
        serialized.FindProperty("_collisionDamage").floatValue = collisionDamage;
        serialized.FindProperty("_minimumImpactSpeed").floatValue = 4f;
        serialized.FindProperty("_explodeOnDeath").boolValue = explosive;
        serialized.FindProperty("_explosionRadius").floatValue = radius;
        serialized.FindProperty("_explosionDamage").floatValue = explosionDamage;
        serialized.FindProperty("_explosionForce").floatValue = explosionForce;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Material CreateTintMaterial(GameObject source, string materialName, Color tint)
    {
        string path = MaterialFolder + "/" + materialName + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            existing.color = tint;
            EditorUtility.SetDirty(existing);
            return existing;
        }

        Renderer sourceRenderer = source.GetComponentInChildren<Renderer>(true);
        if (sourceRenderer == null || sourceRenderer.sharedMaterial == null)
        {
            Debug.LogWarning("No source material found for " + materialName + ". The prefab will keep its original material.");
            return null;
        }

        Material material = new Material(sourceRenderer.sharedMaterial);
        material.name = materialName;
        material.color = tint;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
