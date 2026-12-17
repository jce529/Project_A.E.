using System.Collections;
using UnityEngine;

/// <summary>Phase 30: 페이드 아웃 → 플레이어를 target 으로 이동 → 페이드 인.
/// 2-1 루프백(D-17, onlyWhileFogPresent=true), 2-1→2-2 씬 내 이동(D-05), 2-2 09→01 일방향 포탈(D-19, interactable=true)에 쓴다.</summary>
public class Stage2FadeTeleport : MonoBehaviour, IPlayerInteractable
{
    [SerializeField] private Transform target;
    [Tooltip("전체 화면 검은 Image 의 CanvasGroup (alpha 0 = 투명)")]
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private float fadeSeconds = 0.3f;
    [Tooltip("true 면 2-1 안개가 남아 있을 때만 동작 (루프백)")]
    [SerializeField] private bool onlyWhileFogPresent;
    [Tooltip("true 면 상호작용 키로 발동 (포탈). 콜라이더 필요")]
    [SerializeField] private bool interactable;
    [SerializeField] private string playerTag = "Player";

    public bool Busy { get; private set; }

    public bool CanInteract(PlayerInteraction player) => interactable && CanRun();
    public void Interact(PlayerInteraction player) => Teleport();

    private bool CanRun() => !Busy && target != null && !(onlyWhileFogPresent && Stage21Progress.IsFogRemoved());

    /// <summary>UnityEvent(게이트 onAllowed/onBlocked)에서 호출.</summary>
    public void Teleport()
    {
        if (CanRun()) StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        Busy = true;
        yield return Fade(0f, 1f);
        var p = GameObject.FindGameObjectWithTag(playerTag);
        if (p != null)
        {
            var rb = p.GetComponent<Rigidbody2D>();
            if (rb != null) { rb.linearVelocity = Vector2.zero; rb.position = target.position; }
            p.transform.position = target.position;
            Debug.Log($"[Stage2FadeTeleport] {name} -> {target.name}");
        }
        yield return Fade(1f, 0f);
        Busy = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fade == null) yield break;
        for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            fade.alpha = Mathf.Lerp(from, to, t / fadeSeconds);
            yield return null;
        }
        fade.alpha = to;
    }
}
