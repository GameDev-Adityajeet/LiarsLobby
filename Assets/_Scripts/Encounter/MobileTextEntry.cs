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
    [SerializeField] private Button backgroundButton;
    [SerializeField] private EncounterController encounter;
    [SerializeField] private bool useInEditor;

    private bool _active;
    private bool _open;
    private bool _wired;

    private void Awake()
    {
        if (field == null || overlayButton == null || popupPanel == null
            || popupInput == null || backgroundButton == null)
        {
            Debug.LogError("MobileTextEntry is missing a reference. Check Field, Overlay Button, Popup Panel, Popup Input and Background Button.", this);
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
        backgroundButton.onClick.AddListener(Finish);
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
        backgroundButton.onClick.RemoveListener(Finish);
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

    private void Finish()
    {
        if (!_open)
        {
            return;
        }

        _open = false;

        field.text = TextLimiter.Clean(popupInput.text, MaxLength);

        popupInput.DeactivateInputField();
        popupPanel.SetActive(false);

        if (encounter != null)
        {
            encounter.IsPaused = false;
        }
    }

    private void OnSubmit(string text)
    {
        Finish();
    }

    private void OnTyping(string text)
    {
        if (!_open)
        {
            return;
        }

        // Some phone keyboards have an Enter key that adds a new line.
        // Treat it as "I'm done" instead.
        if (text != null && (text.IndexOf('\n') >= 0 || text.IndexOf('\r') >= 0))
        {
            popupInput.SetTextWithoutNotify(text.Replace("\r", string.Empty).Replace("\n", string.Empty));
            Finish();
            return;
        }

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