using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Phase30Wiring21
{
    private const string ScenePath = "Assets/Scenes/2 stage/2 stage.unity";
    private const string ProgressPrefabPath = "Assets/Prefabs/MapProgress/Stage21Progress.prefab";
    private const string TempMobPath = "Assets/Enemy/Monster_Alpha/Prefab/TempMob.prefab";
    private const string BulletPath = "Assets/Enemy/Monster_Alpha/Prefab/bullet.prefab";

    [MenuItem("Tools/Phase30/Wire 2-1")]
    public static void Run()
    {
        try
        {
            if (!EnsureTempMob()) return;
            if (!WireProgressPrefab()) return;
            if (!WireScene()) return;
            Debug.Log("[Phase30Wiring21] done");
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"[Phase30Wiring21] unexpected failure — nothing further saved\n{exception}");
        }
    }

    private static bool EnsureTempMob()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(TempMobPath) != null) return true;

        int enemyLayer = LayerMask.NameToLayer("Enemy");
        var bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BulletPath);
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (enemyLayer < 0) return Fail("missing Enemy layer");
        if (bulletPrefab == null) return Fail($"missing bullet prefab {BulletPath}");
        if (sprite == null) return Fail("missing built-in UI/Skin/UISprite.psd");

        var root = new GameObject("TempMob");
        try
        {
            root.tag = "Enemy";
            root.layer = enemyLayer;

            var renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = new Color(0.35f, 0.6f, 0.25f, 1f);

            root.AddComponent<BoxCollider2D>().size = Vector2.one;
            root.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;

            var firePoint = new GameObject("FirePoint").transform;
            firePoint.SetParent(root.transform, false);
            firePoint.localPosition = new Vector3(0.6f, 0f, 0f);

            var mob = root.AddComponent<enemy>();
            mob.bulletPrefab = bulletPrefab;
            mob.firePoint = firePoint;
            mob.fireRate = 0.5f;
            mob.detectionRange = 5f;

            var serializedMob = new SerializedObject(mob);
            if (!SetFloat(serializedMob, "maxHealth", 30f) || !SetFloat(serializedMob, "health", 30f)) return false;
            serializedMob.ApplyModifiedPropertiesWithoutUndo();

            if (PrefabUtility.SaveAsPrefabAsset(root, TempMobPath) == null)
                return Fail($"failed to save {TempMobPath}");
        }
        finally
        {
            Object.DestroyImmediate(root);
        }

        return true;
    }

    private static bool WireProgressPrefab()
    {
        var root = PrefabUtility.LoadPrefabContents(ProgressPrefabPath);
        if (root == null) return Fail($"failed to load {ProgressPrefabPath}");

        bool save = false;
        try
        {
            var area6 = root.transform.Find("AreaTriggers/Area6");
            var treeMonster = root.transform.Find("TreeMonster");
            if (area6 == null) return Fail("missing prefab object AreaTriggers/Area6");
            if (treeMonster == null) return Fail("missing prefab object TreeMonster");

            var trigger = area6.GetComponent<Stage21AreaTrigger>();
            if (trigger == null) return Fail("missing Stage21AreaTrigger on AreaTriggers/Area6");
            trigger.removesFog = true;

            var placeholder = treeMonster.Find("Monster");
            if (placeholder != null) Object.DestroyImmediate(placeholder.gameObject);
            save = true;
        }
        finally
        {
            if (save) PrefabUtility.SaveAsPrefabAsset(root, ProgressPrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        return save;
    }

    private static bool WireScene()
    {
        var tempMobPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TempMobPath);
        if (tempMobPrefab == null) return Fail($"missing temp mob prefab {TempMobPath}");

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var anchors = FindSceneRoot(scene, "Anchors_Phase30");
        if (anchors == null) return Fail("missing anchor Anchors_Phase30 — ask coordinator");

        var hiddenPath = FindRecursive(anchors.transform, "A21_HiddenPath06");
        var loopback = FindRecursive(anchors.transform, "A21_LoopbackReturn");
        var tabletArea = FindRecursive(anchors.transform, "A21_TabletEnemyArea05");
        var treeAnchor = FindRecursive(anchors.transform, "A21_TreeMonster");
        var arrival = FindRecursive(anchors.transform, "A22_Arrival01");
        if (!RequireAnchor(hiddenPath, "A21_HiddenPath06") ||
            !RequireAnchor(loopback, "A21_LoopbackReturn") ||
            !RequireAnchor(tabletArea, "A21_TabletEnemyArea05") ||
            !RequireAnchor(treeAnchor, "A21_TreeMonster") ||
            !RequireAnchor(arrival, "A22_Arrival01")) return false;

        var spawn1 = tabletArea.Find("Spawn1");
        var spawn2 = tabletArea.Find("Spawn2");
        var spawn3 = tabletArea.Find("Spawn3");
        if (!RequireAnchor(spawn1, "A21_TabletEnemyArea05/Spawn1") ||
            !RequireAnchor(spawn2, "A21_TabletEnemyArea05/Spawn2") ||
            !RequireAnchor(spawn3, "A21_TabletEnemyArea05/Spawn3")) return false;

        var gates = Object.FindObjectsByType<Stage21Stage22Gate>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (gates.Length != 1) return Fail($"expected exactly 1 Stage21Stage22Gate, found {gates.Length}");

        var progressRoot = gates[0].transform.parent;
        if (progressRoot == null) return Fail("missing Stage21Progress root above Stage22Gate");
        var stoneTabletTransform = progressRoot.Find("StoneTablet");
        var treeMonsterTransform = progressRoot.Find("TreeMonster");
        var gateTransform = progressRoot.Find("Stage22Gate");
        if (stoneTabletTransform == null) return Fail("missing Stage21Progress/StoneTablet");
        if (treeMonsterTransform == null) return Fail("missing Stage21Progress/TreeMonster");
        if (gateTransform == null) return Fail("missing Stage21Progress/Stage22Gate");

        var tablet = stoneTabletTransform.GetComponent<StoneTabletHint>();
        var treeTransform = treeMonsterTransform.GetComponent<TreeMonsterTransform>();
        var gate = gateTransform.GetComponent<Stage21Stage22Gate>();
        if (tablet == null) return Fail("missing StoneTabletHint on Stage21Progress/StoneTablet");
        if (treeTransform == null) return Fail("missing TreeMonsterTransform on Stage21Progress/TreeMonster");
        if (gate == null) return Fail("missing Stage21Stage22Gate on Stage21Progress/Stage22Gate");

        if (!EnsureFadeUi(anchors.transform, out CanvasGroup fade)) return false;

        var enemies = new HP[3];
        Transform[] spawns = { spawn1, spawn2, spawn3 };
        for (int i = 0; i < spawns.Length; i++)
        {
            var instance = EnsureMobInstance(spawns[i], tempMobPrefab, true, Vector3.zero);
            if (instance == null) return false;
            enemies[i] = instance.GetComponent<HP>();
            if (enemies[i] == null) return Fail($"TempMob under Spawn{i + 1} has no HP component");
        }

        var tabletData = new SerializedObject(tablet);
        var areaEnemies = tabletData.FindProperty("areaEnemies");
        var clearedKey = tabletData.FindProperty("clearedKey");
        if (areaEnemies == null) return Fail("missing serialized field StoneTabletHint.areaEnemies");
        if (clearedKey == null) return Fail("missing serialized field StoneTabletHint.clearedKey");
        areaEnemies.arraySize = enemies.Length;
        for (int i = 0; i < enemies.Length; i++) areaEnemies.GetArrayElementAtIndex(i).objectReferenceValue = enemies[i];
        clearedKey.stringValue = "s2.a.area5.cleared";
        tabletData.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(tablet);

        // BUG-309: anchor is the tree trigger centre (ground + 2.21); drop the mob to ground + 1.0 like the tablet mobs so attacks reach it.
        var treeMob = EnsureMobInstance(treeAnchor, tempMobPrefab, false, new Vector3(0f, -1.21f, 0f));
        if (treeMob == null) return false;
        var treeData = new SerializedObject(treeTransform);
        var monsterObject = treeData.FindProperty("monsterObject");
        if (monsterObject == null) return Fail("missing serialized field TreeMonsterTransform.monsterObject");
        monsterObject.objectReferenceValue = treeMob;
        treeData.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(treeTransform);

        var solidCollider = FindSolidCollider(hiddenPath);
        if (solidCollider == null)
        {
            var blocker = hiddenPath.gameObject.AddComponent<BoxCollider2D>();
            blocker.isTrigger = false;
            blocker.size = new Vector2(2f, 4f);
            blocker.offset = Vector2.zero;
        }

        var fogController = GetOrAdd<Stage21FogController>(hiddenPath.gameObject);
        fogController.fog = hiddenPath.gameObject;
        PrefabUtility.RecordPrefabInstancePropertyModifications(fogController);

        var loopbackTeleport = GetOrAdd<Stage2FadeTeleport>(loopback.gameObject);
        if (!ConfigureTeleport(loopbackTeleport, loopback, fade, true)) return false;
        var arrivalTeleport = GetOrAdd<Stage2FadeTeleport>(arrival.gameObject);
        if (!ConfigureTeleport(arrivalTeleport, arrival, fade, false)) return false;

        gate.onAllowed ??= new UnityEvent();
        gate.onBlocked ??= new UnityEvent();
        RemovePersistentListeners(gate.onAllowed);
        RemovePersistentListeners(gate.onBlocked);
        UnityEventTools.AddPersistentListener(gate.onAllowed, arrivalTeleport.Teleport);
        UnityEventTools.AddPersistentListener(gate.onBlocked, loopbackTeleport.Teleport);
        PrefabUtility.RecordPrefabInstancePropertyModifications(gate);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) return Fail($"failed to save {ScenePath}");
        AssetDatabase.SaveAssets();
        return true;
    }

    private static bool EnsureFadeUi(Transform anchors, out CanvasGroup fade)
    {
        fade = null;
        var ui = FindRecursive(anchors, "Phase30_UI");
        if (ui == null)
        {
            ui = new GameObject("Phase30_UI", typeof(RectTransform)).transform;
            ui.SetParent(anchors, false);
            ui.localPosition = Vector3.zero;
        }
        if (ui.GetComponent<RectTransform>() == null) return Fail("Phase30_UI must use RectTransform");

        var canvas = GetOrAdd<Canvas>(ui.gameObject);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = GetOrAdd<CanvasScaler>(ui.gameObject);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        GetOrAdd<GraphicRaycaster>(ui.gameObject);

        var fadeTransform = ui.Find("Fade");
        if (fadeTransform == null)
        {
            fadeTransform = new GameObject("Fade", typeof(RectTransform)).transform;
            fadeTransform.SetParent(ui, false);
        }
        var rect = fadeTransform.GetComponent<RectTransform>();
        if (rect == null) return Fail("Phase30_UI/Fade must use RectTransform");
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = GetOrAdd<Image>(fadeTransform.gameObject);
        image.color = Color.black;
        image.raycastTarget = false;
        fade = GetOrAdd<CanvasGroup>(fadeTransform.gameObject);
        fade.alpha = 0f;
        fade.blocksRaycasts = false;
        fade.interactable = false;
        return true;
    }

    private static GameObject EnsureMobInstance(Transform parent, GameObject prefab, bool active, Vector3 localPosition)
    {
        var child = parent.Find("TempMob");
        GameObject instance;
        if (child == null)
        {
            instance = PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
            if (instance == null)
            {
                Fail($"failed to instantiate TempMob under {parent.name}");
                return null;
            }
            instance.name = "TempMob";
        }
        else
        {
            instance = child.gameObject;
        }

        instance.transform.localPosition = localPosition;
        instance.SetActive(active);
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
        if (instance.GetComponent<enemy>() == null)
        {
            Fail($"TempMob under {parent.name} has no enemy component");
            return null;
        }
        return instance;
    }

    private static bool ConfigureTeleport(Stage2FadeTeleport teleport, Transform target, CanvasGroup fade, bool fogOnly)
    {
        var data = new SerializedObject(teleport);
        var targetProperty = data.FindProperty("target");
        var fadeProperty = data.FindProperty("fade");
        var secondsProperty = data.FindProperty("fadeSeconds");
        var fogProperty = data.FindProperty("onlyWhileFogPresent");
        var interactableProperty = data.FindProperty("interactable");
        if (targetProperty == null || fadeProperty == null || secondsProperty == null || fogProperty == null || interactableProperty == null)
            return Fail("missing one or more Stage2FadeTeleport serialized fields");

        targetProperty.objectReferenceValue = target;
        fadeProperty.objectReferenceValue = fade;
        secondsProperty.floatValue = 0.3f;
        fogProperty.boolValue = fogOnly;
        interactableProperty.boolValue = false;
        data.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(teleport);
        return true;
    }

    private static Collider2D FindSolidCollider(Transform root)
    {
        foreach (var collider in root.GetComponentsInChildren<Collider2D>(true))
            if (!collider.isTrigger) return collider;
        return null;
    }

    private static GameObject FindSceneRoot(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == name) return root;
        return null;
    }

    private static Transform FindRecursive(Transform root, string name)
    {
        if (root.name == name) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            var found = FindRecursive(root.GetChild(i), name);
            if (found != null) return found;
        }
        return null;
    }

    private static bool RequireAnchor(Transform anchor, string name)
    {
        return anchor != null || Fail($"missing anchor {name} — ask coordinator");
    }

    private static T GetOrAdd<T>(GameObject target) where T : Component
    {
        var existing = target.GetComponent<T>();
        return existing != null ? existing : target.AddComponent<T>();
    }

    private static void RemovePersistentListeners(UnityEvent unityEvent)
    {
        for (int i = unityEvent.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(unityEvent, i);
    }

    private static bool SetFloat(SerializedObject target, string name, float value)
    {
        var property = target.FindProperty(name);
        if (property == null) return Fail($"missing serialized field enemy.{name}");
        property.floatValue = value;
        return true;
    }

    private static bool Fail(string message)
    {
        Debug.LogError($"[Phase30Wiring21] {message}");
        return false;
    }
}
