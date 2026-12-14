using UnityEngine;
using UnityEngine.UI;

public class HowToPlayButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private IntroCardView card;

    private void Awake()
    {
        if (button == null || card == null)
        {
            Debug.LogError("HowToPlayButton is missing a reference. Check Button and Card.", this);
            return;
        }

        button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClicked);
        }
    }

    private void OnClicked()
    {
        card.Show(null);
    }
}