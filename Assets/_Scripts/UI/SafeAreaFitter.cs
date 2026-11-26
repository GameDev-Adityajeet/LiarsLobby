using UnityEngine;

public class SafeAreaFitter : MonoBehaviour
{
    private UnityEngine.RectTransform _rectTransform;
    private UnityEngine.Rect _lastSafeArea;
    private UnityEngine.Vector2Int _lastScreenSize;

    private void Awake()
    {
        _rectTransform = GetComponent<UnityEngine.RectTransform>();
        Apply();
    }

    private void Update()
    {
        bool safeAreaChanged = UnityEngine.Screen.safeArea != _lastSafeArea;
        bool screenSizeChanged =
            UnityEngine.Screen.width != _lastScreenSize.x ||
            UnityEngine.Screen.height != _lastScreenSize.y;

        if (safeAreaChanged || screenSizeChanged)
        {
            Apply();
        }
    }

    private void Apply()
    {
        UnityEngine.Rect safeArea = UnityEngine.Screen.safeArea;
        int screenWidth = UnityEngine.Screen.width;
        int screenHeight = UnityEngine.Screen.height;

        _lastSafeArea = safeArea;
        _lastScreenSize = new UnityEngine.Vector2Int(screenWidth, screenHeight);

        if (screenWidth <= 0 || screenHeight <= 0)
        {
            return;
        }

        UnityEngine.Vector2 anchorMin = safeArea.position;
        UnityEngine.Vector2 anchorMax = safeArea.position + safeArea.size;

        anchorMin.x /= screenWidth;
        anchorMin.y /= screenHeight;
        anchorMax.x /= screenWidth;
        anchorMax.y /= screenHeight;

        _rectTransform.anchorMin = anchorMin;
        _rectTransform.anchorMax = anchorMax;
        _rectTransform.offsetMin = UnityEngine.Vector2.zero;
        _rectTransform.offsetMax = UnityEngine.Vector2.zero;
    }
}
