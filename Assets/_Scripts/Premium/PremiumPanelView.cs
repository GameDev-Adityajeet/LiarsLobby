using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PremiumPanelView : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button adButton;
    [SerializeField] private TMP_Text adLabel;
    [SerializeField] private Button passButton;
    [SerializeField] private TMP_Text passLabel;
    [SerializeField, Min(0.5f)] private float demoAdSeconds = 1.5f;

    private PremiumService _premium;
    private FreeTextBudget _budget;
    private bool _busy;

    private void Start()
    {
        if (statusText == null || adButton == null || adLabel == null || passButton == null || passLabel == null)
        {
            Debug.LogError("PremiumPanelView is missing a reference. Check all five slots.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        save.Load();

        _budget = new FreeTextBudget(save, new SystemClock());
        _premium = new PremiumService(new StubRewardedAdService(), new StubPurchaseService(), _budget);

        adButton.onClick.AddListener(OnAdClicked);
        passButton.onClick.AddListener(OnPassClicked);

        Refresh(string.Empty);
    }

    private void OnDestroy()
    {
        if (adButton != null)
        {
            adButton.onClick.RemoveListener(OnAdClicked);
        }

        if (passButton != null)
        {
            passButton.onClick.RemoveListener(OnPassClicked);
        }
    }

    private void OnAdClicked()
    {
        if (_busy || _premium == null || !_premium.CanWatchAd)
        {
            return;
        }

        StartCoroutine(AdRoutine());
    }

    private IEnumerator AdRoutine()
    {
        _busy = true;
        adButton.interactable = false;
        adLabel.text = "DEMO AD PLAYING...";

        yield return new WaitForSecondsRealtime(demoAdSeconds);

        _premium.TryWatchAd(granted => Refresh(granted
            ? "+" + PremiumService.LinesPerAd + " typed lines added. (Demo ad: no real ad was shown.)"
            : "The demo ad did not finish."));

        _busy = false;
    }

    private void OnPassClicked()
    {
        if (_premium == null)
        {
            return;
        }

        PurchaseOutcome outcome = _premium.TryBuyPass("smooth_talker_pass");

        Refresh(outcome == PurchaseOutcome.Purchased
            ? "Purchased."
            : "The Smooth-Talker Pass is not available in this demo. No payment was taken.");
    }

    private void Refresh(string message)
    {
        string prefix = message.Length > 0 ? message + "\n" : string.Empty;
        statusText.text = prefix + "Typed lines left today: " + _budget.Remaining;

        bool canWatch = _premium.CanWatchAd;
        adButton.interactable = canWatch && !_busy;
        adLabel.text = canWatch ? "WATCH DEMO AD  (+" + PremiumService.LinesPerAd + " typed lines)" : "AD LIMIT REACHED TODAY";
        passLabel.text = "SMOOTH-TALKER PASS  (not available)";
    }
}