using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyView : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private TMP_Text repText;
    [SerializeField] private TMP_Text favorsText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text nextUnlockText;

    [Header("Wanted poster")]
    [SerializeField] private Image wantedShape;
    [SerializeField] private TMP_Text wantedNameText;
    [SerializeField] private TMP_Text wantedLineText;

    private ProceduralShapeSpriteProvider _shapes;

    private void OnDestroy()
    {
        if (_shapes != null)
        {
            _shapes.Dispose();
            _shapes = null;
        }
    }

    public void Show(LobbyModel model)
    {
        if (model == null)
        {
            throw new System.ArgumentNullException(nameof(model));
        }

        if (repText == null || favorsText == null || statsText == null || nextUnlockText == null
            || wantedShape == null || wantedNameText == null || wantedLineText == null)
        {
            Debug.LogError("LobbyView is missing a reference. Check all seven slots.", this);
            return;
        }

        repText.text = "Rep " + model.Rep;
        favorsText.text = "Favors " + model.Favors;

        statsText.text = "Runs " + model.RunsPlayed + "     Vaults " + model.VaultsCracked
            + "\nPassed " + model.GatesPassed + "     Caught " + model.GatesCaught;

        nextUnlockText.text = string.IsNullOrEmpty(model.NextUnlock)
            ? "Everything unlocked"
            : "Next unlock: " + model.NextUnlock;

        ShowWanted(model);
    }

    private void ShowWanted(LobbyModel model)
    {
        wantedLineText.text = model.WantedLine;

        if (model.WantedGuard == null)
        {
            wantedShape.enabled = false;
            wantedNameText.text = "NOBODY REMEMBERS YOU";
            return;
        }

        if (_shapes == null)
        {
            _shapes = new ProceduralShapeSpriteProvider();
        }

        wantedShape.enabled = true;
        wantedShape.preserveAspect = true;
        wantedShape.sprite = _shapes.Get(model.WantedGuard.Shape);
        wantedShape.color = model.WantedGuard.Color;
        wantedNameText.text = model.WantedGuard.DisplayName.ToUpperInvariant() + " REMEMBERS YOU";
    }
}