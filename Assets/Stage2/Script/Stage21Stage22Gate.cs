// Phase 25 - area 6 exit gate. Puzzle solved -> onAllowed (wire to the 2-2 scene transition);
// otherwise onBlocked (show message / keep a barrier). Gate state is re-evaluated each time.
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Stage21Stage22Gate : MonoBehaviour
{
    public UnityEvent onAllowed;
    public UnityEvent onBlocked;
    [SerializeField] private Transform stage22Entry;

    void Awake() { Stage21Progress.EnsureSubscribed(); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!Stage21Progress.CanEnterStage22())
        {
            onBlocked?.Invoke();
            return;
        }

        if (stage22Entry != null && other.attachedRigidbody != null)
        {
            other.attachedRigidbody.position = stage22Entry.position;
            other.attachedRigidbody.linearVelocity = Vector2.zero;
        }

        onAllowed?.Invoke();
    }
}
