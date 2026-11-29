using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CaseFileRowView : MonoBehaviour
{
    [SerializeField] private Image shapeImage;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text weakText;
    [SerializeField] private TMP_Text resistText;
    [SerializeField] private Color unmetColor = new Color32(0x3A, 0x35, 0x50, 0xFF);

    public void Bind(CaseFileCard card, Sprite shape)
    {
        if (card == null)
        {
            throw new System.ArgumentNullException(nameof(card));
        }

        if (shapeImage == null || titleText == null || statsText == null || weakText == null || resistText == null)
        {
            Debug.LogError("CaseFileRowView is missing a reference. Check all five slots.", this);
            return;
        }

        shapeImage.sprite = shape;
        shapeImage.preserveAspect = true;
        shapeImage.color = card.Met ? card.Guard.Color : unmetColor;

        titleText.text = card.Title;
        statsText.text = card.StatsLine;
        weakText.text = card.WeakLine;
        resistText.text = card.ResistLine;
    }
}