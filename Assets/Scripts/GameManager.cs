using UnityEngine;
using UnityEngine.SceneManagement;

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
    public void SetSound(bool on)
    {
        SoundEnabled = on;
        Save();
        if (SoundSynth.Instance != null) SoundSynth.Instance.RefreshState();
    }

    public void StartRace()
    {
        SessionCoins = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void ReturnToMenu()
    {
        Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
