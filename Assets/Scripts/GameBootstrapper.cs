using UnityEngine;
using UnityEngine.UI;

public class GameBootstrapper : MonoBehaviour
{
    public static bool Initialized;

    RaceManager raceManager;
    TouchControls touchControls;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoInit()
    {
        if (Initialized) return;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Game") return;
        Initialized = true;

        var go = new GameObject("GameBootstrapper");
        go.AddComponent<GameBootstrapper>();
    }

    void Awake()
    {
        EnsurePersistentManagers();
        SetupCameraAndLight();
        SetupSkybox();

        GameObject[] envRoots = BuildAllLevelEnvironments();
        Transform[] spawns = new Transform[5];
        for (int i = 0; i < 5; i++)
        {
            var sp = new GameObject("PlayerSpawn_" + i);
            sp.transform.position = new Vector3(0f, 1.2f, 0f);
            sp.transform.rotation = Quaternion.identity;
            spawns[i] = sp.transform;
        }

        Transform[] waypoints = BuildAIWaypoints();
        raceManager = BuildRaceManagerAndUI();

        var lmGo = new GameObject("LevelManager");
        var lm = lmGo.AddComponent<LevelManager>();
        lm.environmentRoots = envRoots;
        lm.playerSpawns = spawns;
        lm.aiWaypoints = waypoints;
        lm.raceManager = raceManager;
    }

    void EnsurePersistentManagers()
    {
        if (GameManager.Instance == null)
        {
            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }
        if (SoundSynth.Instance == null)
        {
            var ss = new GameObject("SoundSynth");
            ss.AddComponent<SoundSynth>();
        }
    }

