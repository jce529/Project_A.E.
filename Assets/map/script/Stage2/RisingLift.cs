using System;
using UnityEngine;

/// <summary>상승 장치. 가동(Raised) 중 플레이어가 올라타면 highPoint 로 오르고, 비면 lowPoint 로 돌아온다. 보통 WaterWheel 이 제어한다.</summary>
public class RisingLift : MonoBehaviour
{
    [SerializeField] private Transform platform;
    [SerializeField] private Transform lowPoint;
    [SerializeField] private Transform highPoint;
    [SerializeField] private float speed = 2f;

    public bool Raised { get; private set; }
    public event Action<bool> Changed;

    private Collider2D platformCollider;
    private bool ascending;

    private void Awake()
    {
        if (platform == null) platform = transform;
        platformCollider = platform.GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (lowPoint == null || highPoint == null) return;
        // 한번 출발하면 위에 닿을 때까지 오르고, 위에서 비면 다시 내려온다.
        if (!Raised) ascending = false;
        else if (HasPlayer(1)) ascending = true;
        else if (platform.position == highPoint.position) ascending = false;

        if (!ascending && HasPlayer(-1)) return; // 아래에 있는 플레이어를 바닥으로 밀어 넣지 않는다.

        Transform target = ascending ? highPoint : lowPoint;
        platform.position = Vector3.MoveTowards(platform.position, target.position, speed * Time.deltaTime);
    }

    // 발판 바로 위(1) 또는 바로 아래(-1)에 플레이어가 있는가.
    private bool HasPlayer(int side)
    {
        if (platformCollider == null) return false;
        Bounds b = platformCollider.bounds;
        var center = new Vector2(b.center.x, b.center.y + side * (b.extents.y + 0.25f));
        foreach (var hit in Physics2D.OverlapBoxAll(center, new Vector2(b.size.x * 0.9f, 0.4f), 0f))
            if (hit.CompareTag("Player") && (hit.bounds.center.y - b.center.y) * side > 0f) return true;
        return false;
    }

    /// <summary>fire=false 면 로드 복원(아래 위치에서 대기, 이벤트 없음).</summary>
    public void SetRaised(bool raised, bool fire)
    {
        if (Raised == raised) return;
        Raised = raised;
        Gimmick2Store.Set(Gimmick2Store.LiftRaised, raised);
        if (!fire)
        {
            if (lowPoint != null) platform.position = lowPoint.position;
            return;
        }
        Changed?.Invoke(raised);
    }
}
