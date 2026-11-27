using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ViewImage : InteractionObject
{
    private const float KeyboardScrollSpeed = 420f;

    public GameObject uiPrefab;
    public Transform canvasTransform;

    private GameObject uiInstance;
    private ScrollRect scrollRect;
    public GameEvent viewEvent;

    [SerializeField] private ClueItemCode itemCode = ClueItemCode.None;

    private void Awake()
    {
        interactionType = InteractionType.InteractionKey;

        if (canvasTransform == null)
        {
            canvasTransform = GameObject.Find("Canvas").transform;
        }
    }
    public override void ActivateInteraction(GameObject tryObject)
    {
        if(uiPrefab)
        {
            uiInstance = Instantiate(uiPrefab, canvasTransform);
            scrollRect = uiInstance.GetComponentInChildren<ScrollRect>();
            if(viewEvent)
            {
                GameEventManager.Raise(viewEvent);
            }

            if(itemCode != ClueItemCode.None)
            {
                ClueInventory clueInventory = tryObject.GetComponent<ClueInventory>();
                if(clueInventory != null)
                {
                    clueInventory.AddItem(itemCode);
                }
            }
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (scrollRect == null || !scrollRect.isActiveAndEnabled || !scrollRect.vertical ||
            scrollRect.content == null || keyboard == null)
            return;

        float direction = 0f;
        if (keyboard.upArrowKey.isPressed) direction += 1f;
        if (keyboard.downArrowKey.isPressed) direction -= 1f;
        if (direction == 0f) return;

        RectTransform viewport = scrollRect.viewport != null
            ? scrollRect.viewport
            : (RectTransform)scrollRect.transform;
        float scrollableHeight = scrollRect.content.rect.height - viewport.rect.height;
        if (scrollableHeight <= 0f) return;

        float normalizedDelta = direction * KeyboardScrollSpeed * Time.unscaledDeltaTime / scrollableHeight;
        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
            scrollRect.verticalNormalizedPosition + normalizedDelta);
    }

    public override void InputPressed()
    {
        scrollRect = null;
        if (uiInstance != null)
        {
            Destroy(uiInstance);
        }

        EndInteraction();
    }

    public override void CancelInteraction()
    {
        scrollRect = null;
        if (uiInstance != null)
            Destroy(uiInstance);

        base.CancelInteraction();
    }
}
