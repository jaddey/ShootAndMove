using UnityEditor;
using UnityEngine;
using System.IO;

/// <summary>Creates reusable gameplay prefabs. It never places props in a scene.</summary>
public static class InteractivePropSceneSetup
{
    private const string PrefabFolder = "Assets/Prefabs";
    private const string MaterialFolder = "Assets/Materials/InteractiveProps";

    [MenuItem("Tools/ShootAndMove/Create Interactive Prop Prefabs")]
    public static void CreatePropPrefabs()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Stop Play Mode first."); return; }
        EnsureFolder("Assets/Materials");
        EnsureFolder(MaterialFolder);

        GameObject barrel = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/Barell.prefab");
        GameObject box = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/Box.prefab");
        if (barrel == null || box == null) { Debug.LogError("Barell.prefab or Box.prefab is missing."); return; }

        GameObject shard = CreateShardPrefab();
        GameObject medkitFragments = CreateMedkitFragments();
        GameObject liquidPool = CreateLiquidPool();

        CreateProp(barrel, "BlueBarrel", new Color(0.08f, 0.28f, 0.82f), 12f, 60f, false, 0f, null, 0);
        CreateProp(barrel, "ExplosiveBarrel", new Color(0.82f, 0.12f, 0.08f), 12f, 45f, true, 3.2f, null, 0);
        CreateProp(box, "ReinforcedCrate", new Color(0.42f, 0.48f, 0.53f), 55f, 162.5f, false, 0f, null, 0);

