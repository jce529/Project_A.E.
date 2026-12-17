using System;
using UnityEngine;

/// <summary>Phase 30 임시 보물상자. 열기 가능, 열린 상태 영구 저장(s2.b.chest.opened). 보상은 연결하지 않는다(보상 시스템 phase).</summary>
public class TreasureChest : MonoBehaviour, IPlayerInteractable
{
    [SerializeField] private GameObject closedVisual;
    [SerializeField] private GameObject openedVisual;
    [Tooltip("(선택) 열린 뒤 색을 바꿀 렌더러 — 임시 표시")]
    [SerializeField] private SpriteRenderer tint;
    [SerializeField] private Color openedColor = Color.gray;

    public bool Opened { get; private set; }
    public event Action<bool> Changed;

    private void Start()
    {
        Opened = Gimmick2Store.Get(Gimmick2Store.ChestOpened);
        ApplyVisual();
    }

    public bool CanInteract(PlayerInteraction player) => !Opened;
    public void Interact(PlayerInteraction player) => Open();

    public void Open()
    {
        if (Opened) return;
        Opened = true;
        ApplyVisual();
        Gimmick2Store.Set(Gimmick2Store.ChestOpened, true);
        Debug.Log("[TreasureChest] opened (reward not connected)");
        Changed?.Invoke(true);
    }

    private void ApplyVisual()
    {
        if (closedVisual != null) closedVisual.SetActive(!Opened);
        if (openedVisual != null) openedVisual.SetActive(Opened);
        if (tint != null && Opened) tint.color = openedColor;
    }
}
