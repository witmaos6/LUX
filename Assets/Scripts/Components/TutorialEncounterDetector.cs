using UnityEngine;

[DisallowMultipleComponent]
public sealed class TutorialEncounterDetector : MonoBehaviour
{
    [SerializeField] private GameEvent interactionSeen;
    [SerializeField] private GameEvent arrowInteractionSeen;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (TutorialManager.IsDeathScreenVisible)
            return;

        InteractionObject target = collision.GetComponentInParent<InteractionObject>();
        if (target == null || !target.isActiveAndEnabled || !target.CompareTag("Interaction"))
            return;

        GameEvent encounter = target.interactionType switch
        {
            InteractionObject.InteractionType.InteractionKey => interactionSeen,
            InteractionObject.InteractionType.ArrowKey => arrowInteractionSeen,
            _ => null
        };

        if (encounter != null)
            GameEventManager.Raise(encounter);
    }
}
