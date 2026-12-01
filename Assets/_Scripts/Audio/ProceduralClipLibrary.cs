using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ProceduralClipLibrary : IDisposable
{
    private readonly Dictionary<SoundId, AudioClip> _sounds = new Dictionary<SoundId, AudioClip>();
    private readonly Dictionary<MusicId, AudioClip> _music = new Dictionary<MusicId, AudioClip>();

    public AudioClip Get(SoundId id)
    {
        if (_sounds.TryGetValue(id, out AudioClip cached) && cached != null)
        {
            return cached;
        }

        AudioClip clip = Build("Sfx_" + id, SoundDesigner.Render(id));
        _sounds[id] = clip;
        return clip;
    }

    public AudioClip GetMusic(MusicId id)
    {
        if (_music.TryGetValue(id, out AudioClip cached) && cached != null)
        {
            return cached;
        }

        AudioClip clip = Build("Music_" + id, SoundDesigner.RenderMusic(id));
        _music[id] = clip;
        return clip;
    }

    public void Dispose()
    {
        foreach (AudioClip clip in _sounds.Values)
        {
            Release(clip);
        }

        foreach (AudioClip clip in _music.Values)
        {
            Release(clip);
        }

        _sounds.Clear();
        _music.Clear();
    }

    private static AudioClip Build(string name, float[] samples)
    {
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, ToneSynth.SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static void Release(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            UnityEngine.Object.Destroy(clip);
        }
        else
        {
            UnityEngine.Object.DestroyImmediate(clip);
        }
    }
}