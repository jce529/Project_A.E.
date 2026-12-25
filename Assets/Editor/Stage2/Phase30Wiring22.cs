using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Phase30Wiring22
{
    private const string ScenePath = "Assets/Scenes/2 stage/2 stage.unity";

    [MenuItem("Tools/Phase30/Wire 2-2")]
    public static void Run()
    {
        try
        {
            WireScene();
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"[Phase30Wiring22] unexpected failure — scene not saved\n{exception}");
        }
    }

    private static bool WireScene()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var anchors = FindSceneRoot(scene, "Anchors_Phase30");
        if (anchors == null) return Fail("missing Anchors_Phase30 — ask coordinator");

        var portal09 = FindRecursive(anchors.transform, "A22_Portal09");
        var arrival01 = FindRecursive(anchors.transform, "A22_Arrival01");
        var zone06 = FindRecursive(anchors.transform, "A22_Zone06EnvChange");
        var treasureFloodgate = FindRecursive(anchors.transform, "A22_TreasureFloodgate");
        var treasureChest = FindRecursive(anchors.transform, "A22_TreasureChest");
        var phase30Ui = FindRecursive(anchors.transform, "Phase30_UI");
        if (!Require(portal09, "A22_Portal09") ||
            !Require(arrival01, "A22_Arrival01") ||
            !Require(zone06, "A22_Zone06EnvChange") ||
            !Require(treasureFloodgate, "A22_TreasureFloodgate") ||
            !Require(treasureChest, "A22_TreasureChest") ||
            !Require(phase30Ui, "Phase30_UI")) return false;

        var fadeTransform = phase30Ui.Find("Fade");
        if (!Require(fadeTransform, "Phase30_UI/Fade")) return false;
        var fade = fadeTransform.GetComponent<CanvasGroup>();
        if (fade == null) return Fail("missing CanvasGroup on Phase30_UI/Fade — ask coordinator");

        var levers = Object.FindObjectsByType<WaterwayLever>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (levers.Length != 1) return Fail($"expected exactly 1 WaterwayLever, found {levers.Length}");

        if (!EnsureCollider(portal09, false, true, "A22_Portal09") ||
            !EnsureCollider(treasureFloodgate, true, false, "A22_TreasureFloodgate") ||
            !EnsureCollider(treasureChest, false, true, "A22_TreasureChest")) return false;

        var floodgate = GetOrAdd<TreasureFloodgate>(treasureFloodgate.gameObject);
        var floodgateData = new SerializedObject(floodgate);
        var gateProperty = floodgateData.FindProperty("gate");
        if (gateProperty == null) return Fail("missing serialized field TreasureFloodgate.gate");
        gateProperty.objectReferenceValue = null;
        floodgateData.ApplyModifiedProperties();

        var chest = GetOrAdd<TreasureChest>(treasureChest.gameObject);
        var chestData = new SerializedObject(chest);
        var closedVisual = chestData.FindProperty("closedVisual");
        var openedVisual = chestData.FindProperty("openedVisual");
        var tint = chestData.FindProperty("tint");
        if (closedVisual == null || openedVisual == null || tint == null)
            return Fail("missing one or more TreasureChest serialized fields");
        closedVisual.objectReferenceValue = null;
        openedVisual.objectReferenceValue = null;
        tint.objectReferenceValue = treasureChest.GetComponentInChildren<SpriteRenderer>(true);
        chestData.ApplyModifiedProperties();

        bool createdTempChildren = false;
        var envDefault = zone06.Find("Env_Default");
        var envChanged = zone06.Find("Env_Changed");
        if (zone06.childCount == 0 || envDefault != null || envChanged != null)
        {
            var envSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            if (envSprite == null) return Fail("missing built-in UI/Skin/UISprite.psd");
            envDefault = EnsureEnvVisual(zone06, "Env_Default", envSprite,
                new Color(0.2f, 0.45f, 0.8f, 0.6f), new Vector3(4f, 1f, 1f), ref createdTempChildren);
            envChanged = EnsureEnvVisual(zone06, "Env_Changed", envSprite,
                new Color(0.55f, 0.45f, 0.3f, 1f), new Vector3(4f, 0.5f, 1f), ref createdTempChildren);
            if (createdTempChildren) Debug.Log("[Phase30Wiring22] created temp env children");
        }

        var changedObjects = new List<GameObject>();
        var defaultObjects = new List<GameObject>();
        bool hasStateNamedChild = false;
        for (int i = 0; i < zone06.childCount; i++)
        {
            string childName = zone06.GetChild(i).name;
            if (ContainsStateName(childName, "Default") || ContainsStateName(childName, "Changed"))
                hasStateNamedChild = true;
        }
        for (int i = 0; i < zone06.childCount; i++)
        {
            var child = zone06.GetChild(i).gameObject;
            if (hasStateNamedChild && ContainsStateName(child.name, "Default")) defaultObjects.Add(child);
            else changedObjects.Add(child);
        }
        if (changedObjects.Count + defaultObjects.Count == 0)
            return Fail("A22_Zone06EnvChange has no environment children");

        var envToggle = GetOrAdd<Stage22WaterwayEnvToggle>(zone06.gameObject);
        var envData = new SerializedObject(envToggle);
        var leverProperty = envData.FindProperty("lever");
        var activeWhenChanged = envData.FindProperty("activeWhenChanged");
        var activeWhenDefault = envData.FindProperty("activeWhenDefault");
        if (leverProperty == null || activeWhenChanged == null || activeWhenDefault == null)
            return Fail("missing one or more Stage22WaterwayEnvToggle serialized fields");
        leverProperty.objectReferenceValue = levers[0];
        SetObjectArray(activeWhenChanged, changedObjects);
        SetObjectArray(activeWhenDefault, defaultObjects);
        envData.ApplyModifiedProperties();

        var teleport = GetOrAdd<Stage2FadeTeleport>(portal09.gameObject);
        var teleportData = new SerializedObject(teleport);
        var targetProperty = teleportData.FindProperty("target");
        var fadeProperty = teleportData.FindProperty("fade");
        var secondsProperty = teleportData.FindProperty("fadeSeconds");
        var fogProperty = teleportData.FindProperty("onlyWhileFogPresent");
        var interactableProperty = teleportData.FindProperty("interactable");
        if (targetProperty == null || fadeProperty == null || secondsProperty == null ||
            fogProperty == null || interactableProperty == null)
            return Fail("missing one or more Stage2FadeTeleport serialized fields");
        targetProperty.objectReferenceValue = arrival01;
        fadeProperty.objectReferenceValue = fade;
        secondsProperty.floatValue = 0.3f;
        fogProperty.boolValue = false;
        interactableProperty.boolValue = true;
        teleportData.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) return Fail($"failed to save {ScenePath}");
        Debug.Log($"[Phase30Wiring22] done (envChanged={changedObjects.Count}, envDefault={defaultObjects.Count})");
        return true;
    }

    private static bool EnsureCollider(Transform anchor, bool requireSolid, bool isTrigger, string name)
    {
        var colliders = anchor.GetComponentsInChildren<Collider2D>(true);
        if (!requireSolid && colliders.Length > 0) return true;
        if (requireSolid)
        {
            foreach (var collider in colliders)
                if (!collider.isTrigger) return true;
        }

        var added = anchor.gameObject.AddComponent<BoxCollider2D>();
        added.isTrigger = isTrigger;
        added.offset = Vector2.zero;
        added.size = new Vector2(1f, 2f);
        Debug.Log($"[Phase30Wiring22] added collider {name}");
        return true;
    }

    private static Transform EnsureEnvVisual(Transform parent, string name, Sprite sprite, Color color,
        Vector3 localScale, ref bool created)
    {
        var child = parent.Find(name);
        if (child == null)
        {
            child = new GameObject(name).transform;
            child.SetParent(parent, false);
            created = true;
        }
        child.localPosition = Vector3.zero;
        child.localScale = localScale;
        var renderer = GetOrAdd<SpriteRenderer>(child.gameObject);
        renderer.sprite = sprite;
        renderer.color = color;
        return child;
    }

    private static bool ContainsStateName(string name, string state)
    {
        return name.IndexOf(state, System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static void SetObjectArray(SerializedProperty property, List<GameObject> values)
    {
        property.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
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

    private static bool Require(Transform target, string name)
    {
        return target != null || Fail($"missing {name} — ask coordinator");
    }

    private static T GetOrAdd<T>(GameObject target) where T : Component
    {
        var existing = target.GetComponent<T>();
        return existing != null ? existing : target.AddComponent<T>();
    }

    private static bool Fail(string message)
    {
        Debug.LogError($"[Phase30Wiring22] {message}");
        return false;
    }
}
