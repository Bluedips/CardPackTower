using System;
using UnityEngine;

internal sealed class TowerAudio : MonoBehaviour
{
    public enum Cue { Tear, Deal, Turn, Common, Rare, Epic, Legendary, Strike, Counter, Guard, Heal, Coin, Clear, Defeat }
    private const int SampleRate = 22050;
    private const string MuteKey = "CardPackTower.SoundMuted";
    private readonly AudioClip[] clips = new AudioClip[(int)Cue.Defeat + 1];
    private AudioSource effects;
    private AudioSource music;
    private AudioClip musicClip;
    public bool Muted { get; private set; }

    private void Awake()
    {
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.volume = 0.40f;
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = 0.22f;
        Muted = PlayerPrefs.GetInt(MuteKey) != 0;
        effects.mute = music.mute = Muted;

        clips[(int)Cue.Tear] = Clip("Foil tear", 0.26f, (t, n) =>
            (Noise(n) * 0.57f + Noise(n / 3) * 0.25f) * Fade(t, 0.26f, 0.019f) *
            (0.48f + 0.52f * Math.Abs(Tone(21, t))));
        clips[(int)Cue.Deal] = Clip("Card on cloth", 0.082f, (t, n) =>
            (Noise(n) * 0.28f + Tone(122, t) * 0.56f) * MathF.Exp(-t * 43));
        clips[(int)Cue.Turn] = Clip("Card turn", 0.115f, (t, n) =>
            (Noise(n) - Noise(n / 2)) * 0.28f * Fade(t, 0.115f, 0.035f));
        clips[(int)Cue.Common] = Chime("Common", 0.22f, 64);
        clips[(int)Cue.Rare] = Chime("Rare", 0.39f, 69, 76);
        clips[(int)Cue.Epic] = Chime("Epic", 0.60f, 65, 72, 77);
        clips[(int)Cue.Legendary] = Chime("Legendary", 0.94f, 60, 67, 72, 76, 79, 84);
        clips[(int)Cue.Strike] = Impact("Strike", 0.16f, 143, 0.42f);
        clips[(int)Cue.Counter] = Impact("Counter", 0.18f, 87, 0.37f);
        clips[(int)Cue.Guard] = Clip("Shield", 0.18f, (t, n) =>
            (Tone(530, t) * 0.46f + Tone(806, t) * 0.25f + Noise(n) * 0.08f) * MathF.Exp(-t * 21));
        clips[(int)Cue.Heal] = Chime("Recovery", 0.37f, 62, 69);
        clips[(int)Cue.Coin] = Chime("Coin", 0.28f, 82, 88);
        clips[(int)Cue.Clear] = Chime("Floor cleared", 0.62f, 60, 64, 67, 72);
        clips[(int)Cue.Defeat] = Chime("Defeat", 0.67f, 64, 60, 55);
        musicClip = CreateMusic();
        music.clip = musicClip;
        music.Play();
    }

    public void Play(Cue cue)
    {
        if (!Muted)
            effects.PlayOneShot(clips[(int)cue]);
    }

    public void PlayRarity(TowerCards.Rarity rarity) => Play((Cue)((int)Cue.Common + (int)rarity));

    public void Toggle()
    {
        Muted = !Muted;
        effects.mute = music.mute = Muted;
        PlayerPrefs.SetInt(MuteKey, Muted ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (music != null)
            music.Stop();
        if (effects != null)
            effects.Stop();
        Destroy(musicClip);
        foreach (AudioClip clip in clips)
            Destroy(clip);
    }

    private static AudioClip CreateMusic()
    {
        const float bar = 3.6f;
        const float length = bar * 4;
        int[,] notes = { { 50, 57, 62, 65 }, { 46, 53, 57, 62 }, { 48, 55, 60, 64 }, { 45, 52, 57, 60 } };
        return Clip("Tower hearth", length, (time, _) =>
        {
            int chord = (int)(time / bar);
            float local = time - chord * bar;
            float value = 0.13f * Tone(Pitch(notes[chord, 0] - 12), local) * Fade(local, bar, 0.38f);
            for (int step = 0; step < 8; step++)
            {
                float age = local - step * 0.45f;
                if (age < 0)
                    break;
                value += Pluck(notes[chord, step < 4 ? step : 7 - step], age, 0.26f);
            }
            return value * Fade(time, length, 0.16f);
        });
    }

    private static AudioClip Impact(string name, float duration, float tone, float grit) =>
        Clip(name, duration, (t, n) => (Tone(tone, t) * 0.60f + grit * Noise(n / 2)) *
            Mathf.Min(1, t * 360) * MathF.Exp(-t * 25));

    private static AudioClip Chime(string name, float duration, params int[] notes) =>
        Clip(name, duration, (t, _) =>
        {
            float value = 0;
            for (int i = 0; i < notes.Length; i++)
            {
                float age = t - i * 0.075f;
                if (age < 0)
                    break;
                value += Pluck(notes[i], age, 0.53f / MathF.Sqrt(notes.Length));
            }
            return value * Mathf.Clamp01((duration - t) * 22);
        });

    private static float Pluck(int note, float time, float gain)
    {
        float pitch = Pitch(note);
        return gain * (Tone(pitch, time) + Tone(pitch * 2, time) * 0.24f) *
            Mathf.Min(1, time * 180) * MathF.Exp(-time * 6);
    }

    private static float Pitch(int midi) => 440 * MathF.Pow(2, (midi - 69) / 12f);
    private static float Tone(float pitch, float time) => MathF.Sin(2 * MathF.PI * pitch * time);
    private static float Fade(float t, float duration, float attack) =>
        Mathf.Clamp01(t / attack) * Mathf.Clamp01((duration - t) / attack);

    private static float Noise(int sample)
    {
        uint hash = unchecked((uint)sample * 747796405u + 2891336453u);
        hash = unchecked((hash ^ (hash >> 16)) * 2246822519u);
        return (hash & 0xffff) / 32767.5f - 1;
    }

    private static AudioClip Clip(string name, float seconds, Func<float, int, float> signal)
    {
        var samples = new float[(int)(seconds * SampleRate)];
        for (int i = 0; i < samples.Length; i++)
            samples[i] = Mathf.Clamp(signal((float)i / SampleRate, i), -1, 1);
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
