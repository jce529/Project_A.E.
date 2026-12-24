using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 키보드 메뉴 조작의 공통 부분 (KEYBOARD-ONLY-PLAN 1번).
// 메뉴 루트에 붙이면 열릴 때 첫 항목을 선택하고, 선택이 풀리면 되돌리고, 닫힐 때 이전 선택으로 돌아간다.
// 이동과 확인 입력 자체는 씬의 InputSystemUIInputModule 이 처리한다.
[DisallowMultipleComponent]
public class MenuFocus : MonoBehaviour
{
    private const float FrameThickness = 4f;
    private static readonly Color FrameColor = new Color(1f, 0.85f, 0.3f, 1f);

    // 열린 순서. 겹쳐 열리면 마지막 메뉴만 선택을 관리한다.
    private static readonly List<MenuFocus> open = new List<MenuFocus>();

    private static int lastCancelFrame = -1;

    // 처음 선택할 항목. 비워 두면 계층 순서의 첫 항목.
    public Selectable first;
    // Esc 로 한 단계 뒤로 갈 때의 동작. 비워 두면 Esc 를 처리하지 않는다.
    public Action onCancel;
    // 위아래로 줄을 옮길 때 그 줄에서 마지막으로 골랐던 칸으로 간다(탭). 격자에서는 꺼서 같은 열로 간다.
    public bool returnToLastUsed = true;

    private GameObject previous;
    private GameObject current;
    private GameObject frame;
    // 여러 칸이 있는 줄로 돌아갈 때 마지막으로 골랐던 칸(예: 열려 있는 탭)을 고르기 위한 사용 순서.
    private readonly Dictionary<Selectable, int> lastUse = new Dictionary<Selectable, int>();

    private void OnEnable()
    {
        open.Add(this);
        current = null;
        lastUse.Clear();
        if (EventSystem.current != null) previous = EventSystem.current.currentSelectedGameObject;
    }

    private void OnDisable()
    {
        open.Remove(this);
        if (frame != null) frame.SetActive(false);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(IsUsable(previous) ? previous : null);
        previous = null;
    }

    private void LateUpdate()
    {
        var events = EventSystem.current;
        bool onTop = events != null && open[open.Count - 1] == this && !SaveSlotDialog.IsOpen;
        if (frame != null && frame.activeSelf != onTop) frame.SetActive(onTop);
        if (!onTop) return;

        // 맨 위 메뉴가 닫히면 아래 메뉴가 같은 프레임에 맨 위가 되므로, Esc 한 번에 하나만 닫는다.
        if (onCancel != null && lastCancelFrame != Time.frameCount
            && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            lastCancelFrame = Time.frameCount;
            onCancel();
            return;
        }

        var selected = events.currentSelectedGameObject;
        if (!IsUsable(selected) || !selected.transform.IsChildOf(transform))
        {
            selected = IsUsable(current) ? current : FirstUsable();
            events.SetSelectedGameObject(selected);
        }
        if (selected == null) return;
        // 탭 전환처럼 선택은 그대로인데 항목만 바뀌는 경우가 있어 매 프레임 갱신한다.
        UpdateNavigation(selected.GetComponent<Selectable>());
        if (selected == current) return;

        current = selected;
        ShowFrame(current.GetComponent<Selectable>());
        ScrollIntoView((RectTransform)current.transform);
    }

    private static bool IsUsable(GameObject target)
    {
        if (target == null || !target.activeInHierarchy) return false;
        var selectable = target.GetComponent<Selectable>();
        return selectable != null && selectable.IsInteractable();
    }

    private GameObject FirstUsable()
    {
        if (first != null && IsUsable(first.gameObject)) return first.gameObject;
        foreach (var selectable in GetComponentsInChildren<Selectable>())
            if (IsUsable(selectable.gameObject)) return selectable.gameObject;
        return null;
    }

