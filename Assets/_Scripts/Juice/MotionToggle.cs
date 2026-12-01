using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MotionToggle : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;

    private IMotionStore _store;

    private void Awake()
    {
        if (button == null || label == null)
        {
            Debug.LogError("MotionToggle is missing a reference. Check Button and Label.", this);
            return;
        }

        _store = new PlayerPrefsMotionStore();
        button.onClick.AddListener(OnClicked);
        Refresh();
    }

    private void OnDestroy()
    {
        if (button != null && _store != null)
        {
            button.onClick.RemoveListener(OnClicked);
        }
    }

    private void OnClicked()
    {
        _store.ReduceMotion = !_store.ReduceMotion;
        Refresh();
    }

    private void Refresh()
    {
        label.text = _store.ReduceMotion ? "MOTION: REDUCED" : "MOTION: FULL";
    }
}