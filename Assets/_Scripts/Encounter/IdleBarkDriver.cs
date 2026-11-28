using UnityEngine;

public class IdleBarkDriver : MonoBehaviour
{
    private const float MaxStepSeconds = 0.25f;

    [SerializeField] private EncounterController encounter;
    [SerializeField] private GuardView guardView;
    [SerializeField, Min(1f)] private float secondsBetweenBarks = 9f;

    private IBarkSource _source;
    private IdleBarkTimer _timer;
    private GateSession _watchedSession;
    private int _watchedAttempts;

    private void Awake()
    {
        if (encounter == null || guardView == null)
        {
            Debug.LogError("IdleBarkDriver is missing a reference. Check Encounter and Guard View.", this);
        }
    }

    public void Initialize(IBarkSource source)
    {
        _source = source ?? throw new System.ArgumentNullException(nameof(source));
        _timer = new IdleBarkTimer(secondsBetweenBarks);
    }

    private void Update()
    {
        if (_source == null || _timer == null || encounter == null || guardView == null)
        {
            return;
        }

        GateSession session = encounter.Session;
        int attempts = session != null ? session.AttemptsUsed : 0;

        if (session != _watchedSession || attempts != _watchedAttempts)
        {
            _watchedSession = session;
            _watchedAttempts = attempts;
            _timer.Reset();
            return;
        }

        if (!encounter.IsAwaitingInput)
        {
            return;
        }

        if (_timer.Tick(Mathf.Min(Time.unscaledDeltaTime, MaxStepSeconds)))
        {
            string bark = _source.NextBark(session.Guard);

            if (!string.IsNullOrEmpty(bark))
            {
                guardView.Say(bark);
            }
        }
    }
}