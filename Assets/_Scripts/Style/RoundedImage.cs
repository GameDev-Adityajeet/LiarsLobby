using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class RoundedImage : MonoBehaviour
{
    [SerializeField, Range(4, 64)] private int cornerRadius = 24;

    private void Awake()
    {
        Image image = GetComponent<Image>();

        if (image == null)
        {
            return;
        }

        if (image.type == Image.Type.Filled)
        {
            Debug.LogWarning("RoundedImage was skipped: a filled image (like a bar) cannot have rounded corners.", this);
            return;
        }

        image.sprite = SpriteGenerator.GetRounded(cornerRadius);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1f;
    }
}