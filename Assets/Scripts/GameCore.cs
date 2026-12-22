using System.Collections.Generic;
using UnityEngine;

public enum GameMode
{
    CarRace = 0,
    BikeRace = 1,
    FreeDrive = 2,
    TimeChallenge = 3,
    CoinCollection = 4
}

[System.Serializable]
public class VehicleInfo
{
    public string id;
    public string displayName;
    public bool isBike;
    public int unlockCost;
    public float maxSpeed;
    public float acceleration;
    public float handling;
    public Color bodyColor;
    public Color accentColor;
    public float scale = 1f;
    public float wheelSize = 1f;
    public bool isMonster;
    public bool isPolice;
}

public static class VehicleCatalog
{
    public static List<VehicleInfo> GetAll()
    {
        return new List<VehicleInfo>
        {
            // CARS
            new VehicleInfo { id="RedCar", displayName="Red Sports Car", isBike=false, unlockCost=0, maxSpeed=32f, acceleration=18f, handling=1.0f, bodyColor=new Color(0.95f,0.15f,0.15f), accentColor=Color.white },
            new VehicleInfo { id="BlueCar", displayName="Blue Racing Car", isBike=false, unlockCost=100, maxSpeed=34f, acceleration=19f, handling=1.05f, bodyColor=new Color(0.15f,0.45f,0.95f), accentColor=Color.yellow },
            new VehicleInfo { id="YellowCar", displayName="Yellow Supercar", isBike=false, unlockCost=200, maxSpeed=37f, acceleration=21f, handling=1.1f, bodyColor=new Color(1.0f,0.82f,0.1f), accentColor=new Color(0.1f,0.1f,0.1f) },
            new VehicleInfo { id="GreenMonster", displayName="Green Monster Car", isBike=false, unlockCost=350, maxSpeed=30f, acceleration=17f, handling=0.9f, bodyColor=new Color(0.2f,0.78f,0.25f), accentColor=new Color(0.15f,0.15f,0.15f), scale=1.25f, wheelSize=1.55f, isMonster=true },
            new VehicleInfo { id="PoliceCar", displayName="Police Cartoon Car", isBike=false, unlockCost=300, maxSpeed=35f, acceleration=20f, handling=1.05f, bodyColor=new Color(0.92f,0.95f,1f), accentColor=new Color(0.15f,0.35f,0.85f), isPolice=true },

            // BIKES
            new VehicleInfo { id="RedBike", displayName="Red Sports Bike", isBike=true, unlockCost=0, maxSpeed=33f, acceleration=20f, handling=1.2f, bodyColor=new Color(0.95f,0.12f,0.12f), accentColor=Color.white, scale=0.9f, wheelSize=1.05f },
            new VehicleInfo { id="BlueBike", displayName="Blue Racing Bike", isBike=true, unlockCost=150, maxSpeed=35f, acceleration=21f, handling=1.25f, bodyColor=new Color(0.1f,0.5f,0.98f), accentColor=Color.white, scale=0.9f, wheelSize=1.05f },
            new VehicleInfo { id="YellowBike", displayName="Yellow Motorcycle", isBike=true, unlockCost=250, maxSpeed=36f, acceleration=22f, handling=1.2f, bodyColor=new Color(1.0f,0.8f,0.08f), accentColor=new Color(0.2f,0.2f,0.2f), scale=0.92f, wheelSize=1.1f },
            new VehicleInfo { id="DirtBike", displayName="Cartoon Dirt Bike", isBike=true, unlockCost=400, maxSpeed=34f, acceleration=20f, handling=1.15f, bodyColor=new Color(1.0f,0.45f,0.1f), accentColor=new Color(0.2f,0.2f,0.2f), scale=0.95f, wheelSize=1.25f }
        };
    }

    public static VehicleInfo Get(string id)
    {
        foreach (var v in GetAll())
            if (v.id == id) return v;
        return GetAll()[0];
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int TotalCoins { get; private set; }
    public string SelectedVehicle { get; private set; } = "RedCar";
    public GameMode SelectedMode { get; private set; } = GameMode.CarRace;
    public int SelectedLevel { get; private set; } = 0;
    public bool SoundEnabled { get; private set; } = true;

    public int SessionCoins { get; set; }
    public float RaceTime { get; set; }
    public int PlayerPosition { get; set; } = 1;
    public int TotalRacers { get; set; } = 4;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Load()
    {
        TotalCoins = PlayerPrefs.GetInt("KR_Coins", 0);
        SelectedVehicle = PlayerPrefs.GetString("KR_Vehicle", "RedCar");
        SelectedLevel = PlayerPrefs.GetInt("KR_Level", 0);
        SoundEnabled = PlayerPrefs.GetInt("KR_Sound", 1) == 1;
        SelectedMode = (GameMode)PlayerPrefs.GetInt("KR_Mode", 0);
    }

    public void Save()
    {
        PlayerPrefs.SetInt("KR_Coins", TotalCoins);
        PlayerPrefs.SetString("KR_Vehicle", SelectedVehicle);
        PlayerPrefs.SetInt("KR_Level", SelectedLevel);
        PlayerPrefs.SetInt("KR_Sound", SoundEnabled ? 1 : 0);
        PlayerPrefs.SetInt("KR_Mode", (int)SelectedMode);
        PlayerPrefs.Save();
    }

    public void AddCoins(int amount)
    {
        TotalCoins += amount;
        SessionCoins += amount;
        Save();
    }

    public bool IsVehicleUnlocked(string id)
    {
        var info = VehicleCatalog.Get(id);
        if (info.unlockCost <= 0) return true;
        return PlayerPrefs.GetInt("KR_Unlock_" + id, 0) == 1;
    }

    public bool TryUnlockVehicle(string id)
    {
        if (IsVehicleUnlocked(id)) return true;
        var info = VehicleCatalog.Get(id);
        if (TotalCoins < info.unlockCost) return false;
        TotalCoins -= info.unlockCost;
        PlayerPrefs.SetInt("KR_Unlock_" + id, 1);
        Save();
        return true;
    }

    public void SetSelectedMode(GameMode m) { SelectedMode = m; Save(); }
    public void SetSelectedLevel(int l) { SelectedLevel = Mathf.Clamp(l, 0, 4); Save(); }
    public void SetSelectedVehicle(string v) { SelectedVehicle = v; Save(); }
    public void SetSound(bool on) { SoundEnabled = on; Save(); if (SoundSynth.Instance) SoundSynth.Instance.RefreshState(); }
}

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
            float env = (1f - p);
            data[i] = Mathf.Sin(phase) * env * vol;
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
