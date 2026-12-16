using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JuiceExecutor : MonoBehaviour, IJuiceSink
{
    private const float PunchSeconds = 0.45f;

    [SerializeField] private RectTransform shakeTarget;
    [SerializeField] private Graphic flashOverlay;
    [SerializeField] private RectTransform guardTarget;
    [SerializeField] private GuardFaceView face;

    private MotionProfile _profile = MotionProfile.Full;
    private Vector2 _shakeBase;
    private Coroutine _shake;
    private Coroutine _flash;
    private Coroutine _punch;
    private int _shakeCount;

    private void Awake()
    {
        if (shakeTarget == null || flashOverlay == null || guardTarget == null)
        {
            Debug.LogError("JuiceExecutor is missing a reference. Check Shake Target, Flash Overlay and Guard Target.", this);
            return;
        }

        _shakeBase = shakeTarget.anchoredPosition;
        flashOverlay.raycastTarget = false;
        SetFlash(Color.white, 0f);
    }

    private void Start()
    {
        _profile = MotionProfile.For(new PlayerPrefsMotionStore().ReduceMotion);
    }

    private void OnDisable()
    {
        if (shakeTarget != null)
        {
            shakeTarget.anchoredPosition = _shakeBase;
        }

        if (guardTarget != null)
        {
            guardTarget.localScale = Vector3.one;
        }

        if (flashOverlay != null)
        {
            SetFlash(Color.white, 0f);
        }
    }

    public void Play(JuiceEvent juiceEvent)
    {
        if (shakeTarget == null || flashOverlay == null || guardTarget == null)
        {
            return;
        }

        if (face != null)
        {
            face.React(juiceEvent);
        }
        
        JuiceRecipe recipe = JuiceRecipes.For(juiceEvent);

        float shake = recipe.ShakePixels * _profile.ShakeScale;
        float flash = recipe.FlashAlpha * _profile.FlashScale;
        float punch = recipe.GuardPunch * _profile.PunchScale;

        if (shake > 0f)
        {
            Restart(ref _shake, ShakeRoutine(shake, recipe.ShakeSeconds));
        }

        if (flash > 0f)
        {
            Restart(ref _flash, FlashRoutine(recipe.FlashColor, flash, recipe.FlashSeconds));
        }

        if (punch > 0f)
        {
            Restart(ref _punch, PunchRoutine(punch));
        }
    }

    private void Restart(ref Coroutine slot, IEnumerator routine)
    {
        if (slot != null)
        {
            StopCoroutine(slot);
        }

        slot = StartCoroutine(routine);
    }

    private IEnumerator ShakeRoutine(float pixels, float seconds)
    {
        _shakeCount++;
        int seed = _shakeCount;
        float elapsed = 0f;

        while (elapsed < seconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / seconds;

            shakeTarget.anchoredPosition = _shakeBase
                + new Vector2(ShakeCurve.OffsetX(t, pixels, seed), ShakeCurve.OffsetY(t, pixels, seed));

            yield return null;
        }

        shakeTarget.anchoredPosition = _shakeBase;
        _shake = null;
    }

    private IEnumerator FlashRoutine(Color color, float alpha, float seconds)
    {
        float elapsed = 0f;

        while (elapsed < seconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Easing.Clamp01(elapsed / seconds);
            float fade = (1f - t) * (1f - t);

            SetFlash(color, alpha * fade);
            yield return null;
        }

        SetFlash(color, 0f);
        _flash = null;
    }

    private IEnumerator PunchRoutine(float amplitude)
    {
        float elapsed = 0f;

        while (elapsed < PunchSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / PunchSeconds;

            guardTarget.localScale = Vector3.one * (1f + amplitude * PunchCurve.Value(t));
            yield return null;
        }

        guardTarget.localScale = Vector3.one;
        _punch = null;
    }

    private void SetFlash(Color color, float alpha)
    {
        flashOverlay.color = new Color(color.r, color.g, color.b, alpha);
    }
}