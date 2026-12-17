using System;
using UnityEngine;

/// <summary>Phase 30: 보물상자 접근용 수문(물길 제어 수문과 별개). 1회 제거 후 영구 삭제(s2.b.chestgate.removed), 로드 시 복원.</summary>
public class TreasureFloodgate : MonoBehaviour, IPlayerInteractable
{
    [Tooltip("제거 시 비활성화할 수문 오브젝트(비우면 자기 자신)")]
    [SerializeField] private GameObject gate;

    public bool Removed { get; private set; }
    public event Action<bool> Changed;

    private void Awake() { if (gate == null) gate = gameObject; }

    private void Start()
    {
        Removed = Gimmick2Store.Get(Gimmick2Store.ChestGateRemoved);
        if (Removed) gate.SetActive(false);
    }

    public bool CanInteract(PlayerInteraction player) => !Removed;
    public void Interact(PlayerInteraction player) => Remove();

    public void Remove()
    {
        if (Removed) return;
        Removed = true;
        Gimmick2Store.Set(Gimmick2Store.ChestGateRemoved, true);
        Changed?.Invoke(true);
        gate.SetActive(false);
    }
}
