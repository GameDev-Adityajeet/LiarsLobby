using UnityEngine;

public class ThinkTimerDriver : MonoBehaviour
{
    [SerializeField] private EncounterController encounter;
    [SerializeField, Min(0.01f)] private float maxStepSeconds = 0.25f;

    private ThinkTimer _timer;

    private void Awake()
    {
        if (encounter == null)
        {
            Debug.LogError("ThinkTimerDriver needs the Encounter reference.", this);
        }
    }

    public void Initialize(ThinkTimer timer)
    {
        _timer = timer ?? throw new System.ArgumentNullException(nameof(timer));
    }

    private void Update()
    {
        if (_timer == null || encounter == null || !encounter.IsAwaitingInput)
        {
            return;
        }

        _timer.Tick(Mathf.Min(Time.unscaledDeltaTime, maxStepSeconds));
    }
}