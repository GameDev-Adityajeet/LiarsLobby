using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyPanelView : MonoBehaviour
{
    [SerializeField] private TMP_Text streakText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text playButtonLabel;

    public event Action PlayRequested;

    private void Awake()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayClicked);
        }
    }

    private void OnDestroy()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(OnPlayClicked);
        }
    }

    public void Show(DailyStatus status)
    {
        if (status == null)
        {
            throw new ArgumentNullException(nameof(status));
        }

        if (streakText == null || hintText == null || playButton == null || playButtonLabel == null)
        {
            Debug.LogError("DailyPanelView is missing a reference. Check all four slots.", this);
            return;
        }

        streakText.text = status.Streak > 0
            ? "Streak " + status.Streak + (status.Streak == 1 ? " day" : " days") + "  (best " + status.BestStreak + ")"
            : "No streak yet";

        if (status.IsAvailable)
        {
            playButton.interactable = true;
            playButtonLabel.text = "PLAY DAILY";

            hintText.text = status.StreakAtRisk
                ? "Play today to keep your streak! +" + status.RewardFavors + " Favors"
                : "Same four guards for everyone today. +" + status.RewardFavors + " Favors";
        }
        else
        {
            playButton.interactable = false;
            playButtonLabel.text = "DAILY DONE";
            hintText.text = "Come back tomorrow to extend your streak.";
        }
    }

    private void OnPlayClicked()
    {
        playButton.interactable = false;
        PlayRequested?.Invoke();
    }
}