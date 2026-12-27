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

        GameObject[] shards = CreateShardPrefabs();
        GameObject medkitFragments = CreateMedkitFragments();
        GameObject liquidPool = CreateLiquidPool();
        CreateElectricFenceTowerPrefab();

        CreateProp(barrel, "BlueBarrel", new Color(0.08f, 0.28f, 0.82f), 12f, 25f, false, 0f, null, 0, true);
        CreateProp(barrel, "ExplosiveBarrel", new Color(0.82f, 0.12f, 0.08f), 12f, 25f, true, 3.2f, null, 0);
        CreateProp(box, "ReinforcedCrate", new Color(0.42f, 0.48f, 0.53f), 55f, 162.5f, false, 0f, null, 0);

        // Upgrade the existing wooden Box prefab in place, preserving its original model.
        CreateProp(box, "Box", new Color(0.72f, 0.52f, 0.28f), 18f, 50f, false, 0f, shards, 5);
        CreateLiquidFlask(box, liquidPool);
        CreateMedkit(medkitFragments);
        CreateScorePickup("DataChip", 100, false);
        CreateScorePickup("ShinyCache", 250, true);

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
        bool explosive, float radius, GameObject[] shards, int shardCount, bool indestructible = false)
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
        so.FindProperty("_destroyOnZeroHealth").boolValue = !indestructible;
        so.FindProperty("_indestructible").boolValue = indestructible;
        so.FindProperty("_damageImpulseMultiplier").floatValue = 1f;
        so.FindProperty("_collisionDamage").floatValue = 8f;
        so.FindProperty("_minimumImpactSpeed").floatValue = 4f;
        so.FindProperty("_explodeOnDeath").boolValue = explosive;
        so.FindProperty("_explosionRadius").floatValue = radius;
        so.FindProperty("_explosionDamage").floatValue = 55f;
        so.FindProperty("_explosionForce").floatValue = 9f;
        SerializedProperty variants = so.FindProperty("_spawnOnDestroyVariants");
        variants.arraySize = shards == null ? 0 : shards.Length;
        if (shards != null)
            for (int i = 0; i < shards.Length; i++) variants.GetArrayElementAtIndex(i).objectReferenceValue = shards[i];
        so.FindProperty("_spawnOnDestroyCount").intValue = shardCount;
        so.FindProperty("_spawnImpulse").floatValue = 2.5f;
        so.ApplyModifiedPropertiesWithoutUndo();

        Material mat = CreateMaterial(source, name + "_Material", tint);
        if (mat != null)
            foreach (Renderer r in instance.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = mat;

        PrefabUtility.SaveAsPrefabAsset(instance, PrefabFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(instance);
    }


    private static void CreateElectricFenceTowerPrefab()
    {
        GameObject root = new GameObject("ElectricFenceTower");
        GameObject basePart = GameObject.CreatePrimitive(PrimitiveType.Cube);
        basePart.name = "Insulated Tower";
        Object.DestroyImmediate(basePart.GetComponent<Collider>());
        basePart.transform.SetParent(root.transform, false);
        basePart.transform.localPosition = Vector3.zero;
        basePart.transform.localScale = new Vector3(0.42f, 0.82f, 0.28f);
        Material metal = CreateMaterial(root, "ElectricFence_Metal", new Color(0.12f, 0.17f, 0.23f));
        if (metal != null) basePart.GetComponent<Renderer>().sharedMaterial = metal;

        GameObject emitter = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        emitter.name = "Energy Emitter";
        Object.DestroyImmediate(emitter.GetComponent<Collider>());
        emitter.transform.SetParent(root.transform, false);
        emitter.transform.localPosition = new Vector3(0f, 0.48f, -0.08f);
        emitter.transform.localScale = new Vector3(0.34f, 0.34f, 0.22f);
        Material energy = CreateMaterial(root, "ElectricFence_Emitter", new Color(0.18f, 0.78f, 1f));
        if (energy != null) emitter.GetComponent<Renderer>().sharedMaterial = energy;

        BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.48f, 0.9f);
        collider.isTrigger = false;
        root.AddComponent<ElectricFenceTower>();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/ElectricFenceTower.prefab");
        Object.DestroyImmediate(root);
    }

    private static GameObject[] CreateShardPrefabs()
    {
        return new[]
        {
            CreateShard("WoodShard_Long", PrimitiveType.Cube, new Vector3(0.87f, 0.37f, 0.16f)),
            CreateShard("WoodShard_Wide", PrimitiveType.Cube, new Vector3(0.63f, 0.57f, 0.15f)),
            CreateShard("WoodShard_Round", PrimitiveType.Cylinder, new Vector3(0.57f, 0.43f, 0.18f)),
            CreateShard("WoodShard_Chunk", PrimitiveType.Sphere, new Vector3(0.54f, 0.49f, 0.2f))
        };
    }

    private static GameObject CreateShard(string name, PrimitiveType shape, Vector3 scale)
    {
        GameObject shard = GameObject.CreatePrimitive(shape);
        shard.name = name;
        Object.DestroyImmediate(shard.GetComponent<Collider>());
        shard.transform.localScale = scale;
        Collider2D collider = shape == PrimitiveType.Sphere ? (Collider2D)shard.AddComponent<CircleCollider2D>() : shard.AddComponent<PolygonCollider2D>();
        Rigidbody2D body = shard.AddComponent<Rigidbody2D>();
        ConfigureBody(body, 1.4f);
        InteractiveProp prop = shard.AddComponent<InteractiveProp>();
        SetPropHealth(prop, 35f);
        Material mat = CreateMaterial(shard, name + "_Material", new Color(0.48f, 0.29f, 0.12f));
        if (mat != null) shard.GetComponent<Renderer>().sharedMaterial = mat;
        PrefabUtility.SaveAsPrefabAsset(shard, PrefabFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(shard);
        return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + name + ".prefab");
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
        GameObject pool = new GameObject("LiquidPool");
        // Scale both the visible spill and its damage trigger together.
        pool.transform.localScale = Vector3.one * 3.5f;
        MeshFilter filter = pool.AddComponent<MeshFilter>();
        MeshRenderer renderer = pool.AddComponent<MeshRenderer>();
        Mesh mesh = new Mesh();
        mesh.name = "IrregularLiquidPoolMesh";
        Vector2[] outline =
        {
            new Vector2(-1.25f, -0.25f), new Vector2(-0.95f, -0.78f),
            new Vector2(-0.25f, -0.92f), new Vector2(0.42f, -0.82f),
            new Vector2(1.05f, -0.48f), new Vector2(1.2f, 0.12f),
            new Vector2(0.78f, 0.72f), new Vector2(0.12f, 0.9f),
            new Vector2(-0.62f, 0.78f), new Vector2(-1.18f, 0.38f)
        };
        Vector3[] vertices = new Vector3[outline.Length + 1];
        vertices[0] = Vector3.zero;
        for (int i = 0; i < outline.Length; i++) vertices[i + 1] = outline[i];
        int[] triangles = new int[outline.Length * 3];
        for (int i = 0; i < outline.Length; i++)
        {
            int next = (i + 1) % outline.Length;
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = next + 1;
            triangles[i * 3 + 2] = i + 1;
        }
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        filter.sharedMesh = mesh;

        PolygonCollider2D trigger = pool.AddComponent<PolygonCollider2D>();
        trigger.SetPath(0, outline);
        trigger.isTrigger = true;
        Rigidbody2D body = pool.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        pool.AddComponent<LiquidPoolHazard>();
        Material mat = CreateMaterial(pool, "LiquidPool_Material", new Color(0.1f, 0.85f, 0.18f, 0.82f));
        if (mat != null) renderer.sharedMaterial = mat;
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
        SetPropHealth(prop, 25f);
        SerializedObject so = new SerializedObject(prop);
        SerializedProperty poolVariants = so.FindProperty("_spawnOnDestroyVariants");
        poolVariants.arraySize = 1;
        poolVariants.GetArrayElementAtIndex(0).objectReferenceValue = poolPrefab;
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


    private static void CreateScorePickup(string name, int points, bool isBox)
    {
        GameObject root = new GameObject(name);
        CircleCollider2D trigger = root.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = isBox ? 0.42f : 0.38f;
        Rigidbody2D body = root.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        ScorePickup pickup = root.AddComponent<ScorePickup>();
        SerializedObject so = new SerializedObject(pickup);
        so.FindProperty("_points").intValue = points;
        so.FindProperty("_rotationSpeed").floatValue = isBox ? 65f : 120f;
        so.FindProperty("_bobAmplitude").floatValue = 0.08f;
        so.ApplyModifiedPropertiesWithoutUndo();

        if (isBox)
        {
            GameObject caseBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(caseBody.GetComponent<Collider>());
            caseBody.name = "Gold Data Cache";
            caseBody.transform.SetParent(root.transform, false);
            caseBody.transform.localScale = new Vector3(0.62f, 0.48f, 0.24f);
            Material gold = CreateMaterial(root, "ShinyCache_Gold", new Color(1f, 0.62f, 0.08f));
            if (gold != null) caseBody.GetComponent<Renderer>().sharedMaterial = gold;

            GameObject highlight = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(highlight.GetComponent<Collider>());
            highlight.name = "Bright Lid";
            highlight.transform.SetParent(root.transform, false);
            highlight.transform.localPosition = new Vector3(0f, 0.13f, -0.13f);
            highlight.transform.localScale = new Vector3(0.48f, 0.08f, 0.035f);
            Material shine = CreateMaterial(root, "ShinyCache_Highlight", new Color(1f, 0.92f, 0.48f));
            if (shine != null) highlight.GetComponent<Renderer>().sharedMaterial = shine;
        }
        else
        {
            GameObject chip = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(chip.GetComponent<Collider>());
            chip.name = "Glowing Data Chip";
            chip.transform.SetParent(root.transform, false);
            chip.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            chip.transform.localScale = new Vector3(0.62f, 0.12f, 0.62f);
            Material cyan = CreateMaterial(root, "DataChip_Cyan", new Color(0.08f, 0.88f, 1f));
            if (cyan != null) chip.GetComponent<Renderer>().sharedMaterial = cyan;

            GameObject center = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(center.GetComponent<Collider>());
            center.name = "Chip Core";
            center.transform.SetParent(root.transform, false);
            center.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            center.transform.localScale = new Vector3(0.25f, 0.14f, 0.25f);
            Material white = CreateMaterial(root, "DataChip_Core", new Color(0.78f, 1f, 1f));
            if (white != null) center.GetComponent<Renderer>().sharedMaterial = white;
        }

        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(root);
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
            Shader shader = r != null && r.sharedMaterial != null ? r.sharedMaterial.shader : null;
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) { Debug.LogError("No compatible unlit shader found for " + name); return null; }
            material = new Material(shader);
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
