using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Localization;
using UnityEngine.UI;

public class KeyBindingSettingsUI : MonoBehaviour
{
    [Serializable]
    private class BindingRow
    {
        public GameBinding binding = GameBinding.Interaction;
        public Button rebindButton = null;
        public TMP_Text keyText = null;

        [NonSerialized] public ColorBlock originalColors;
        [NonSerialized] public bool hasOriginalColors;
    }

    [Header("Canvas UI References")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private TMP_Text hintText;

    [SerializeField] LocalizedString hintTextMessageRef;
    [SerializeField] LocalizedString hintErrorMessageRef;

    [Header("Binding Rows")]
    [SerializeField] private List<BindingRow> bindingRows = new();

    [Header("Behaviour")]
    [SerializeField] private bool hidePanelOnStart = true;

    [Header("Selected Button Visual")]
    [SerializeField] private Color selectedButtonColor = new Color(1f, 0.75f, 0.2f, 1f);

    private IDisposable listenOperation;
    private int inputConsumedFrame = -1;
    private BindingRow listeningRow;

    public static bool IsCapturingInput { get; private set; }
    public static bool ConsumedGameplayInputThisFrame { get; private set; }
    public bool IsOpen => settingsPanel != null && settingsPanel.activeSelf;
    public bool IsListening => listenOperation != null;
    public bool ConsumedInputThisFrame => inputConsumedFrame == Time.frameCount;

    private void Awake()
    {
        if (openButton != null)
            openButton.onClick.AddListener(Open);

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetBindings);

        foreach (BindingRow row in bindingRows)
        {
            if (row.rebindButton == null)
                continue;

            BindingRow capturedRow = row;
            row.rebindButton.onClick.AddListener(() => BeginListening(capturedRow));
        }

        if (hidePanelOnStart && settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        KeyBindingSettings.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        KeyBindingSettings.Changed -= Refresh;
        StopListening();
    }

    public void Open()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        SetHint(hintTextMessageRef); // LocaleService ������ ����
        Refresh();
    }

    public void Close()
    {
        StopListening();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void ResetBindings()
    {
        StopListening();
        KeyBindingSettings.ResetAll();
        SetHint(hintTextMessageRef);
    }

    public void Refresh()
    {
        foreach (BindingRow row in bindingRows)
        {
            if (row.keyText != null)
                row.keyText.text = KeyBindingSettings.GetDisplayName(row.binding);
        }
    }

    private void BeginListening(BindingRow row)
    {
        StopListening();
        listeningRow = row;
        SetListeningVisual(row, true);
        IsCapturingInput = true;
        ConsumedGameplayInputThisFrame = false;
        SetHint(hintTextMessageRef);

        listenOperation = InputSystem.onAnyButtonPress.CallOnce(control =>
        {
            listenOperation = null;
            inputConsumedFrame = Time.frameCount;
            IsCapturingInput = false;
            ConsumedGameplayInputThisFrame = true;

            if (control.device is not Keyboard)
            {
                ClearListeningVisual();
                SetHint(hintErrorMessageRef);
                return;
            }

            if (control == Keyboard.current.escapeKey)
            {
                ClearListeningVisual();
                SetHint(hintTextMessageRef);
                return;
            }

            KeyBindingSettings.Set(row.binding, control.path);
            ClearListeningVisual();
            SetHint(hintTextMessageRef);
        });
    }

    private void SetListeningVisual(BindingRow row, bool selected)
    {
        if (row == null || row.rebindButton == null)
            return;

        if (!row.hasOriginalColors)
        {
            row.originalColors = row.rebindButton.colors;
            row.hasOriginalColors = true;
        }

        if (!selected)
        {
            row.rebindButton.colors = row.originalColors;
            return;
        }

        ColorBlock colors = row.originalColors;
        colors.normalColor = selectedButtonColor;
        colors.highlightedColor = selectedButtonColor;
        colors.selectedColor = selectedButtonColor;
        colors.pressedColor = selectedButtonColor;
        row.rebindButton.colors = colors;
    }

    private void ClearListeningVisual()
    {
        if (listeningRow == null)
            return;

        SetListeningVisual(listeningRow, false);
        listeningRow = null;
    }

    private void SetHint(LocalizedString messageRef)
    {
        if (hintText != null)
        {
            LocaleService.instance.SetLocaleText(hintText, messageRef);
        }
    }

    private void StopListening()
    {
        listenOperation?.Dispose();
        listenOperation = null;
        IsCapturingInput = false;
        ClearListeningVisual();
    }

    private void LateUpdate()
    {
        ConsumedGameplayInputThisFrame = false;
    }

    private void OnDestroy()
    {
        if (openButton != null)
            openButton.onClick.RemoveListener(Open);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(Close);

        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetBindings);
    }
}
