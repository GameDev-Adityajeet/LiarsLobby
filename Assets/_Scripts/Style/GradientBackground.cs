using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GradientBackground : MonoBehaviour
{
    [SerializeField] private Color top = new Color(0.165f, 0.129f, 0.251f, 1f);
    [SerializeField] private Color bottom = new Color(0.071f, 0.059f, 0.110f, 1f);

    private Sprite _sprite;

    private void Awake()
    {
        Image image = GetComponent<Image>();

        if (image == null)
        {
            return;
        }

        _sprite = SpriteGenerator.BuildGradient(top, bottom);
        image.sprite = _sprite;
        image.type = Image.Type.Simple;
        image.color = Color.white;
        image.raycastTarget = false;
    }

    private void OnDestroy()
    {
        if (_sprite != null)
        {
            Destroy(_sprite.texture);
            Destroy(_sprite);
        }
    }
}