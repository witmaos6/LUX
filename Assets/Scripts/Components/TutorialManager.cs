using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[DisallowMultipleComponent]
public sealed class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameEvent interactionSeen;
    [SerializeField] private GameEvent arrowInteractionSeen;
    [SerializeField] private GameEvent flashlightPickedUp;
    [SerializeField] private GameObject interactionTooltip;
    [SerializeField] private GameObject arrowInteractionTooltip;
    [SerializeField] private GameObject flashlightTooltip;
    [SerializeField, Min(0.1f)] private float displaySeconds = 4f;
    [SerializeField, Min(0.01f)] private float tooltipScale = 0.3f;

    private static string tutorialScene;
    private GameObject interactionInstance;
    private GameObject arrowInteractionInstance;
    private GameObject flashlightInstance;
    private static bool showedInteraction;
    private static bool showedArrowInteraction;
    private static bool showedFlashlight;
    private SpriteRenderer playerSprite;
    private Coroutine displayRoutine;
    private GameObject activeTooltip;
    private System.Action markActiveShown;

    public bool IsTutorialSession => tutorialScene == gameObject.scene.name;
    public static bool IsDeathScreenVisible =>
        DeathScreenController.Instance != null && DeathScreenController.Instance.isActiveAndEnabled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLaunch() => BeginPlaySession(null);

    public static void BeginPlaySession(string sceneName)
    {
        tutorialScene = sceneName;
        showedInteraction = false;
        showedArrowInteraction = false;
        showedFlashlight = false;
    }

    private void OnEnable()
    {
        if (!IsTutorialSession)
            return;

        if (interactionSeen != null)
            GameEventManager.Subscribe(interactionSeen, ShowInteraction);
        if (arrowInteractionSeen != null)
            GameEventManager.Subscribe(arrowInteractionSeen, ShowArrowInteraction);
        if (flashlightPickedUp != null)
            GameEventManager.Subscribe(flashlightPickedUp, ShowFlashlight);
    }

    private void OnDisable()
    {
        if (!IsTutorialSession)
            return;

        if (interactionSeen != null)
            GameEventManager.Unsubscribe(interactionSeen, ShowInteraction);
        if (arrowInteractionSeen != null)
            GameEventManager.Unsubscribe(arrowInteractionSeen, ShowArrowInteraction);
        if (flashlightPickedUp != null)
            GameEventManager.Unsubscribe(flashlightPickedUp, ShowFlashlight);

        CloseTooltip(markShown: false);
    }

    private void ShowInteraction()
    {
        if (showedInteraction || interactionInstance != null || interactionTooltip == null || IsDeathScreenVisible)
            return;

        interactionInstance = Show(interactionTooltip, GameBinding.Interaction, () => showedInteraction = true);
    }

    private void ShowArrowInteraction()
    {
        if (showedArrowInteraction || arrowInteractionInstance != null || arrowInteractionTooltip == null || IsDeathScreenVisible)
            return;

        arrowInteractionInstance = Show(arrowInteractionTooltip, GameBinding.ArrowInteraction, () => showedArrowInteraction = true);
    }

    private void ShowFlashlight()
    {
        if (showedFlashlight || flashlightInstance != null || flashlightTooltip == null || IsDeathScreenVisible)
            return;

        flashlightInstance = Show(flashlightTooltip, GameBinding.Flashlight, () => showedFlashlight = true);
    }

    private void LateUpdate()
    {
        if (IsTutorialSession && !showedFlashlight && flashlightInstance == null &&
            flashlightTooltip != null && flashlightPickedUp != null && !IsDeathScreenVisible &&
            SaveManager.HasItem(DropItem.ItemCode.Flashlight))
        {
            GameEventManager.Raise(flashlightPickedUp);
        }
    }

    private IEnumerator CompleteDisplay(GameObject instance, GameBinding binding)
    {
        while (!TryFindPlayerSprite())
        {
            yield return null;
            if (IsDeathScreenVisible)
            {
                displayRoutine = null;
                CloseTooltip(markShown: false);
                yield break;
            }
        }

        instance.transform.position = TooltipPosition();
        instance.SetActive(true);
        float elapsed = 0f;
        while (elapsed < displaySeconds)
        {
            yield return null;
            if (IsDeathScreenVisible)
            {
                displayRoutine = null;
                CloseTooltip(markShown: false);
                yield break;
            }

            if (WasTutorialKeyPressed(binding))
                break;

            if (playerSprite != null)
                instance.transform.position = TooltipPosition();

            elapsed += Time.deltaTime;
        }

        displayRoutine = null;
        CloseTooltip(markShown: true);
    }

    private static bool WasTutorialKeyPressed(GameBinding binding)
    {
        if (KeyBindingSettingsUI.IsCapturingInput || KeyBindingSettingsUI.ConsumedGameplayInputThisFrame)
            return false;

        Keyboard keyboard = Keyboard.current;
        return keyboard != null &&
               InputControlPath.TryFindControl(keyboard, KeyBindingSettings.GetPath(binding)) is ButtonControl key &&
               key.wasPressedThisFrame;
    }

    private bool TryFindPlayerSprite()
    {
        if (playerSprite == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                playerSprite = player.GetComponent<SpriteRenderer>();
        }

        return playerSprite != null;
    }

    private Vector3 TooltipPosition()
    {
        Bounds bounds = playerSprite.bounds;
        return new Vector3(bounds.center.x, bounds.max.y + 0.35f, bounds.center.z);
    }

    private GameObject Show(GameObject prefab, GameBinding binding, System.Action markShown)
    {
        CloseTooltip(markShown: activeTooltip != null && activeTooltip.activeSelf);

        GameObject instance = Instantiate(prefab, transform);
        instance.transform.localScale *= tooltipScale;
        instance.SetActive(false);
        activeTooltip = instance;
        markActiveShown = markShown;
        displayRoutine = StartCoroutine(CompleteDisplay(instance, binding));
        return instance;
    }

    private void CloseTooltip(bool markShown)
    {
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
            displayRoutine = null;
        }

        if (markShown)
            markActiveShown?.Invoke();

        if (activeTooltip != null)
        {
            activeTooltip.SetActive(false);
            Destroy(activeTooltip);
        }

        activeTooltip = null;
        markActiveShown = null;
    }
}
