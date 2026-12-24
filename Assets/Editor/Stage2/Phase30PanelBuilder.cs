using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class Phase30PanelBuilder
{
    [MenuItem("Tools/Phase30/Build Panels")]
    public static void Run()
    {
        Build(
            "Assets/Prefabs/MapProgress/Stage21Progress.prefab",
            "StoneTablet",
            "StoneTablet/HintPanel",
            "●   ○   ●\nON   OFF   ON\n\n석판 힌트 (임시 이미지)");
        Build(
            "Assets/Prefabs/MapProgress/Stage21Progress.prefab",
            "Telescope",
            "Telescope/ViewPanel",
            "관측 이미지 (임시)\n망원경으로 내려다본 거대한 고목");
        Build(
            "Assets/Prefabs/MapProgress/Stage22Progress.prefab",
            "StoneTablet",
            "StoneTablet/HintPanel",
            "2-2 석판 (임시 이미지)");
    }

    private static void Build(string prefabPath, string ownerPath, string panelPath, string placeholderText)
    {
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        if (root == null)
        {
            Debug.LogError($"[Phase30PanelBuilder] failed to load {prefabPath}");
            return;
        }

        bool built = false;
        try
        {
            var owner = root.transform.Find(ownerPath);
            var panel = root.transform.Find(panelPath);
            if (owner == null)
            {
                Debug.LogError($"[Phase30PanelBuilder] missing {ownerPath}");
                return;
            }
            if (panel == null)
            {
                Debug.LogError($"[Phase30PanelBuilder] missing {panelPath}");
                return;
            }

            var hint = owner.GetComponent<StoneTabletHint>();
            var telescope = owner.GetComponent<Telescope>();
            if (hint == null && telescope == null)
            {
                Debug.LogError($"[Phase30PanelBuilder] missing panel owner component on {ownerPath}");
                return;
            }

            UnityAction close = hint != null ? hint.Close : telescope.Close;
            string ownerField = hint != null ? "hintPanel" : "viewPanel";
            Object ownerComponent = hint != null ? hint : telescope;

            var ownerData = new SerializedObject(ownerComponent);
            var panelProperty = ownerData.FindProperty(ownerField);
            if (panelProperty == null)
            {
                Debug.LogError($"[Phase30PanelBuilder] missing serialized field {ownerField} on {ownerPath}");
                return;
            }

            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                Debug.LogError("[Phase30PanelBuilder] missing LegacyRuntime.ttf");
                return;
            }

            int sibling = panel.GetSiblingIndex();
            string panelName = panel.name;
            var newPanel = new GameObject(
                panelName,
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            newPanel.transform.SetParent(owner, false);
            newPanel.transform.SetSiblingIndex(sibling);

            var panelRect = newPanel.GetComponent<RectTransform>();
            Stretch(panelRect);

            var canvas = newPanel.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            var scaler = newPanel.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Object.DestroyImmediate(panel.gameObject, true);

            panelProperty.objectReferenceValue = newPanel;
            ownerData.ApplyModifiedPropertiesWithoutUndo();

            var dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            dim.transform.SetParent(newPanel.transform, false);
            Stretch(dim.GetComponent<RectTransform>());
            dim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

            var art = new GameObject("Art", typeof(RectTransform), typeof(Image));
            art.transform.SetParent(newPanel.transform, false);
            var artRect = art.GetComponent<RectTransform>();
            artRect.anchorMin = new Vector2(0.5f, 0.5f);
            artRect.anchorMax = new Vector2(0.5f, 0.5f);
            artRect.sizeDelta = new Vector2(1100f, 680f);
            artRect.anchoredPosition = new Vector2(0f, 40f);
            var artImage = art.GetComponent<Image>();
            artImage.preserveAspect = true;

            var placeholder = new GameObject("Placeholder", typeof(RectTransform), typeof(Text));
            placeholder.transform.SetParent(art.transform, false);
            Stretch(placeholder.GetComponent<RectTransform>());
            var placeholderLabel = placeholder.GetComponent<Text>();
            ConfigureText(placeholderLabel, font, placeholderText, 64);
            placeholderLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            placeholderLabel.raycastTarget = false;

            var panelArt = art.AddComponent<Stage2PanelArt>();
            var panelArtData = new SerializedObject(panelArt);
            var imageProperty = panelArtData.FindProperty("image");
            var placeholderProperty = panelArtData.FindProperty("placeholder");
            if (imageProperty == null || placeholderProperty == null)
            {
                Debug.LogError("[Phase30PanelBuilder] missing Stage2PanelArt serialized fields");
                return;
            }
            imageProperty.objectReferenceValue = artImage;
            placeholderProperty.objectReferenceValue = placeholder;
            panelArtData.ApplyModifiedPropertiesWithoutUndo();

            var closeButton = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            closeButton.transform.SetParent(newPanel.transform, false);
            var closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.5f, 0f);
            closeRect.anchorMax = new Vector2(0.5f, 0f);
            closeRect.pivot = new Vector2(0.5f, 0f);
            closeRect.anchoredPosition = new Vector2(0f, 60f);
            closeRect.sizeDelta = new Vector2(260f, 84f);
            var closeImage = closeButton.GetComponent<Image>();
            closeImage.color = new Color(0.15f, 0.15f, 0.18f, 0.95f);
            var button = closeButton.GetComponent<Button>();
            button.targetGraphic = closeImage;

            var closeText = new GameObject("Text", typeof(RectTransform), typeof(Text));
            closeText.transform.SetParent(closeButton.transform, false);
            Stretch(closeText.GetComponent<RectTransform>());
            ConfigureText(closeText.GetComponent<Text>(), font, "닫기", 40);

            UnityEventTools.AddPersistentListener(button.onClick, close);
            newPanel.SetActive(false);

            if (PrefabUtility.SaveAsPrefabAsset(root, prefabPath) == null)
            {
                Debug.LogError($"[Phase30PanelBuilder] failed to save {prefabPath}");
                return;
            }
            built = true;
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"[Phase30PanelBuilder] failed {prefabPath}:{panelPath}\n{exception}");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        if (built) Debug.Log($"[Phase30PanelBuilder] built {prefabPath}:{panelPath}");
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void ConfigureText(Text label, Font font, string value, int fontSize)
    {
        label.font = font;
        label.fontSize = fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.text = value;
    }
}
