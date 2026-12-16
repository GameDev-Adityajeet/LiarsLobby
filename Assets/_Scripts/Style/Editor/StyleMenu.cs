using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class StyleMenu
{
    [MenuItem("Liars Lobby/Style/Add Rounded Corners To Selected")]
    public static void AddRounded()
    {
        int added = 0;

        foreach (GameObject target in Selection.gameObjects)
        {
            Image image = target.GetComponent<Image>();

            if (image == null || image.type == Image.Type.Filled || target.GetComponent<RoundedImage>() != null)
            {
                continue;
            }

            Undo.AddComponent<RoundedImage>(target);
            added++;
        }

        Debug.Log("STYLE | rounded corners added to " + added + " object(s). Press Play to see them.");
    }

    [MenuItem("Liars Lobby/Style/Add Soft Shadow To Selected")]
    public static void AddShadow()
    {
        int added = 0;

        foreach (GameObject target in Selection.gameObjects)
        {
            if (target.GetComponent<Graphic>() == null || target.GetComponent<Shadow>() != null)
            {
                continue;
            }

            Shadow shadow = Undo.AddComponent<Shadow>(target);
            shadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
            shadow.effectDistance = new Vector2(0f, -6f);
            added++;
        }

        Debug.Log("STYLE | soft shadow added to " + added + " object(s).");
    }
}