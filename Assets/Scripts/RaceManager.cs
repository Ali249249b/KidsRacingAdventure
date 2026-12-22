using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RaceManager : MonoBehaviour
{
    public VehicleController player;
    public AIVehicle[] aiRacers;
    public int totalCheckpoints = 5;

    public Text timerText;
    public Text positionText;
    public Text coinText;
    public Text speedText;
    public Text countdownText;
    public GameObject resultPanel;
    public Text resultText;
    public GameObject pausePanel;

    public float raceDuration = 90f;
    float timeRemaining;
    bool raceActive;
    bool raceFinished;
    int checkpointsPassed;
    bool paused;

    void Start()
    {
        var mode = GameManager.Instance != null ? GameManager.Instance.SelectedMode : GameMode.CarRace;
        switch (mode)
        {
            case GameMode.TimeChallenge:
                raceDuration = 30f;
                break;
            case GameMode.FreeDrive:
            case GameMode.CoinCollection:
                raceDuration = 99999f;
                break;
            default:
                raceDuration = 90f;
                break;
        }
        timeRemaining = raceDuration;

        if (aiRacers == null || aiRacers.Length == 0)
            aiRacers = FindObjectsOfType<AIVehicle>();

        if (resultPanel != null) resultPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        raceActive = false;
        Time.timeScale = 1f;

        for (int i = 3; i >= 1; i--)
        {
            if (countdownText != null)
            {
                countdownText.gameObject.SetActive(true);
                countdownText.text = i.ToString();
            }
            yield return new WaitForSecondsRealtime(0.75f);
        }

        if (countdownText != null)
        {
            countdownText.text = "GO!";
            yield return new WaitForSecondsRealtime(0.55f);
            countdownText.gameObject.SetActive(false);
        }
        raceActive = true;
    }

    void Update()
    {
        if (paused) return;
        if (!raceActive && !raceFinished) return;

        if (raceActive)
        {
            timeRemaining -= Time.deltaTime;

            if (timerText != null)
            {
                if (timeRemaining > 9000f) timerText.text = "FREE";
                else timerText.text = string.Format("{0:00}:{1:00}",
                    Mathf.FloorToInt(timeRemaining / 60f),
                    Mathf.FloorToInt(timeRemaining % 60f));
            }

            if (coinText != null && GameManager.Instance != null)
                coinText.text = "Coins: " + GameManager.Instance.SessionCoins;

            if (speedText != null && player != null)
                speedText.text = Mathf.RoundToInt(player.CurrentSpeedKmh) + " km/h";

            UpdateRank();

            var mode = GameManager.Instance != null ? GameManager.Instance.SelectedMode : GameMode.CarRace;
            if (timeRemaining <= 0f && (mode == GameMode.TimeChallenge || mode == GameMode.CarRace || mode == GameMode.BikeRace))
                EndRace();
        }
    }

    void UpdateRank()
    {
        if (player == null) return;
        int pos = 1;
        foreach (var ai in aiRacers)
        {
            if (ai != null && ai.transform.position.z > player.transform.position.z)
                pos++;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerPosition = pos;
            GameManager.Instance.TotalRacers = aiRacers.Length + 1;
        }

        if (positionText != null)
            positionText.text = "Pos: " + pos + "/" + (aiRacers.Length + 1);
    }

    public void PassCheckpoint()
    {
        checkpointsPassed++;
        if (checkpointsPassed >= totalCheckpoints)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.SelectedMode : GameMode.CarRace;
            if (mode == GameMode.CarRace || mode == GameMode.BikeRace || mode == GameMode.TimeChallenge)
                EndRace();
        }
    }

    public void OnFinishLineCrossed()
    {
        if (raceFinished) return;
        EndRace();
    }

    void EndRace()
    {
        raceActive = false;
        raceFinished = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RaceTime = Mathf.Max(0.1f, raceDuration - timeRemaining);
            if (GameManager.Instance.SelectedMode == GameMode.CoinCollection ||
                GameManager.Instance.SelectedMode == GameMode.FreeDrive)
            {
                GameManager.Instance.RaceTime = 0f;
            }
        }

        if (resultPanel != null) resultPanel.SetActive(true);

        string msg = "";
        var mode = GameManager.Instance != null ? GameManager.Instance.SelectedMode : GameMode.CarRace;

        if (mode == GameMode.CarRace || mode == GameMode.BikeRace)
        {
            int pos = GameManager.Instance != null ? GameManager.Instance.PlayerPosition : 1;
            msg = (pos == 1 ? "YOU WIN!\n" : "Position: " + pos + "\n");
            msg += "Coins: " + (GameManager.Instance != null ? GameManager.Instance.SessionCoins : 0);
            if (pos == 1 && SoundSynth.Instance != null)
                SoundSynth.Instance.PlayVictory();
        }
        else if (mode == GameMode.TimeChallenge)
        {
            msg = "TIME'S UP!\nCoins: " + (GameManager.Instance != null ? GameManager.Instance.SessionCoins : 0);
        }
        else
        {
            msg = "GREAT DRIVING!\nCoins: " + (GameManager.Instance != null ? GameManager.Instance.SessionCoins : 0);
        }

        if (resultText != null)
            resultText.text = msg;

        if (GameManager.Instance != null)
            GameManager.Instance.Save();
    }

    public void TogglePause()
    {
        if (raceFinished) return;
        paused = !paused;
        if (pausePanel != null) pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null) GameManager.Instance.Save();
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
}
