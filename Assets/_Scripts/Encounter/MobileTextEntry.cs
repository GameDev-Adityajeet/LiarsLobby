using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MobileTextEntry : MonoBehaviour
{
    private const int MaxLength = 80;

    [SerializeField] private TMP_InputField field;
    [SerializeField] private Button overlayButton;
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TMP_InputField popupInput;
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private Button doneButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button backgroundButton;
    [SerializeField] private EncounterController encounter;
    [SerializeField] private bool useInEditor;

    private bool _active;
    private bool _open;
    private bool _wired;

    private void Awake()
    {
        if (field == null || overlayButton == null || popupPanel == null
            || popupInput == null || doneButton == null || cancelButton == null)
        {
            Debug.LogError("MobileTextEntry is missing a reference. Check all the slots except Counter Text, Encounter and Use In Editor.", this);
            return;
        }

        popupPanel.SetActive(false);

        _active = IsNativeMobile() || useInEditor;
        overlayButton.gameObject.SetActive(_active);

        if (!_active)
        {
            return;
        }

        field.readOnly = true;
        popupInput.characterLimit = MaxLength;
        popupInput.shouldHideMobileInput = true;

        overlayButton.onClick.AddListener(Open);
        doneButton.onClick.AddListener(OnDone);
        cancelButton.onClick.AddListener(OnCancel);
        if (backgroundButton != null)
        {
            backgroundButton.onClick.AddListener(OnDone);
        }
        popupInput.onValueChanged.AddListener(OnTyping);
        popupInput.onSubmit.AddListener(OnSubmit);
        _wired = true;
    }

    private void OnDestroy()
    {
        if (_open && encounter != null)
        {
            encounter.IsPaused = false;
        }

        if (!_wired)
        {
            return;
        }

        overlayButton.onClick.RemoveListener(Open);
        doneButton.onClick.RemoveListener(OnDone);
        cancelButton.onClick.RemoveListener(OnCancel);

        if (backgroundButton != null)
        {
            backgroundButton.onClick.RemoveListener(OnDone);
        }
        popupInput.onValueChanged.RemoveListener(OnTyping);
        popupInput.onSubmit.RemoveListener(OnSubmit);
    }

    private static bool IsNativeMobile()
    {
        return Application.platform == RuntimePlatform.Android
            || Application.platform == RuntimePlatform.IPhonePlayer;
    }

    private void Open()
    {
        if (_open)
        {
            return;
        }

        _open = true;

        popupInput.text = field.text;
        popupPanel.SetActive(true);
        popupInput.Select();
        popupInput.ActivateInputField();
        UpdateCounter(popupInput.text);

        if (encounter != null)
        {
            encounter.IsPaused = true;
        }
    }

    private void Close(bool apply)
    {
        if (!_open)
        {
            return;
        }

        _open = false;

        if (apply)
        {
            field.text = TextLimiter.Clean(popupInput.text, MaxLength);
        }

        popupInput.DeactivateInputField();
        popupPanel.SetActive(false);

        if (encounter != null)
        {
            encounter.IsPaused = false;
        }
    }

    private void OnDone()
    {
        Close(true);
    }

    private void OnCancel()
    {
        Close(false);
    }

    private void OnSubmit(string text)
    {
        Close(true);
    }

    private void OnTyping(string text)
    {
        UpdateCounter(text);
    }

    private void UpdateCounter(string text)
    {
        if (counterText != null)
        {
            counterText.text = (text == null ? 0 : text.Length) + "/" + MaxLength;
        }
    }
}