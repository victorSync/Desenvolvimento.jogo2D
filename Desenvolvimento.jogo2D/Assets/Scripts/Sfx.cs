using UnityEngine;

/// <summary>
/// Efeitos sonoros e trilha gerados por sintese em tempo de execucao.
/// Nenhum arquivo de audio externo e necessario.
/// </summary>
public static class Sfx
{
    public static AudioClip Jump;
    public static AudioClip Coin;
    public static AudioClip Hurt;
    public static AudioClip Stomp;
    public static AudioClip Win;
    public static AudioClip Lose;
    public static AudioClip Music;

    const int SR = 22050;
    static bool built;
    static AudioSource src;

    public static void EnsureBuilt()
    {
        if (built) return;
        built = true;

        Jump = Tone("jump", 0.16f, delegate (float t)
        {
            float f = Mathf.Lerp(300f, 720f, t / 0.16f);
            return Mathf.Sin(2f * Mathf.PI * f * t) * Soft(0.16f, t) * 0.55f;
        });

        Coin = Tone("coin", 0.20f, delegate (float t)
        {
            float f = t < 0.07f ? 1046f : 1568f;
            return (Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * f * t)) * Soft(0.2f, t) * 0.4f;
        });

        Hurt = Tone("hurt", 0.32f, delegate (float t)
        {
            float f = Mathf.Lerp(420f, 90f, t / 0.32f);
            return Mathf.Sin(2f * Mathf.PI * f * t) * Soft(0.32f, t) * 0.6f;
        });

        Stomp = Tone("stomp", 0.16f, delegate (float t)
        {
            float f = Mathf.Lerp(220f, 70f, t / 0.16f);
            return Mathf.Sin(2f * Mathf.PI * f * t) * Soft(0.16f, t) * 0.7f;
        });

        Win = Tone("win", 0.75f, delegate (float t)
        {
            float[] notes = new float[] { 523f, 659f, 784f, 1046f };
            int idx = Mathf.Clamp(Mathf.FloorToInt(t / 0.18f), 0, notes.Length - 1);
            float local = t - idx * 0.18f;
            return Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * Soft(0.22f, local) * 0.4f;
        });

        Lose = Tone("lose", 0.9f, delegate (float t)
        {
            float[] notes = new float[] { 392f, 330f, 262f };
            int idx = Mathf.Clamp(Mathf.FloorToInt(t / 0.28f), 0, notes.Length - 1);
            float local = t - idx * 0.28f;
            return Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * Soft(0.34f, local) * 0.45f;
        });

        Music = BuildMusic();
    }

    static float Soft(float dur, float t)
    {
        float k = Mathf.Clamp01(1f - t / dur);
        return k * k;
    }

    static AudioClip Tone(string name, float dur, System.Func<float, float> gen)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(dur * SR));
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SR;
            data[i] = Mathf.Clamp(gen(t), -1f, 1f);
        }
        var clip = AudioClip.Create(name, n, 1, SR, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip BuildMusic()
    {
        float beat = 60f / 112f;
        int steps = 32;
        float dur = beat * steps + 1.2f;
        int n = Mathf.RoundToInt(dur * SR);
        var data = new float[n];

        int[] melody = new int[] { 0, 4, 7, 12, 7, 4, 0, 4, 5, 9, 12, 16, 12, 9, 5, 9, 7, 11, 14, 19, 14, 11, 7, 11, 0, 4, 7, 12, 7, 4, 2, 0 };
        int[] bass = new int[] { 0, 0, 0, 0, -5, -5, -5, -5, -7, -7, -7, -7, 5, 5, 5, 5 };
        float root = 130.81f;

        for (int s = 0; s < steps; s++)
        {
            float start = s * beat;
            int i0 = Mathf.RoundToInt(start * SR);
            float mf = root * Mathf.Pow(2f, (12 + melody[s % melody.Length]) / 12f);
            float bf = root * Mathf.Pow(2f, bass[s % bass.Length] / 12f) * 0.5f;

            int len = Mathf.RoundToInt(beat * 1.1f * SR);
            for (int i = 0; i < len && i0 + i < n; i++)
            {
                float t = i / (float)SR;
                float env = Mathf.Exp(-4.2f * t);
                float v = Mathf.Sin(2f * Mathf.PI * mf * t) * 0.16f
                        + Mathf.Sin(4f * Mathf.PI * mf * t) * 0.035f;
                data[i0 + i] += v * env;
            }

            int blen = Mathf.RoundToInt(beat * 1.05f * SR);
            for (int i = 0; i < blen && i0 + i < n; i++)
            {
                float t = i / (float)SR;
                data[i0 + i] += Mathf.Sin(2f * Mathf.PI * bf * t) * 0.13f * Mathf.Exp(-2.4f * t);
            }
        }

        for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(data[i] * 1.1f, -0.9f, 0.9f);

        var clip = AudioClip.Create("trilha", n, 1, SR, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (src == null)
        {
            var go = new GameObject("Audio");
            src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.volume = 0.9f;
        }
        src.PlayOneShot(clip, Mathf.Clamp01(volume));
    }
}
