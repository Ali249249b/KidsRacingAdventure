using UnityEngine;

public class SoundSynth : MonoBehaviour
{
    public static SoundSynth Instance;
    AudioSource sfxSource;
    AudioSource engineSource;
    AudioSource musicSource;
    AudioClip coinClip, crashClip, boostClip, jumpClip, victoryClip, clickClip, engineClip, musicClip;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildSourcesAndClips();
        }
        else Destroy(gameObject);
    }

    void Start()
    {
        RefreshState();
        if (musicSource != null && musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.Play();
        }
        if (engineSource != null && engineClip != null)
        {
            engineSource.clip = engineClip;
            engineSource.loop = true;
            engineSource.Play();
        }
    }

    void BuildSourcesAndClips()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        engineSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();

        coinClip = CreateToneSequence(new float[] { 988f, 1319f }, 0.08f, 0.35f);
        crashClip = CreateNoiseBurst(0.22f, 0.4f);
        boostClip = CreateSweep(220f, 880f, 0.35f, 0.35f);
        jumpClip = CreateSweep(300f, 650f, 0.18f, 0.3f);
        victoryClip = CreateToneSequence(new float[] { 523f, 659f, 784f, 1047f }, 0.14f, 0.4f);
        clickClip = CreateToneSequence(new float[] { 660f }, 0.05f, 0.25f);
        engineClip = CreateEngineLoop();
        musicClip = CreateHappyMusicLoop();
    }

    AudioClip CreateToneSequence(float[] freqs, float noteDur, float vol)
    {
        int sampleRate = 22050;
        int totalSamples = Mathf.CeilToInt(freqs.Length * noteDur * sampleRate);
        float[] data = new float[totalSamples];
        int perNote = Mathf.CeilToInt(noteDur * sampleRate);

        for (int i = 0; i < totalSamples; i++)
        {
            int noteIdx = Mathf.Min(i / perNote, freqs.Length - 1);
            float t = (i % perNote) / (float)sampleRate;
            float env = Mathf.Sin(Mathf.Clamp01(t / noteDur) * Mathf.PI);
            data[i] = Mathf.Sin(2f * Mathf.PI * freqs[noteIdx] * t) * env * vol;
        }
        var clip = AudioClip.Create("Seq", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateSweep(float f0, float f1, float dur, float vol)
    {
        int sampleRate = 22050;
        int samples = Mathf.CeilToInt(dur * sampleRate);
        float[] data = new float[samples];
        float phase = 0f;
        for (int i = 0; i < samples; i++)
        {
            float p = i / (float)samples;
            float f = Mathf.Lerp(f0, f1, p);
            phase += 2f * Mathf.PI * f / sampleRate;
            data[i] = Mathf.Sin(phase) * (1f - p) * vol;
        }
        var clip = AudioClip.Create("Sweep", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateNoiseBurst(float dur, float vol)
    {
        int sampleRate = 22050;
        int samples = Mathf.CeilToInt(dur * sampleRate);
        float[] data = new float[samples];
        float prev = 0f;
        for (int i = 0; i < samples; i++)
        {
            float p = i / (float)samples;
            float raw = Random.Range(-1f, 1f);
            prev = Mathf.Lerp(prev, raw, 0.3f);
            data[i] = prev * (1f - p) * vol;
        }
        var clip = AudioClip.Create("Noise", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateEngineLoop()
    {
        int sampleRate = 22050;
        float dur = 0.5f;
        int samples = Mathf.CeilToInt(dur * sampleRate);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float s = Mathf.Sin(2f * Mathf.PI * 75f * t) * 0.5f
                    + Mathf.Sin(2f * Mathf.PI * 150f * t) * 0.25f
                    + Mathf.Sin(2f * Mathf.PI * 225f * t) * 0.12f;
            data[i] = s * 0.25f;
        }
        var clip = AudioClip.Create("Engine", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateHappyMusicLoop()
    {
        int sampleRate = 22050;
        float[] melody = new float[]
        {
            523.25f, 659.25f, 783.99f, 659.25f,
            587.33f, 698.46f, 880.00f, 698.46f,
            659.25f, 783.99f, 987.77f, 783.99f,
            587.33f, 659.25f, 523.25f, 392.00f
        };
        float stepDur = 0.24f;
        int perStep = Mathf.CeilToInt(stepDur * sampleRate);
        int total = perStep * melody.Length;
        float[] data = new float[total];
        for (int i = 0; i < total; i++)
        {
            int idx = i / perStep;
            float t = (i % perStep) / (float)sampleRate;
            float baseFreq = melody[idx];
            float env = Mathf.Sin(Mathf.Clamp01(t / stepDur) * Mathf.PI);
            float lead = Mathf.Sin(2f * Mathf.PI * baseFreq * t) * 0.16f;
            float harmony = Mathf.Sin(2f * Mathf.PI * (baseFreq * 0.5f) * t) * 0.08f;
            data[i] = (lead + harmony) * env;
        }
        var clip = AudioClip.Create("Music", total, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void RefreshState()
    {
        bool on = GameManager.Instance == null || GameManager.Instance.SoundEnabled;
        if (sfxSource) sfxSource.volume = on ? 0.8f : 0f;
        if (engineSource) engineSource.volume = on ? 0.22f : 0f;
        if (musicSource) musicSource.volume = on ? 0.35f : 0f;
    }

    public void PlayCoin() => Play(coinClip);
    public void PlayCrash() => Play(crashClip);
    public void PlayBoost() => Play(boostClip);
    public void PlayJump() => Play(jumpClip);
    public void PlayVictory() => Play(victoryClip);
    public void PlayClick() => Play(clickClip);

    void Play(AudioClip clip)
    {
        if (clip != null && sfxSource != null && (GameManager.Instance == null || GameManager.Instance.SoundEnabled))
            sfxSource.PlayOneShot(clip);
    }

    public void SetEnginePitch(float speed01)
    {
        if (engineSource != null)
            engineSource.pitch = Mathf.Lerp(0.65f, 1.9f, Mathf.Clamp01(speed01));
    }
}
