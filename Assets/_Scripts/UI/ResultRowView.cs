using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultRowView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image swatch;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text reasonText;
    [SerializeField] private TMP_Text verdictText;

    [Header("Colors")]
    [SerializeField] private Color passedColor = new Color32(0x4C, 0xC3, 0x8A, 0xFF);
    [SerializeField] private Color caughtColor = new Color32(0xE4, 0x57, 0x2E, 0xFF);
    [SerializeField] private Color dimColor = new Color32(0x6F, 0x6A, 0x80, 0xFF);
    [SerializeField] private Color nameColor = new Color32(0xF5, 0xF0, 0xE6, 0xFF);
    [SerializeField, Range(0f, 1f)] private float notReachedAlpha = 0.3f;

    public void Bind(GateRecap recap)
    {
        if (swatch == null || nameText == null || reasonText == null || verdictText == null)
        {
            Debug.LogError("ResultRowView is missing a reference. Check all four slots.", this);
            return;
        }

        if (recap == null)
        {
            Debug.LogError("ResultRowView.Bind was given a null recap.", this);
            return;
        }

        nameText.text = recap.GuardName;
        reasonText.text = recap.Reason;

        Color swatchColor = recap.GuardColor;

        switch (recap.Status)
        {
            case GateRecapStatus.Passed:
                verdictText.text = "PASS";
                verdictText.color = passedColor;
                nameText.color = nameColor;
                break;

            case GateRecapStatus.Caught:
                verdictText.text = "CAUGHT";
                verdictText.color = caughtColor;
                nameText.color = nameColor;
                break;

            default:
                verdictText.text = "-";
                verdictText.color = dimColor;
                nameText.color = dimColor;
                swatchColor.a = notReachedAlpha;
                break;
        }

        swatch.color = swatchColor;
    }
}