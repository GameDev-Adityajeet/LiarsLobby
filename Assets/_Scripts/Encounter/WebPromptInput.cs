using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class WebPrompt
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern string LL_Prompt(string message, string current, int maxLength);

    public static string Ask(string message, string current, int maxLength)
    {
        string result = LL_Prompt(message ?? string.Empty, current ?? string.Empty, maxLength);
        return result ?? (current ?? string.Empty);
    }
#else
    public static string Ask(string message, string current, int maxLength)
    {
        return current ?? string.Empty;
    }
#endif
}

public class WebPromptInput : MonoBehaviour
{
    private const int MaxLength = 80;

    [SerializeField] private TMP_InputField field;
    [SerializeField] private Button overlayButton;
    [SerializeField] private string message = "Type your lie (80 characters max). Leave it empty to use only the chips.";

    private void Awake()
    {
        if (field == null || overlayButton == null)
        {
            Debug.LogError("WebPromptInput is missing a reference. Check Field and Overlay Button.", this);
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.mobileKeyboardSupport = false;
        field.readOnly = true;
        overlayButton.gameObject.SetActive(true);
        overlayButton.onClick.AddListener(OnOverlayClicked);
#else
        overlayButton.gameObject.SetActive(false);
#endif
    }

    private void OnDestroy()
    {
        if (overlayButton != null)
        {
            overlayButton.onClick.RemoveListener(OnOverlayClicked);
        }
    }

    private void OnOverlayClicked()
    {
        string result = WebPrompt.Ask(message, field.text, MaxLength);
        field.text = TextLimiter.Clean(result, MaxLength);
    }
}