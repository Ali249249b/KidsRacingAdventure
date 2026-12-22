using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Text coinText;
    public Text modeText;
    public Text levelText;
    public Text vehicleText;

    public GameObject settingsPanel;
    public GameObject vehiclePanel;
    public GameObject modePanel;
    public GameObject levelPanel;

    public Toggle soundToggle;
    public Text vehicleInfo;

    void Start()
    {
        if (soundToggle != null)
        {
            soundToggle.isOn = GameManager.Instance != null && GameManager.Instance.SoundEnabled;
            soundToggle.onValueChanged.AddListener(v =>
            {
                if (GameManager.Instance != null) GameManager.Instance.SetSound(v);
                if (SoundSynth.Instance != null) SoundSynth.Instance.RefreshState();
            });
        }
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (GameManager.Instance == null) return;
        if (coinText != null) coinText.text = "Coins: " + GameManager.Instance.TotalCoins;
        if (modeText != null) modeText.text = "Mode: " + FormatMode(GameManager.Instance.SelectedMode);
        if (levelText != null) levelText.text = "Level " + (GameManager.Instance.SelectedLevel + 1) + ": " + GetLevelName(GameManager.Instance.SelectedLevel);
        VehicleInfo vi = VehicleCatalog.Get(GameManager.Instance.SelectedVehicle);
        if (vehicleText != null) vehicleText.text = "Vehicle: " + vi.displayName;
    }

    public static string FormatMode(GameMode m)
    {
        switch (m)
        {
            case GameMode.CarRace: return "Car Racing";
            case GameMode.BikeRace: return "Bike Racing";
            case GameMode.FreeDrive: return "Free Driving";
            case GameMode.TimeChallenge: return "Time Challenge";
            case GameMode.CoinCollection: return "Coin Collection";
        }
        return "Car Racing";
    }

    public static string GetLevelName(int idx)
    {
        switch (idx)
        {
            case 0: return "Green Valley";
            case 1: return "Beach Racing";
            case 2: return "Modern City";
            case 3: return "Desert Adventure";
            case 4: return "Snow Mountain";
        }
        return "Green Valley";
    }

    public void OnPlay()
    {
        if (SoundSynth.Instance != null) SoundSynth.Instance.PlayClick();
        if (GameManager.Instance != null) GameManager.Instance.StartRace();
    }

    public void OnQuit()
    {
        Application.Quit();
    }

    public void SelectMode(int i)
    {
        if (SoundSynth.Instance != null) SoundSynth.Instance.PlayClick();
        if (GameManager.Instance != null) GameManager.Instance.SetSelectedMode((GameMode)i);
        RefreshUI();
        CloseAllPanels();
    }

    public void SelectLevel(int i)
    {
        if (SoundSynth.Instance != null) SoundSynth.Instance.PlayClick();
        if (GameManager.Instance != null) GameManager.Instance.SetSelectedLevel(i);
        RefreshUI();
        CloseAllPanels();
    }

    public void SelectVehicle(string id)
    {
        if (GameManager.Instance == null) return;
        if (SoundSynth.Instance != null) SoundSynth.Instance.PlayClick();

        if (!GameManager.Instance.IsVehicleUnlocked(id))
        {
            if (!GameManager.Instance.TryUnlockVehicle(id))
            {
                VehicleInfo info = VehicleCatalog.Get(id);
                if (vehicleInfo != null)
                    vehicleInfo.text = "Need " + info.unlockCost + " coins to unlock " + info.displayName;
                return;
            }
        }

        GameManager.Instance.SetSelectedVehicle(id);
        VehicleInfo chosen = VehicleCatalog.Get(id);
        if (vehicleInfo != null)
            vehicleInfo.text = "Selected: " + chosen.displayName;
        RefreshUI();
    }

    public void OpenSettings() => OpenPanel(settingsPanel);
    public void OpenVehiclePanel() => OpenPanel(vehiclePanel);
    public void OpenModePanel() => OpenPanel(modePanel);
    public void OpenLevelPanel() => OpenPanel(levelPanel);

    void OpenPanel(GameObject p)
    {
        if (SoundSynth.Instance != null) SoundSynth.Instance.PlayClick();
        CloseAllPanels();
        if (p != null) p.SetActive(true);
    }

    public void CloseAllPanels()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (vehiclePanel != null) vehiclePanel.SetActive(false);
        if (modePanel != null) modePanel.SetActive(false);
        if (levelPanel != null) levelPanel.SetActive(false);
    }
}
