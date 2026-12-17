using UnityEngine;

/// <summary>Phase 30: 2-2 06 구역 재방문 환경 변화. s2.b.waterway.changed 값에 따라 대상 오브젝트를 켜고 끈다(로드 시 복원).</summary>
public class Stage22WaterwayEnvToggle : MonoBehaviour
{
    [SerializeField] private WaterwayLever lever;
    [SerializeField] private GameObject[] activeWhenChanged;
    [SerializeField] private GameObject[] activeWhenDefault;

    private void OnEnable() { if (lever != null) lever.Changed += Apply; }
    private void OnDisable() { if (lever != null) lever.Changed -= Apply; }
    private void Start() { Apply(Gimmick2Store.Get(Gimmick2Store.WaterwayChanged)); }

    private void Apply(bool changed)
    {
        if (activeWhenChanged != null) foreach (var o in activeWhenChanged) if (o != null) o.SetActive(changed);
        if (activeWhenDefault != null) foreach (var o in activeWhenDefault) if (o != null) o.SetActive(!changed);
    }
}
