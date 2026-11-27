using TMPro;
using UnityEngine;

public class RunHudView : MonoBehaviour
{
    [SerializeField] private TMP_Text gateLabelText;

    private void Awake()
    {
        if (gateLabelText == null)
        {
            Debug.LogError("RunHudView needs the Gate Label Text reference.", this);
        }
    }

    public void ShowGate(int current, int total)
    {
        if (gateLabelText == null)
        {
            return;
        }

        gateLabelText.text = "Gate " + current + "/" + total;
    }
}