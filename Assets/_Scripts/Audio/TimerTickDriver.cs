using System;
using UnityEngine;

public class TimerTickDriver : MonoBehaviour
{
    private readonly SecondTickDetector _detector = new SecondTickDetector();

    private IThinkTimerReader _timer;
    private IAudioPlayer _audio;

    public void Initialize(IThinkTimerReader timer, IAudioPlayer audio)
    {
        _timer = timer ?? throw new ArgumentNullException(nameof(timer));
        _audio = audio ?? throw new ArgumentNullException(nameof(audio));
        _detector.Reset();
    }

    private void Update()
    {
        if (_timer == null || _audio == null)
        {
            return;
        }

        if (_detector.ShouldTick(_timer.Remaining, _timer.IsLow))
        {
            _audio.Play(SoundId.TimeTick);
        }
    }
}