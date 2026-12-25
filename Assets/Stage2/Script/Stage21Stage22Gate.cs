// Phase 25 - area 6 exit gate. Puzzle solved + fog removed -> onAllowed (in-scene move to 2-2, Phase 30);
// otherwise onBlocked (2-1 loopback, Phase 30 D-17). Gate state is re-evaluated each time.
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Stage21Stage22Gate : MonoBehaviour
{
    public UnityEvent onAllowed;
    public UnityEvent onBlocked;

    void Awake() { Stage21Progress.EnsureSubscribed(); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        Stage21Progress.TryRemoveFog(); // Phase 30: gate sits in the fog area; avoids trigger-order race with Area6 (D-03/D-06)
        if (Stage21Progress.CanEnterStage22()) onAllowed.Invoke(); else onBlocked.Invoke();
    }
}