    void SetupSkybox()
    {
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material skyMat = new Material(skyShader);
            skyMat.SetColor("_SkyTint", new Color(0.32f, 0.58f, 0.95f));
            skyMat.SetColor("_GroundColor", new Color(0.25f, 0.55f, 0.28f));
            skyMat.SetFloat("_AtmosphereThickness", 0.85f);
            skyMat.SetFloat("_Exposure", 1.2f);
            RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.1f;
        }
    }

    void SetupCameraAndLight()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            var cgo = new GameObject("Main Camera");
            cgo.tag = "MainCamera";
            cam = cgo.AddComponent<Camera>();
            cgo.AddComponent<AudioListener>();
        }
        cam.backgroundColor = new Color(0.45f, 0.78f, 1f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 62f;

        if (cam.GetComponent<CameraController>() == null)
            cam.gameObject.AddComponent<CameraController>();

        if (FindObjectOfType<Light>() == null)
        {
            var lgo = new GameObject("SunLight");
            var light = lgo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.86f);
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.8f;
            lgo.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        }
    }

    GameObject[] BuildAllLevelEnvironments()
    {
        Color[] groundColors = {
            new Color(0.24f, 0.72f, 0.26f),
            new Color(0.95f, 0.84f, 0.55f),
            new Color(0.42f, 0.45f, 0.5f),
            new Color(0.9f, 0.65f, 0.28f),
            new Color(0.92f, 0.96f, 1f)
        };
        Color[] roadColors = {
            new Color(0.22f, 0.22f, 0.25f),
            new Color(0.35f, 0.36f, 0.42f),
            new Color(0.18f, 0.18f, 0.2f),
            new Color(0.3f, 0.25f, 0.22f),
            new Color(0.28f, 0.32f, 0.38f)
        };

        string[] rootNames = {
            "Level_0_GreenValley",
            "Level_1_Beach",
            "Level_2_City",
            "Level_3_Desert",
            "Level_4_SnowMountain"
        };

        GameObject[] roots = new GameObject[5];
        for (int lv = 0; lv < 5; lv++)
        {
            GameObject root = new GameObject(rootNames[lv]);
            roots[lv] = root;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(root.transform, false);
            ground.transform.position = new Vector3(0f, -0.5f, 250f);
            ground.transform.localScale = new Vector3(120f, 1f, 660f);
            ApplyColor(ground, groundColors[lv]);

            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.SetParent(root.transform, false);
            road.transform.position = new Vector3(0f, 0.02f, 250f);
            road.transform.localScale = new Vector3(14f, 0.08f, 650f);
            ApplyColor(road, roadColors[lv]);

            // Lane stripes
            for (int s = 0; s < 30; s++)
            {
                var stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stripe.name = "Stripe_" + s;
                stripe.transform.SetParent(root.transform, false);
                stripe.transform.position = new Vector3(0f, 0.07f, 8f + s * 17f);
                stripe.transform.localScale = new Vector3(0.4f, 0.03f, 6f);
                ApplyColor(stripe, new Color(1f, 0.95f, 0.4f));
            }

            // Guardrail posts both sides
            for (int g = 0; g < 24; g++)
            {
                float z = 10f + g * 20f;
                CreateBox(root.transform, "PostL_" + g, new Vector3(-7.3f, 0.5f, z), new Vector3(0.2f, 1.0f, 0.2f), Color.white);
                CreateBox(root.transform, "PostR_" + g, new Vector3(7.3f, 0.5f, z), new Vector3(0.2f, 1.0f, 0.2f), Color.white);
                CreateBox(root.transform, "RailL_" + g, new Vector3(-7.3f, 0.7f, z + 10f), new Vector3(0.12f, 0.22f, 20f), new Color(0.9f, 0.25f, 0.25f));
                CreateBox(root.transform, "RailR_" + g, new Vector3(7.3f, 0.7f, z + 10f), new Vector3(0.12f, 0.22f, 20f), new Color(0.9f, 0.25f, 0.25f));
            }

            // Clouds
            for (int c = 0; c < 6; c++)
            {
                float cx = -24f + c * 9f;
                float cy = 16f + (c % 2) * 3f;
                float cz = 30f + c * 70f;
                CreateSphere(root.transform, "Cloud" + c, new Vector3(cx, cy, cz), new Vector3(7f, 2.2f, 4f), Color.white);
                CreateSphere(root.transform, "CloudB" + c, new Vector3(cx + 2.5f, cy + 0.4f, cz), new Vector3(5f, 1.8f, 3.2f), Color.white);
            }

            BuildScenery(root.transform, lv);

            // Coins
            for (int c = 0; c < 30; c++)
            {
                float z = 16f + c * 15f;
                float x = Mathf.Sin(c * 1.1f) * 3.2f;
                CreateCoin(root.transform, new Vector3(x, 1.15f, z));
            }

            // Obstacles
            for (int o = 0; o < 8; o++)
            {
                float z = 46f + o * 56f;
                float x = (o % 2 == 0) ? 3.6f : -3.6f;
                CreateObstacle(root.transform, new Vector3(x, 0.55f, z));
            }

            // Checkpoints
            for (int cp = 0; cp < 5; cp++)
            {
                float z = 78f + cp * 78f;
                var cpGo = new GameObject("Checkpoint_" + cp);
                cpGo.transform.SetParent(root.transform, false);
                cpGo.transform.position = new Vector3(0f, 2f, z);
                var box = cpGo.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(15f, 6f, 2.5f);
                cpGo.AddComponent<Checkpoint>();

                // Visual arch
                CreateBox(root.transform, "CPPostL_" + cp, new Vector3(-7.4f, 3.2f, z), new Vector3(0.6f, 6.4f, 0.6f), new Color(0.15f, 0.65f, 1f));
                CreateBox(root.transform, "CPPostR_" + cp, new Vector3(7.4f, 3.2f, z), new Vector3(0.6f, 6.4f, 0.6f), new Color(0.15f, 0.65f, 1f));
                CreateBox(root.transform, "CPTop_" + cp, new Vector3(0f, 6.4f, z), new Vector3(15.4f, 0.7f, 0.6f), new Color(0.15f, 0.65f, 1f));
            }

            // Finish line
            var fin = new GameObject("FinishLine");
            fin.transform.SetParent(root.transform, false);
            fin.transform.position = new Vector3(0f, 2f, 485f);
            var fbox = fin.AddComponent<BoxCollider>();
            fbox.isTrigger = true;
            fbox.size = new Vector3(16f, 8f, 3f);
            fin.AddComponent<FinishLine>();

            // Finish arch
            CreateBox(root.transform, "GateL", new Vector3(-7.4f, 4.0f, 485f), new Vector3(0.9f, 8f, 0.9f), new Color(0.9f, 0.2f, 0.2f));
            CreateBox(root.transform, "GateR", new Vector3(7.4f, 4.0f, 485f), new Vector3(0.9f, 8f, 0.9f), new Color(0.9f, 0.2f, 0.2f));
            CreateBox(root.transform, "GateTop", new Vector3(0f, 8.0f, 485f), new Vector3(15.8f, 1.2f, 1.1f), new Color(1f, 0.85f, 0.15f));

            root.SetActive(lv == 0);
        }
        return roots;
    }

    void BuildScenery(Transform root, int level)
    {
        for (int i = 0; i < 22; i++)
        {
            float z = 10f + i * 21f;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * (11.5f + (i % 3) * 2.8f);

                if (level == 0)
                {
                    CreateTree(root, new Vector3(x, 0f, z), new Color(0.12f, 0.48f, 0.18f), new Color(0.45f, 0.25f, 0.12f));
                    if (i % 2 == 0)
                        CreateBox(root, "Flower", new Vector3(x * 0.85f, 0.28f, z + 4f), Vector3.one * 0.55f, new Color(1f, 0.4f, 0.72f));
                }
                else if (level == 1)
                {
                    if (i == 0)
                    {
                        CreateBox(root, "WaterL", new Vector3(-38f, 0.12f, 260f), new Vector3(30f, 0.25f, 640f), new Color(0.08f, 0.65f, 0.95f));
                        CreateBox(root, "WaterR", new Vector3(38f, 0.12f, 260f), new Vector3(30f, 0.25f, 640f), new Color(0.08f, 0.65f, 0.95f));
                    }
                    CreatePalm(root, new Vector3(x, 0f, z));
                }
                else if (level == 2)
                {
                    float h = 7f + (i % 4) * 4.5f;
                    Color bCol = new Color(0.35f + (i % 3) * 0.15f, 0.45f + (i % 2) * 0.15f, 0.78f);
                    CreateBox(root, "Building", new Vector3(x * 1.45f, h * 0.5f, z), new Vector3(6.5f, h, 6.5f), bCol);
                    CreateBox(root, "Window1", new Vector3(x * 1.07f, 3.0f, z), new Vector3(0.2f, 1.4f, 2.0f), new Color(1f, 0.95f, 0.5f));
                    CreateBox(root, "Window2", new Vector3(x * 1.07f, 5.5f, z), new Vector3(0.2f, 1.4f, 2.0f), new Color(1f, 0.95f, 0.5f));
                }
                else if (level == 3)
                {
                    CreateBox(root, "Dune", new Vector3(x * 1.5f, 1.2f, z), new Vector3(9f, 2.8f, 13f), new Color(0.85f, 0.58f, 0.22f));
                    CreateBox(root, "Cactus", new Vector3(x * 0.85f, 1.6f, z + 5f), new Vector3(0.85f, 3.2f, 0.85f), new Color(0.15f, 0.55f, 0.25f));
                    CreateBox(root, "CactusArm", new Vector3(x * 0.85f - 0.5f, 2.1f, z + 5f), new Vector3(0.9f, 0.45f, 0.45f), new Color(0.15f, 0.55f, 0.25f));
                }
                else
                {
                    if (i % 2 == 0)
                    {
                        var mount = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        mount.name = "Mountain";
                        mount.transform.SetParent(root, false);
                        mount.transform.position = new Vector3(x * 2.2f, 4.5f, z);
                        mount.transform.localScale = new Vector3(14f, 9f, 14f);
                        DestroyCollider(mount);
                        ApplyColor(mount, new Color(0.88f, 0.93f, 1f));
                    }
                    CreateTree(root, new Vector3(x, 0f, z + 6f), new Color(0.95f, 0.98f, 1f), new Color(0.35f, 0.25f, 0.2f));
                }
            }
        }
    }

    void CreateTree(Transform parent, Vector3 pos, Color leafColor, Color trunkColor)
    {
        CreateBox(parent, "Trunk", pos + Vector3.up * 1.2f, new Vector3(0.65f, 2.4f, 0.65f), trunkColor);
        CreateSphere(parent, "Crown", pos + Vector3.up * 3.2f, new Vector3(2.8f, 2.4f, 2.8f), leafColor);
        CreateSphere(parent, "Crown2", pos + new Vector3(0.8f, 3.9f, 0.3f), new Vector3(1.8f, 1.6f, 1.8f), leafColor);
    }

    void CreatePalm(Transform parent, Vector3 pos)
    {
        CreateBox(parent, "PalmTrunk", pos + Vector3.up * 2.2f, new Vector3(0.55f, 4.4f, 0.55f), new Color(0.55f, 0.38f, 0.18f));
        CreateSphere(parent, "PalmLeaves", pos + Vector3.up * 4.5f, new Vector3(3.5f, 1.0f, 3.5f), new Color(0.1f, 0.68f, 0.22f));
        CreateSphere(parent, "PalmLeaves2", pos + new Vector3(0.8f, 4.1f, 0.5f), new Vector3(2.4f, 0.8f, 2.4f), new Color(0.14f, 0.74f, 0.26f));
    }

    void CreateCoin(Transform parent, Vector3 pos)
    {
        var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        coin.transform.SetParent(parent, false);
        coin.transform.position = pos;
        coin.transform.localScale = new Vector3(0.95f, 0.14f, 0.95f);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        var col = coin.GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
        ApplyColor(coin, new Color(1f, 0.84f, 0.1f), true);
        coin.AddComponent<Coin>();

        // inner bright ring
        var inner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        inner.name = "CoinInner";
        inner.transform.SetParent(coin.transform, false);
        inner.transform.localScale = new Vector3(0.6f, 1.15f, 0.6f);
        DestroyCollider(inner);
        ApplyColor(inner, new Color(1f, 0.96f, 0.55f), true);
    }

    void CreateObstacle(Transform parent, Vector3 pos)
    {
        var obs = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obs.name = "Obstacle";
        obs.transform.SetParent(parent, false);
        obs.transform.position = pos;
        obs.transform.localScale = new Vector3(1.3f, 1.1f, 1.3f);
        ApplyColor(obs, new Color(1f, 0.35f, 0.08f));
        obs.AddComponent<Obstacle>();

        var stripe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stripe.name = "Stripe";
        stripe.transform.SetParent(obs.transform, false);
        stripe.transform.localPosition = new Vector3(0f, 0.35f, 0f);
        stripe.transform.localScale = new Vector3(0.82f, 0.16f, 0.82f);
        DestroyCollider(stripe);
        ApplyColor(stripe, Color.white);
    }

    Transform[] BuildAIWaypoints()
    {
        Transform[] wps = new Transform[28];
        for (int i = 0; i < wps.Length; i++)
        {
            var g = new GameObject("Waypoint_" + i);
            float x = Mathf.Sin(i * 0.6f) * 2.5f;
            g.transform.position = new Vector3(x, 0.5f, 18f + i * 18f);
            wps[i] = g.transform;
        }
        return wps;
    }

    RaceManager BuildRaceManagerAndUI()
    {
        var rmGo = new GameObject("RaceManager");
        raceManager = rmGo.AddComponent<RaceManager>();

        Canvas canvas = RuntimeUIFactory.CreateCanvas("GameCanvas", 20);
        Transform root = canvas.transform;

        var topBar = RuntimeUIFactory.CreatePanel(root, "TopHUD", new Color(0.08f, 0.12f, 0.22f, 0.78f),
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 90));

        Text timerText = RuntimeUIFactory.CreateText(topBar, "TimerText", "01:30", 36, Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0.33f, 1), new Vector2(0f, 0.5f), new Vector2(40, 0), new Vector2(0, 0));

        Text posText = RuntimeUIFactory.CreateText(topBar, "PosText", "Pos: 1/4", 36, new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0.33f, 0), new Vector2(0.66f, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0, 0));

        Text coinText = RuntimeUIFactory.CreateText(topBar, "CoinText", "Coins: 0", 36, new Color(1f, 0.86f, 0.15f), TextAnchor.MiddleRight,
            new Vector2(0.66f, 0), new Vector2(1f, 1), new Vector2(1f, 0.5f), new Vector2(-230, 0), new Vector2(0, 0));

        Text speedText = RuntimeUIFactory.CreateText(root, "SpeedText", "0 km/h", 36, Color.white, TextAnchor.MiddleCenter,
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-35, -105), new Vector2(230, 60));
        AddOutline(speedText, new Color(0.05f, 0.05f, 0.2f));

        Button pauseBtn = RuntimeUIFactory.CreateButton(topBar, "PauseBtn", "II", 36,
            new Color(0.85f, 0.55f, 0.1f), Color.white,
            new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-20, 0), new Vector2(90, 70), null);
        pauseBtn.onClick.AddListener(() => raceManager.TogglePause());

        Text countdown = RuntimeUIFactory.CreateText(root, "CountdownText", "3", 140,
            new Color(1f, 0.92f, 0.15f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(500, 250));
        AddOutline(countdown, new Color(0.1f, 0.1f, 0.35f));

        touchControls = root.gameObject.AddComponent<TouchControls>();

        Button leftBtn = RuntimeUIFactory.CreateButton(root, "LeftBtn", "<", 68,
            new Color(0.15f, 0.4f, 0.85f, 0.75f), Color.white,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(30, 30), new Vector2(155, 155), null);

        Button rightBtn = RuntimeUIFactory.CreateButton(root, "RightBtn", ">", 68,
            new Color(0.15f, 0.4f, 0.85f, 0.75f), Color.white,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(205, 30), new Vector2(155, 155), null);

        Button brakeBtn = RuntimeUIFactory.CreateButton(root, "BrakeBtn", "BRAKE", 26,
            new Color(0.85f, 0.2f, 0.2f, 0.75f), Color.white,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-375, 30), new Vector2(145, 145), null);

        Button boostBtn = RuntimeUIFactory.CreateButton(root, "BoostBtn", "BOOST", 26,
            new Color(0.9f, 0.55f, 0.05f, 0.8f), Color.white,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-205, 30), new Vector2(145, 145), null);

        Button accelBtn = RuntimeUIFactory.CreateButton(root, "AccelBtn", "GAS", 32,
            new Color(0.15f, 0.8f, 0.25f, 0.8f), Color.white,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-30, 30), new Vector2(155, 155), null);

        Button jumpBtn = RuntimeUIFactory.CreateButton(root, "JumpBtn", "JUMP", 26,
            new Color(0.6f, 0.25f, 0.9f, 0.8f), Color.white,
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -180), new Vector2(135, 95), null);

        touchControls.BindButtons(leftBtn, rightBtn, accelBtn, brakeBtn, jumpBtn, boostBtn);

        // Pause Panel
        RectTransform pausePanel = RuntimeUIFactory.CreatePanel(root, "PausePanel", new Color(0.05f, 0.08f, 0.16f, 0.88f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        RuntimeUIFactory.CreateText(pausePanel, "PauseTitle", "PAUSED", 60, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(600, 100));

        RuntimeUIFactory.CreateButton(pausePanel, "ResumeBtn", "RESUME", 34, new Color(0.18f, 0.8f, 0.3f), Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(420, 82),
            () => raceManager.ResumeGame());

        RuntimeUIFactory.CreateButton(pausePanel, "RestartBtn", "RESTART", 34, new Color(0.2f, 0.5f, 0.95f), Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -65), new Vector2(420, 82),
            () => raceManager.RestartRace());

        RuntimeUIFactory.CreateButton(pausePanel, "MenuBtn", "MAIN MENU", 34, new Color(0.75f, 0.25f, 0.25f), Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(420, 82),
            () => raceManager.QuitToMenu());

        pausePanel.gameObject.SetActive(false);

        // Result Panel
        RectTransform resultPanel = RuntimeUIFactory.CreatePanel(root, "ResultPanel", new Color(0.05f, 0.08f, 0.16f, 0.9f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        Text resultText = RuntimeUIFactory.CreateText(resultPanel, "ResultText", "YOU WIN!", 56, new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(900, 220));

        RuntimeUIFactory.CreateButton(resultPanel, "RaceAgainBtn", "RACE AGAIN", 34, new Color(0.18f, 0.8f, 0.3f), Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(440, 82),
            () => raceManager.RestartRace());

        RuntimeUIFactory.CreateButton(resultPanel, "ResultMenuBtn", "MAIN MENU", 34, new Color(0.75f, 0.25f, 0.25f), Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -125), new Vector2(440, 82),
            () => raceManager.QuitToMenu());

        resultPanel.gameObject.SetActive(false);

        raceManager.timerText = timerText;
        raceManager.positionText = posText;
        raceManager.coinText = coinText;
        raceManager.speedText = speedText;
        raceManager.countdownText = countdown;
        raceManager.pausePanel = pausePanel.gameObject;
        raceManager.resultPanel = resultPanel.gameObject;
        raceManager.resultText = resultText;

        return raceManager;
    }

    GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = scale;
        DestroyCollider(go);
        ApplyColor(go, color);
        return go;
    }

    GameObject CreateSphere(Transform parent, string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = scale;
        DestroyCollider(go);
        ApplyColor(go, color);
        return go;
    }

    static void DestroyCollider(GameObject go)
    {
        var c = go.GetComponent<Collider>();
        if (c != null) Destroy(c);
    }

    static void ApplyColor(GameObject go, Color color, bool emission = false)
    {
        var r = go.GetComponent<Renderer>();
        if (r == null) return;
        Material mat = new Material(ProceduralVehicleBuilder.GetSafeShader());
        mat.color = color;
        if (emission)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2f);
        }
        r.material = mat;
    }

    static void AddOutline(Text txt, Color color)
    {
        if (txt == null) return;
        var outline = txt.gameObject.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(3f, -3f);
    }
}
