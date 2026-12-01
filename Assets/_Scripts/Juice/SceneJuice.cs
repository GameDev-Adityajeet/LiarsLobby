using UnityEngine;
using UnityEngine.UI;

public class SceneJuice : MonoBehaviour
{
    private void Start()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            if (button.GetComponent<ButtonPress>() == null)
            {
                button.gameObject.AddComponent<ButtonPress>();
            }
        }
    }
}