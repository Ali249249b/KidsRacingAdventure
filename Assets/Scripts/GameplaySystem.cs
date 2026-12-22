using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 140f;
    public float bobSpeed = 2.5f;
    public float bobHeight = 0.25f;
    public int value = 1;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    void OnTriggerEnter(Collider other)
    {
        var v = other.GetComponentInParent<VehicleController>();
        if (v != null && v.isPlayer)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddCoins(value);
            if (SoundSynth.Instance != null)
                SoundSynth.Instance.PlayCoin();
            Destroy(gameObject);
        }
    }
}

public class Obstacle : MonoBehaviour
{
    public float bounceForce = 350f;

    void OnCollisionEnter(Collision c)
    {
        var v = c.collider.GetComponentInParent<VehicleController>();
        if (v == null) return;
        var rb = v.GetComponent<Rigidbody>();
        if (rb == null) return;

        Vector3 dir = (c.transform.position - transform.position).normalized;
        dir.y = 0.45f;
        rb.AddForce(dir * bounceForce, ForceMode.Impulse);

        if (SoundSynth.Instance != null)
            SoundSynth.Instance.PlayCrash();
    }
}

public class Checkpoint : MonoBehaviour
{
    public RaceManager raceManager;
    bool passed;

    void OnTriggerEnter(Collider other)
    {
        if (passed) return;
        var v = other.GetComponentInParent<VehicleController>();
        if (v != null && v.isPlayer)
        {
            passed = true;
            if (raceManager == null) raceManager = FindObjectOfType<RaceManager>();
            if (raceManager != null) raceManager.PassCheckpoint();
        }
    }
}

public class FinishLine : MonoBehaviour
{
    public RaceManager raceManager;
    bool crossed;

    void OnTriggerEnter(Collider other)
    {
        if (crossed) return;
        var v = other.GetComponentInParent<VehicleController>();
        if (v != null && v.isPlayer)
        {
            crossed = true;
            if (raceManager == null) raceManager = FindObjectOfType<RaceManager>();
            if (raceManager != null) raceManager.OnFinishLineCrossed();
        }
    }
}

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
                else timerText.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(timeRemaining / 60f), Mathf.FloorToInt(timeRemaining % 60f));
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

public class LevelManager : MonoBehaviour
{
    public GameObject[] environmentRoots;
    public Transform[] playerSpawns;
    public GameObject[] aiPrefabs;
    public Transform[] aiWaypoints;
    public RaceManager raceManager;

    void Start()
    {
        int level = 0;
        if (GameManager.Instance != null)
            level = Mathf.Clamp(GameManager.Instance.SelectedLevel, 0, 4);

        if (environmentRoots != null)
        {
            for (int i = 0; i < environmentRoots.Length; i++)
                if (environmentRoots[i] != null)
                    environmentRoots[i].SetActive(i == level);
        }

        Transform spawn = (playerSpawns != null && playerSpawns.Length > level) ? playerSpawns[level] : null;
        if (spawn == null)
        {
            var g = new GameObject("FallbackSpawn");
            g.transform.position = new Vector3(0, 1f, 0);
            spawn = g.transform;
        }

        string vehicleId = GameManager.Instance != null ? GameManager.Instance.SelectedVehicle : "RedCar";
        VehicleInfo info = VehicleCatalog.Get(vehicleId);

        GameObject playerObj = ProceduralVehicleBuilder.BuildVehicle(info, spawn.position, spawn.rotation, true);
        playerObj.tag = "PlayerVehicle";

        var vc = playerObj.GetComponent<VehicleController>();
        if (vc != null)
        {
            vc.isPlayer = true;
            if (raceManager != null) raceManager.player = vc;
        }

        var cam = Camera.main;
        if (cam != null)
        {
            var cc = cam.GetComponent<CameraController>();
            if (cc != null) cc.target = playerObj.transform;
        }

        var mode = GameManager.Instance != null ? GameManager.Instance.SelectedMode : GameMode.CarRace;
        if (mode == GameMode.CarRace || mode == GameMode.BikeRace || mode == GameMode.TimeChallenge)
        {
            int aiCount = 3;
            for (int i = 0; i < aiCount; i++)
            {
                Vector3 offset = spawn.position - spawn.forward * (9f + i * 7f) + spawn.right * ((i % 2 == 0) ? -3.2f : 3.2f);
                offset.y = spawn.position.y + 0.5f;

                VehicleInfo aiInfo;
                if (mode == GameMode.BikeRace)
                    aiInfo = VehicleCatalog.Get(i == 0 ? "BlueBike" : (i == 1 ? "YellowBike" : "DirtBike"));
                else
                    aiInfo = VehicleCatalog.Get(i == 0 ? "BlueCar" : (i == 1 ? "YellowCar" : "PoliceCar"));

                GameObject aiObj = ProceduralVehicleBuilder.BuildVehicle(aiInfo, offset, spawn.rotation, false);
                var ai = aiObj.GetComponent<AIVehicle>();
                if (ai != null)
                {
                    ai.waypoints = aiWaypoints;
                    ai.skill = 0.82f + i * 0.05f;
                    ai.maxSpeed = aiInfo.maxSpeed * 0.82f;
                }
            }
        }

        if (raceManager != null)
            raceManager.aiRacers = FindObjectsOfType<AIVehicle>();
    }
}
