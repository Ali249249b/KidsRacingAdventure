using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject[] environmentRoots;
    public Transform[] playerSpawns;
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
