using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

/// <summary>
/// Creates three additional interactive prop types and places them in SampleScene.
/// Runs once when SampleScene is opened in the Editor; can also be run from Tools/ShootAndMove.
/// </summary>
[InitializeOnLoad]
public static class InteractivePropSceneSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string OutputFolder = "Assets/Prefabs/Generated";
    private const string MaterialFolder = "Assets/Materials/InteractiveProps";
    private const string RootName = "Generated Interactive Props";

    static InteractivePropSceneSetup()
    {
        EditorApplication.delayCall += TryGenerateForOpenScene;
    }

    [MenuItem("Tools/ShootAndMove/Create Three Interactive Props")]
    public static void CreateThreeProps()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Stop Play Mode before generating props.");
            return;
        }

        if (SceneManager.GetActiveScene().path != ScenePath)
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        Generate();
    }

    private static void TryGenerateForOpenScene()
    {
        if (EditorApplication.isPlaying || EditorApplication.isCompiling)
            return;

        if (SceneManager.GetActiveScene().path == ScenePath)
            Generate();
    }

    private static void Generate()
    {
        if (GameObject.Find(RootName) != null)
            return;

        EnsureFolder("Assets/Materials");
        EnsureFolder(MaterialFolder);
        EnsureFolder(OutputFolder);

        GameObject barrelSource = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Barell.prefab");
        GameObject boxSource = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Box.prefab");

        if (barrelSource == null || boxSource == null)
        {
            Debug.LogError("Could not load Assets/Prefabs/Barell.prefab or Box.prefab. No scene objects were created.");
            return;
        }

        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Create interactive props");

        Vector3 origin = FindPlacementOrigin();
        CreatePropPrefab(barrelSource, "ExplosiveBarrel", "ExplosiveBarrel_Material",
            new Color(0.75f, 0.16f, 0.10f), 12f, 45f, true, 3.2f, 55f, 9f);
        CreatePropPrefab(barrelSource, "LightMetalBarrel", "LightMetalBarrel_Material",
            new Color(0.48f, 0.53f, 0.58f), 3f, 35f, false, 0f, 0f, 0f);
        CreatePropPrefab(boxSource, "ReinforcedCrate", "ReinforcedCrate_Material",
            new Color(0.42f, 0.48f, 0.53f), 55f, 180f, false, 0f, 0f, 0f);

        PlacePrefab("ExplosiveBarrel", root.transform, origin + new Vector3(3.0f, 1.0f, 0f), 0.95f);
        PlacePrefab("LightMetalBarrel", root.transform, origin + new Vector3(4.8f, -0.5f, 0f), 0.85f);
        PlacePrefab("ReinforcedCrate", root.transform, origin + new Vector3(6.7f, 1.0f, 0f), 1.0f);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Created Explosive Barrel, Light Metal Barrel and Reinforced Crate in SampleScene.");
    }

    private static void CreatePropPrefab(GameObject source, string prefabName, string materialName,
        Color tint, float mass, float health, bool explosive, float radius, float explosionDamage, float explosionForce)
    {
        string prefabPath = OutputFolder + "/" + prefabName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
            return;

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = prefabName;
        PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.mass = mass;
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.None;
            body.freezeRotation = false;
        }

        DestructibleObject oldDamage = instance.GetComponent<DestructibleObject>();
        if (oldDamage != null)
            Object.DestroyImmediate(oldDamage);

        InteractiveProp prop = instance.GetComponent<InteractiveProp>();
        if (prop == null)
            prop = instance.AddComponent<InteractiveProp>();

        SerializedObject serialized = new SerializedObject(prop);
        serialized.FindProperty("_maxHealth").floatValue = health;
        serialized.FindProperty("_destroyOnZeroHealth").boolValue = true;
        serialized.FindProperty("_damageImpulseMultiplier").floatValue = prefabName == "LightMetalBarrel" ? 2.2f : 1f;
        serialized.FindProperty("_collisionDamage").floatValue = prefabName == "ExplosiveBarrel" ? 15f : 5f;
        serialized.FindProperty("_minimumImpactSpeed").floatValue = 4f;
        serialized.FindProperty("_explodeOnDeath").boolValue = explosive;
        serialized.FindProperty("_explosionRadius").floatValue = radius;
        serialized.FindProperty("_explosionDamage").floatValue = explosionDamage;
        serialized.FindProperty("_explosionForce").floatValue = explosionForce;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        Material material = CreateTintMaterial(instance, materialName, tint);
        if (material != null)
        {
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterial = material;
        }

        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        Object.DestroyImmediate(instance);
    }

    private static Material CreateTintMaterial(GameObject source, string materialName, Color tint)
    {
        string path = MaterialFolder + "/" + materialName + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
            return existing;

        Renderer sourceRenderer = source.GetComponentInChildren<Renderer>(true);
        if (sourceRenderer == null || sourceRenderer.sharedMaterial == null)
            return null;

        Material material = new Material(sourceRenderer.sharedMaterial);
        material.name = materialName;
        material.color = tint;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void PlacePrefab(string prefabName, Transform parent, Vector3 position, float scale)
    {
        string path = OutputFolder + "/" + prefabName + ".prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
            return;

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        instance.transform.position = position;
        instance.transform.localScale = Vector3.one * scale;
        Undo.RegisterCreatedObjectUndo(instance, "Place " + prefabName);
    }

    private static Vector3 FindPlacementOrigin()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            player = GameObject.Find("Player");
        if (player != null)
            return player.transform.position;

        Camera camera = Camera.main;
        return camera != null ? camera.transform.position + new Vector3(0f, 0f, 10f) : Vector3.zero;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
