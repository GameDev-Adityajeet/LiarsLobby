using TMPro;
using UnityEngine;

public class HeatView : MonoBehaviour
{
    [SerializeField] private TMP_Text wantedLabelText;
    [SerializeField] private TMP_Text shiftChangeText;

    public void Show(HeatModel model)
    {
        if (model == null)
        {
            throw new System.ArgumentNullException(nameof(model));
        }

        if (wantedLabelText == null || shiftChangeText == null)
        {
            Debug.LogError("HeatView is missing a reference. Check Wanted Label Text and Shift Change Text.", this);
            return;
        }

        wantedLabelText.text = "WANTED: " + model.Alias + "(level" + model.Level + "/" + model.MaxLevel + ")";
        shiftChangeText.text = model.ShiftLine;
    }
}