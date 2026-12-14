using System;
using UnityEngine;
using UnityEngine.UI;

public class IntroCardView : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button gotItButton;

    private Action _onClosed;

    private void Awake()
    {
        if (panel == null || gotItButton == null)
        {
            Debug.LogError("IntroCardView is missing a reference. Check Panel and Got It Button.", this);
            return;
        }

        gotItButton.onClick.AddListener(OnGotIt);
        panel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (gotItButton != null)
        {
            gotItButton.onClick.RemoveListener(OnGotIt);
        }
    }

    public void Show(Action onClosed)
    {
        if (panel == null)
        {
            if (onClosed != null)
            {
                onClosed();
            }

            return;
        }

        _onClosed = onClosed;
        panel.SetActive(true);
    }

    private void OnGotIt()
    {
        panel.SetActive(false);

        Action callback = _onClosed;
        _onClosed = null;

        if (callback != null)
        {
            callback();
        }
    }
}