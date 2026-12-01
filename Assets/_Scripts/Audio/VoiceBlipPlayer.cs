using System;
using System.Collections.Generic;
using UnityEngine;

public class VoiceBlipPlayer : MonoBehaviour, IVoicePlayer
{
    private const float LoudnessScale = 0.6f;

    private static VoiceBlipPlayer _instance;

    private readonly Dictionary<VoiceProfile, AudioClip[]> _clips = new Dictionary<VoiceProfile, AudioClip[]>();

    private AudioSource _source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
    }

    public static VoiceBlipPlayer GetOrCreate()
    {
        if (_instance == null)
        {
            GameObject host = new GameObject("VoiceBlipPlayer");
            _instance = host.AddComponent<VoiceBlipPlayer>();
        }

        return _instance;
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }

        foreach (AudioClip[] set in _clips.Values)
        {
            foreach (AudioClip clip in set)
            {
                if (clip != null)
                {
                    Destroy(clip);
                }
            }
        }

        _clips.Clear();
    }

    public void PlayVoice(VoiceProfile voice, int variant)
    {
        if (voice == null)
        {
            throw new ArgumentNullException(nameof(voice));
        }

        if (_source == null)
        {
            return;
        }

        IAudioSettings settings = AudioManager.GetOrCreate();

        if (settings.Muted)
        {
            return;
        }

        int index = ((variant % VoiceDesigner.VariantCount) + VoiceDesigner.VariantCount) % VoiceDesigner.VariantCount;

        if (!_clips.TryGetValue(voice, out AudioClip[] set))
        {
            set = new AudioClip[VoiceDesigner.VariantCount];
            _clips[voice] = set;
        }

        if (set[index] == null)
        {
            float[] samples = VoiceDesigner.Render(voice, index);
            AudioClip clip = AudioClip.Create("Voice_" + index, samples.Length, 1, ToneSynth.SampleRate, false);
            clip.SetData(samples, 0);
            set[index] = clip;
        }

        _source.PlayOneShot(set[index], settings.SfxVolume * LoudnessScale);
    }
}