    // 자동 탐색은 가로로 먼 항목을 건너뛰므로, 계층 순서대로 줄을 나눠 위아래는 바로 옆 줄, 좌우는 같은 줄로 잇는다.
    private void UpdateNavigation(Selectable selected)
    {
        if (selected.gameObject != current) lastUse[selected] = Time.frameCount;

        var rows = new List<List<Selectable>>();
        foreach (var item in GetComponentsInChildren<Selectable>())
        {
            if (!item.IsInteractable()) continue;
            if (rows.Count == 0 || !SameRow(rows[rows.Count - 1][0], item)) rows.Add(new List<Selectable>());
            rows[rows.Count - 1].Add(item);
        }

        int row = rows.FindIndex(r => r.Contains(selected));
        int column = rows[row].IndexOf(selected);
        selected.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnUp = row > 0 ? Pick(rows[row - 1], selected) : null,
            selectOnDown = row < rows.Count - 1 ? Pick(rows[row + 1], selected) : null,
            selectOnLeft = column > 0 ? rows[row][column - 1] : null,
            selectOnRight = column < rows[row].Count - 1 ? rows[row][column + 1] : null
        };
    }

    private static bool SameRow(Selectable a, Selectable b)
    {
        var rectA = (RectTransform)a.transform;
        var rectB = (RectTransform)b.transform;
        float height = Mathf.Min(rectA.rect.height * rectA.lossyScale.y, rectB.rect.height * rectB.lossyScale.y);
        return Mathf.Abs(Center(rectA).y - Center(rectB).y) < height * 0.5f;
    }

    private Selectable Pick(List<Selectable> row, Selectable from)
    {
        Selectable best = row[0];
        int bestUse = -1;
        float bestDistance = float.PositiveInfinity;
        float x = Center((RectTransform)from.transform).x;
        foreach (var item in row)
        {
            int use = returnToLastUsed && lastUse.TryGetValue(item, out int frameUsed) ? frameUsed : -1;
            float distance = Mathf.Abs(Center((RectTransform)item.transform).x - x);
            if (use < bestUse || (use == bestUse && distance >= bestDistance)) continue;
            best = item;
            bestUse = use;
            bestDistance = distance;
        }
        return best;
    }

    private static Vector3 Center(RectTransform rect) => rect.TransformPoint(rect.rect.center);

    // 버튼의 선택 색은 평소 색과 거의 같아 구분되지 않으므로 테두리로 표시한다.
    private void ShowFrame(Selectable selected)
    {
        // 토글은 루트가 체크 칸보다 넓으므로 실제로 보이는 칸을 두른다.
        var target = selected is Toggle && selected.targetGraphic != null
            ? selected.targetGraphic.rectTransform : (RectTransform)selected.transform;
        if (frame == null)
        {
            frame = new GameObject("Focus Frame", typeof(RectTransform), typeof(LayoutElement));
            frame.GetComponent<LayoutElement>().ignoreLayout = true;
            AddEdge(new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, FrameThickness));
            AddEdge(new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, FrameThickness));
            AddEdge(new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(FrameThickness, 0f));
            AddEdge(new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(FrameThickness, 0f));
        }
        frame.transform.SetParent(target, false);
        frame.transform.SetAsLastSibling();
        var rect = (RectTransform)frame.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        frame.SetActive(true);
    }

    private void AddEdge(Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
    {
        var edge = new GameObject("Edge", typeof(RectTransform), typeof(Image));
        edge.transform.SetParent(frame.transform, false);
        var rect = (RectTransform)edge.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = size;
        var image = edge.GetComponent<Image>();
        image.color = FrameColor;
        image.raycastTarget = false;
    }

    private static void ScrollIntoView(RectTransform target)
    {
        var scroll = target.GetComponentInParent<ScrollRect>();
        if (scroll == null || scroll.content == null || !target.IsChildOf(scroll.content)) return;

        var viewport = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, target);
        float shift = 0f;
        if (bounds.max.y > viewport.rect.yMax) shift = viewport.rect.yMax - bounds.max.y;
        else if (bounds.min.y < viewport.rect.yMin) shift = viewport.rect.yMin - bounds.min.y;
        if (shift == 0f) return;

        scroll.velocity = Vector2.zero;
        scroll.content.anchoredPosition += new Vector2(0f, shift);
    }
}
