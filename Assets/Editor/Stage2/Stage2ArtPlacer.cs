using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class Stage2ArtPlacer
{
    private const string ScenePath = "Assets/Scenes/2 stage/2 stage.unity";
    private const string LayoutPath = "Assets/Editor/Stage2/stage2_art_layout.json";

    [Serializable]
    private class Entry
    {
        public string sprite, parent, state;
        public float x, y, w, h, tint;
        public int order;
        public bool flip;
    }

    [Serializable]
    private class Layout
    {
        public Entry[] entries;
        public string[] hideSprites, hideTilemaps, darkTilemaps;
    }

    [MenuItem("Tools/Stage2/Place Art")]
    public static void Run()
    {
        try
        {
            Place();
        }
        catch (Exception exception)
        {
            Debug.LogError($"[Stage2ArtPlacer] scene not saved: {exception}");
        }
    }

    private static void Place()
    {
        var layout = JsonUtility.FromJson<Layout>(File.ReadAllText(LayoutPath));
        if (layout == null || layout.entries == null || layout.hideSprites == null ||
            layout.hideTilemaps == null || layout.darkTilemaps == null)
            throw new InvalidOperationException("invalid art layout");

        foreach (var file in Directory.GetFiles("Assets/Sprites/Stage2", "*.png", SearchOption.TopDirectoryOnly))
        {
            string path = file.Replace('\\', '/');
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException($"missing TextureImporter: {path}");
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool changed = importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                importer.spritePixelsPerUnit != 100 || importer.spritePivot != new Vector2(0.5f, 0.5f) ||
                settings.spriteAlignment != (int)SpriteAlignment.Center ||
                settings.spriteMeshType != SpriteMeshType.FullRect ||
                settings.spriteGenerateFallbackPhysicsShape || importer.mipmapEnabled ||
                importer.filterMode != FilterMode.Bilinear || importer.wrapMode != TextureWrapMode.Clamp ||
                !importer.alphaIsTransparency || importer.maxTextureSize != 2048;
            if (!changed) continue;
            importer.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = 100;
            settings.spritePivot = new Vector2(0.5f, 0.5f);
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        int colliders = CountColliders(scene);
        var oldArt = new List<GameObject>();
        foreach (var root in scene.GetRootGameObjects())
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                if (transform.name.StartsWith("Art_S2_", StringComparison.Ordinal) ||
                    (transform.parent == null && transform.name == "Stage2 Art"))
                    oldArt.Add(transform.gameObject);
        foreach (var art in oldArt)
            if (art != null) UnityEngine.Object.DestroyImmediate(art);

        var surface = FindPath(scene, "Grid/Surface", false).GetComponent<TilemapRenderer>();
        if (surface == null) throw new InvalidOperationException("missing Grid/Surface TilemapRenderer");
        var material = surface.sharedMaterial;
        var tablets = new GameObject[2, 2];
        for (int i = 0; i < layout.entries.Length; i++)
        {
            Entry entry = layout.entries[i];
            if (entry == null || entry.w <= 0 || entry.h <= 0)
                throw new InvalidOperationException($"invalid entry {i}");
            Sprite sprite = LoadSprite("Assets/Sprites/Stage2/" + entry.sprite + ".png");
            Transform parent = FindPath(scene, entry.parent, true);
            var art = new GameObject($"Art_S2_{entry.sprite}_{i}");
            art.layer = parent.gameObject.layer;
            art.transform.SetParent(parent, false);
            art.transform.SetPositionAndRotation(new Vector3(entry.x, entry.y, 0), Quaternion.identity);
            Vector3 scale = parent.lossyScale;
            if (Mathf.Abs(scale.x) < 0.00001f || Mathf.Abs(scale.y) < 0.00001f)
                throw new InvalidOperationException($"zero parent scale: {entry.parent}");
            art.transform.localScale = new Vector3(entry.w / (sprite.bounds.size.x * Mathf.Abs(scale.x)),
                entry.h / (sprite.bounds.size.y * Mathf.Abs(scale.y)), 1);
            var renderer = art.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.flipX = entry.flip;
            renderer.sortingOrder = entry.order;
            renderer.color = new Color(entry.tint, entry.tint, entry.tint, 1);
            renderer.sharedMaterial = material;
            if (entry.parent == "Stage21Progress/StoneTablet" || entry.parent == "Stage22Progress/StoneTablet")
            {
                int tablet = entry.parent.StartsWith("Stage21", StringComparison.Ordinal) ? 0 : 1;
                int state = entry.state == "alt" ? 1 : 0;
                if (tablets[tablet, state] != null) throw new InvalidOperationException("duplicate tablet art");
                tablets[tablet, state] = art;
                if (state == 1) art.SetActive(false);
            }
        }

        for (int i = 0; i < 2; i++)
        {
            if (tablets[i, 0] == null || tablets[i, 1] == null)
                throw new InvalidOperationException($"missing tablet art {i}");
            string prefix = i == 0 ? "Stage21Progress" : "Stage22Progress";
            var visual = FindPath(scene, prefix + "/ArtStates/ArtState_Tablet", false)
                .GetComponent<FlagStateVisual>();
            if (visual == null) throw new InvalidOperationException($"missing {prefix} tablet FlagStateVisual");
            var serialized = new SerializedObject(visual);
            var arts = serialized.FindProperty("arts");
            if (arts == null) throw new InvalidOperationException("missing FlagStateVisual.arts");
            arts.arraySize = 3;
            var states = new[] { FlagStateVisual.VisualState.Default, FlagStateVisual.VisualState.Active,
                FlagStateVisual.VisualState.Interacted };
            for (int j = 0; j < 3; j++)
            {
                var item = arts.GetArrayElementAtIndex(j);
                item.FindPropertyRelative("state").enumValueIndex = (int)states[j];
                item.FindPropertyRelative("sprite").objectReferenceValue = null;
                item.FindPropertyRelative("animatorTrigger").stringValue = "";
                var shown = item.FindPropertyRelative("showOnly");
                shown.arraySize = 1;
                shown.GetArrayElementAtIndex(0).objectReferenceValue = tablets[i, j == 0 ? 0 : 1];
            }
            serialized.ApplyModifiedProperties();
            RecordPrefab(visual);
        }

        foreach (string path in layout.hideSprites)
        {
            var renderer = FindPath(scene, path, false).GetComponent<SpriteRenderer>();
            if (renderer == null) throw new InvalidOperationException($"missing SpriteRenderer: {path}");
            renderer.enabled = false;
            RecordPrefab(renderer);
        }
        foreach (string path in layout.hideTilemaps)
        {
            var renderer = FindPath(scene, path, false).GetComponent<TilemapRenderer>();
            if (renderer == null) throw new InvalidOperationException($"missing TilemapRenderer: {path}");
            renderer.enabled = false;
            RecordPrefab(renderer);
        }
        foreach (string path in layout.darkTilemaps)
        {
            var tilemap = FindPath(scene, path, false).GetComponent<Tilemap>();
            if (tilemap == null) throw new InvalidOperationException($"missing Tilemap: {path}");
            tilemap.color = new Color(0.06f, 0.063f, 0.063f, 1);
            RecordPrefab(tilemap);
        }

        Transform camera = FindPath(scene, "Main Camera", false);
        foreach (string name in new[] { "back1", "back3" })
        {
            var child = camera.Find(name);
            var renderer = child == null ? null : child.GetComponent<SpriteRenderer>();
            if (renderer == null) throw new InvalidOperationException($"missing Main Camera/{name} SpriteRenderer");
            renderer.enabled = false;
            RecordPrefab(renderer);
        }
        AddBackground(camera, "bg_22", -100, SpriteMaskInteraction.None, material);
        AddBackground(camera, "bg_21", -99, SpriteMaskInteraction.VisibleInsideMask, material);

        Transform background = FindPath(scene, "Stage2 Art/Background", true);
        Sprite square = LoadSprite("Assets/map/Placeholder/WhiteSquare.png");
        var maskObject = new GameObject("Art_S2_mask_21");
        maskObject.layer = background.gameObject.layer;
        maskObject.transform.SetParent(background, false);
        maskObject.transform.SetPositionAndRotation(new Vector3(350, 15, 0), Quaternion.identity);
        Vector3 maskScale = background.lossyScale;
        if (Mathf.Abs(maskScale.x) < 0.00001f || Mathf.Abs(maskScale.y) < 0.00001f)
            throw new InvalidOperationException("zero background parent scale");
        maskObject.transform.localScale = new Vector3(500 / (square.bounds.size.x * Mathf.Abs(maskScale.x)),
            150 / (square.bounds.size.y * Mathf.Abs(maskScale.y)), 1);
        maskObject.AddComponent<SpriteMask>().sprite = square;

        if (CountColliders(scene) != colliders)
            throw new InvalidOperationException("Collider2D count changed");
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("scene save failed");
        Debug.Log($"[Stage2ArtPlacer] done entries={layout.entries.Length} hidden={layout.hideSprites.Length + layout.hideTilemaps.Length} colliders={colliders}");
    }

    private static Sprite LoadSprite(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        return sprite != null ? sprite : throw new InvalidOperationException($"missing sprite: {path}");
    }

    private static Transform FindPath(Scene scene, string path, bool createArtPath)
    {
        string[] parts = path.Split('/');
        Transform current = null;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == parts[0]) { current = root.transform; break; }
        if (current == null && createArtPath && parts[0] == "Stage2 Art")
            current = new GameObject("Stage2 Art").transform;
        if (current == null) throw new InvalidOperationException($"missing scene root: {parts[0]}");
        for (int i = 1; i < parts.Length; i++)
        {
            Transform child = current.Find(parts[i]);
            if (child == null && createArtPath && parts[0] == "Stage2 Art")
            {
                child = new GameObject(parts[i]).transform;
                child.SetParent(current, false);
            }
            if (child == null) throw new InvalidOperationException($"missing hierarchy path: {path}");
            current = child;
        }
        return current;
    }

    private static void AddBackground(Transform camera, string name, int order,
        SpriteMaskInteraction interaction, Material material)
    {
        Sprite sprite = LoadSprite("Assets/Sprites/Stage2/" + name + ".png");
        var art = new GameObject("Art_S2_" + name);
        art.layer = camera.gameObject.layer;
        art.transform.SetParent(camera, false);
        art.transform.localPosition = new Vector3(0, 0, 10);
        art.transform.localRotation = Quaternion.identity;
        float height = sprite.bounds.size.y * Mathf.Abs(camera.lossyScale.y);
        if (height < 0.00001f) throw new InvalidOperationException("zero camera scale");
        art.transform.localScale = Vector3.one * (11 / height);
        var renderer = art.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        renderer.maskInteraction = interaction;
        renderer.sharedMaterial = material;
    }

    private static int CountColliders(Scene scene)
    {
        int count = 0;
        foreach (var root in scene.GetRootGameObjects())
            count += root.GetComponentsInChildren<Collider2D>(true).Length;
        return count;
    }

    private static void RecordPrefab(Component component)
    {
        if (PrefabUtility.IsPartOfPrefabInstance(component))
            PrefabUtility.RecordPrefabInstancePropertyModifications(component);
    }
}