        // Upgrade the existing wooden Box prefab in place, preserving its original model.
        CreateProp(box, "Box", new Color(0.72f, 0.52f, 0.28f), 18f, 50f, false, 0f, shard, 5);
        CreateLiquidFlask(box, liquidPool);
        CreateMedkit(medkitFragments);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Gameplay prefabs created in Assets/Prefabs. Scene placement is manual.");
    }

    [MenuItem("Tools/ShootAndMove/Remove Old Generated Interactive Props From SampleScene")]
    public static void RemoveOldGeneratedProps()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Stop Play Mode first."); return; }
        string scenePath = "Assets/Scenes/SampleScene.unity";
        if (UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path != scenePath)
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath);
        GameObject oldRoot = GameObject.Find("Generated Interactive Props");
        if (oldRoot != null)
        {
            Undo.DestroyObjectImmediate(oldRoot);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            Debug.Log("Removed Generated Interactive Props from SampleScene.");
        }
        else Debug.Log("No Generated Interactive Props root exists in SampleScene.");
    }

    private static void CreateProp(GameObject source, string name, Color tint, float mass, float health,
        bool explosive, float radius, GameObject shards, int shardCount)
    {
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.name = name;
        PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
        if (body == null) body = instance.AddComponent<Rigidbody2D>();
        ConfigureBody(body, mass);
        DestructibleObject legacy = instance.GetComponent<DestructibleObject>();
        if (legacy != null) Object.DestroyImmediate(legacy);

        InteractiveProp prop = instance.GetComponent<InteractiveProp>();
        if (prop == null) prop = instance.AddComponent<InteractiveProp>();
        SerializedObject so = new SerializedObject(prop);
        so.FindProperty("_maxHealth").floatValue = health;
        so.FindProperty("_destroyOnZeroHealth").boolValue = true;
        so.FindProperty("_damageImpulseMultiplier").floatValue = 1f;
        so.FindProperty("_collisionDamage").floatValue = 8f;
        so.FindProperty("_minimumImpactSpeed").floatValue = 4f;
        so.FindProperty("_explodeOnDeath").boolValue = explosive;
        so.FindProperty("_explosionRadius").floatValue = radius;
        so.FindProperty("_explosionDamage").floatValue = 55f;
        so.FindProperty("_explosionForce").floatValue = 9f;
        so.FindProperty("_spawnOnDestroyPrefab").objectReferenceValue = shards;
        so.FindProperty("_spawnOnDestroyCount").intValue = shardCount;
        so.FindProperty("_spawnImpulse").floatValue = 2.5f;
        so.ApplyModifiedPropertiesWithoutUndo();

        Material mat = CreateMaterial(source, name + "_Material", tint);
        if (mat != null)
            foreach (Renderer r in instance.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = mat;

        PrefabUtility.SaveAsPrefabAsset(instance, PrefabFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(instance);
    }

    private static GameObject CreateShardPrefab()
    {
        GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shard.name = "WoodShard";
        Object.DestroyImmediate(shard.GetComponent<BoxCollider>());
        shard.transform.localScale = new Vector3(0.35f, 0.18f, 0.15f);
        shard.AddComponent<BoxCollider2D>();
        Rigidbody2D body = shard.AddComponent<Rigidbody2D>();
        ConfigureBody(body, 0.8f);
        InteractiveProp prop = shard.AddComponent<InteractiveProp>();
        SetPropHealth(prop, 35f);
        Material mat = CreateMaterial(shard, "WoodShard_Material", new Color(0.48f, 0.29f, 0.12f));
        if (mat != null) shard.GetComponent<Renderer>().sharedMaterial = mat;
        PrefabUtility.SaveAsPrefabAsset(shard, PrefabFolder + "/WoodShard.prefab");
        Object.DestroyImmediate(shard);
        return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/WoodShard.prefab");
    }

    private static GameObject CreateMedkitFragments()
    {
        GameObject root = new GameObject("MedkitFragments");
        for (int i = 0; i < 7; i++)
        {
            GameObject bit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(bit.GetComponent<Collider>());
            bit.transform.SetParent(root.transform, false);
            bit.transform.localPosition = new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(-0.2f, 0.2f), 0f);
            bit.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            bit.transform.localScale = new Vector3(0.12f, 0.08f, 0.08f);
            Material m = CreateMaterial(root, "MedkitFragments_Material", new Color(0.85f, 0.9f, 0.9f));
            if (m != null) bit.GetComponent<Renderer>().sharedMaterial = m;
        }
        root.AddComponent<TimedDebris>();
        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/MedkitFragments.prefab");
        Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/MedkitFragments.prefab");
    }

    private static GameObject CreateLiquidPool()
    {
        GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Quad);
        pool.name = "LiquidPool";
        Object.DestroyImmediate(pool.GetComponent<MeshCollider>());
        pool.transform.localScale = new Vector3(2.4f, 1.8f, 1f);
        BoxCollider2D trigger = pool.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        Rigidbody2D body = pool.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        pool.AddComponent<LiquidPoolHazard>();
        Material mat = CreateMaterial(pool, "LiquidPool_Material", new Color(0.1f, 0.85f, 0.18f));
        if (mat != null) pool.GetComponent<Renderer>().sharedMaterial = mat;
        PrefabUtility.SaveAsPrefabAsset(pool, PrefabFolder + "/LiquidPool.prefab");
        Object.DestroyImmediate(pool);
        return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/LiquidPool.prefab");
    }

    private static void CreateLiquidFlask(GameObject source, GameObject poolPrefab)
    {
        GameObject flask = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        flask.name = "LiquidFlask";
        Object.DestroyImmediate(flask.GetComponent<CapsuleCollider>());
        flask.transform.localScale = new Vector3(0.65f, 1.05f, 0.45f);
        flask.AddComponent<CapsuleCollider2D>();
        Rigidbody2D body = flask.AddComponent<Rigidbody2D>();
        ConfigureBody(body, 2.5f);
        InteractiveProp prop = flask.AddComponent<InteractiveProp>();
        SetPropHealth(prop, 30f);
        SerializedObject so = new SerializedObject(prop);
        so.FindProperty("_spawnOnDestroyPrefab").objectReferenceValue = poolPrefab;
        so.FindProperty("_spawnOnDestroyCount").intValue = 1;
        so.FindProperty("_spawnImpulse").floatValue = 0f;
        so.ApplyModifiedPropertiesWithoutUndo();
        Material mat = CreateMaterial(source, "LiquidFlask_Material", new Color(0.12f, 0.72f, 0.68f));
        if (mat != null) flask.GetComponent<Renderer>().sharedMaterial = mat;
        GameObject liquid = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(liquid.GetComponent<Collider>());
        liquid.transform.SetParent(flask.transform, false);
        liquid.transform.localPosition = new Vector3(0f, -0.12f, -0.08f);
        liquid.transform.localScale = new Vector3(0.42f, 0.22f, 0.42f);
        Material liquidMat = CreateMaterial(source, "FlaskLiquid_Material", new Color(0.08f, 0.9f, 0.35f));
        if (liquidMat != null) liquid.GetComponent<Renderer>().sharedMaterial = liquidMat;
        PrefabUtility.SaveAsPrefabAsset(flask, PrefabFolder + "/LiquidFlask.prefab");
        Object.DestroyImmediate(flask);
    }

    private static void CreateMedkit(GameObject fragments)
    {
        GameObject kit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kit.name = "Medkit";
        Object.DestroyImmediate(kit.GetComponent<BoxCollider>());
        kit.transform.localScale = new Vector3(0.7f, 0.5f, 0.25f);
        BoxCollider2D trigger = kit.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        Rigidbody2D body = kit.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        HealthPickup pickup = kit.AddComponent<HealthPickup>();
        SerializedObject so = new SerializedObject(pickup);
        so.FindProperty("health").floatValue = 25f;
        so.FindProperty("healAmount").floatValue = 30f;
        so.FindProperty("breakVisualPrefab").objectReferenceValue = fragments;
        so.ApplyModifiedPropertiesWithoutUndo();
        Material mat = CreateMaterial(kit, "Medkit_Material", new Color(0.85f, 0.12f, 0.16f));
        if (mat != null) kit.GetComponent<Renderer>().sharedMaterial = mat;
        PrefabUtility.SaveAsPrefabAsset(kit, PrefabFolder + "/Medkit.prefab");
        Object.DestroyImmediate(kit);
    }

    private static void SetPropHealth(InteractiveProp prop, float health)
    {
        SerializedObject so = new SerializedObject(prop);
        so.FindProperty("_maxHealth").floatValue = health;
        so.FindProperty("_destroyOnZeroHealth").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureBody(Rigidbody2D body, float mass)
    {
        body.mass = mass; body.gravityScale = 0f; body.constraints = RigidbodyConstraints2D.None;
    }

    private static Material CreateMaterial(GameObject source, string name, Color color)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Renderer r = source.GetComponentInChildren<Renderer>(true);
            if (r == null || r.sharedMaterial == null) return null;
            material = new Material(r.sharedMaterial);
            material.name = name;
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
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
