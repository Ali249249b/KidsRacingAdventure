using UnityEngine;
using UnityEngine.UI;

public class MenuBootstrapper : MonoBehaviour
{
    public static bool Initialized;

    MainMenuUI menuUI;
    Transform showroomVehicle;
    Transform[] showroomWheels;
    float showcaseAngle;
    float bobTime;
    Vector3 basePos;
    Transform[] clouds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoInit()
    {
        if (Initialized) return;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Menu") return;
        Initialized = true;

        var go = new GameObject("MenuBootstrapper");
        go.AddComponent<MenuBootstrapper>();
    }

    void Awake()
    {
        EnsurePersistentManagers();
        BuildShowroomScene();
        BuildMenuCanvas();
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

    void BuildShowroomScene()
    {
        SetupSkybox();

        Camera cam = Camera.main;
        if (cam == null)
        {
            var cgo = new GameObject("Main Camera");
            cgo.tag = "MainCamera";
            cam = cgo.AddComponent<Camera>();
            cgo.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(1.2f, 2.7f, -6.8f);
        cam.transform.LookAt(new Vector3(0f, 0.8f, 0f));
        cam.backgroundColor = new Color(0.42f, 0.76f, 1f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 55f;

        if (FindObjectOfType<Light>() == null)
        {
            var lgo = new GameObject("Directional Light");
            var light = lgo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.86f);
            light.intensity = 1.25f;
            lgo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.75f;
        }

        // Ground
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "ShowroomGround";
        ground.transform.position = new Vector3(0f, -0.55f, 0f);
        ground.transform.localScale = new Vector3(60f, 1f, 60f);
        ApplyColor(ground, new Color(0.24f, 0.72f, 0.28f));

        // Road behind showroom
        var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Road";
        road.transform.position = new Vector3(0f, -0.02f, 8f);
        road.transform.localScale = new Vector3(9f, 0.06f, 50f);
        ApplyColor(road, new Color(0.22f, 0.22f, 0.25f));

        // Display platform
        var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        platform.name = "Platform";
        platform.transform.position = new Vector3(0f, 0.02f, 0f);
        platform.transform.localScale = new Vector3(5.2f, 0.16f, 5.2f);
        ApplyColor(platform, new Color(0.95f, 0.85f, 0.3f));

        var platformGlow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        platformGlow.name = "PlatformGlow";
        platformGlow.transform.position = new Vector3(0f, 0.10f, 0f);
        platformGlow.transform.localScale = new Vector3(4.5f, 0.04f, 4.5f);
        ApplyColor(platformGlow, new Color(1f, 0.95f, 0.55f), true);

        // Background trees & hills
        for (int i = 0; i < 10; i++)
        {
            float x = -16f + i * 3.6f;
            float z = 12f + (i % 3) * 4f;
            CreateTree(new Vector3(x, 0f, z), 1.0f + (i % 2) * 0.25f);
        }
        // Mountains in distance
        for (int i = 0; i < 5; i++)
        {
            var m = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            m.name = "Mountain" + i;
            m.transform.position = new Vector3(-20f + i * 10f, 3.5f, 28f + i * 3f);
            m.transform.localScale = new Vector3(12f, 6f, 12f);
            DestroyCollider(m);
            ApplyColor(m, new Color(0.55f, 0.68f, 0.55f));
        }

        // Clouds
        var cloudList = new System.Collections.Generic.List<Transform>();
        for (int i = 0; i < 6; i++)
        {
            GameObject cloud = new GameObject("Cloud" + i);
            cloud.transform.position = new Vector3(-14f + i * 5.5f, 9f + (i % 2) * 2f, 20f + i * 3f);
            CreateCloudPuff(cloud.transform, Vector3.zero, new Vector3(4.5f, 1.6f, 2.5f));
            CreateCloudPuff(cloud.transform, new Vector3(2.2f, 0.3f, 0f), new Vector3(3.4f, 1.4f, 2.2f));
            CreateCloudPuff(cloud.transform, new Vector3(-2.2f, 0.1f, 0f), new Vector3(3.2f, 1.3f, 2.0f));
            cloudList.Add(cloud.transform);
        }
        clouds = cloudList.ToArray();

        // Showroom vehicle
        string vehicleId = GameManager.Instance != null ? GameManager.Instance.SelectedVehicle : "RedCar";
        VehicleInfo info = VehicleCatalog.Get(vehicleId);

        GameObject veh = ProceduralVehicleBuilder.BuildVehicle(info, new Vector3(0f, 0.35f, 0f), Quaternion.Euler(0f, 35f, 0f), false);
        showroomVehicle = veh.transform;
        basePos = showroomVehicle.position;

        AIVehicle ai = veh.GetComponent<AIVehicle>();
        if (ai != null) Destroy(ai);
        Rigidbody rb = veh.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        CacheShowroomWheels();
    }

    void CacheShowroomWheels()
    {
        if (showroomVehicle == null) return;
        var list = new System.Collections.Generic.List<Transform>();
        foreach (Transform t in showroomVehicle.GetComponentsInChildren<Transform>())
        {
            if (t.name.EndsWith("_Mesh")) list.Add(t);
        }
        showroomWheels = list.ToArray();
    }

    void CreateTree(Vector3 pos, float scale)
    {
        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trunk.name = "Trunk";
        trunk.transform.position = pos + Vector3.up * 1.2f * scale;
        trunk.transform.localScale = new Vector3(0.6f, 2.4f, 0.6f) * scale;
        DestroyCollider(trunk);
        ApplyColor(trunk, new Color(0.45f, 0.25f, 0.12f));

        var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = "Crown";
        crown.transform.position = pos + Vector3.up * 3.2f * scale;
        crown.transform.localScale = new Vector3(2.8f, 2.4f, 2.8f) * scale;
        DestroyCollider(crown);
        ApplyColor(crown, new Color(0.12f, 0.5f, 0.18f));

        var crown2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown2.name = "Crown2";
        crown2.transform.position = pos + new Vector3(0.8f, 3.9f, 0.3f) * scale;
        crown2.transform.localScale = new Vector3(1.8f, 1.6f, 1.8f) * scale;
        DestroyCollider(crown2);
        ApplyColor(crown2, new Color(0.16f, 0.58f, 0.22f));
    }

    void CreateCloudPuff(Transform parent, Vector3 localPos, Vector3 scale)
    {
        var puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        puff.transform.SetParent(parent, false);
        puff.transform.localPosition = localPos;
        puff.transform.localScale = scale;
        DestroyCollider(puff);
        ApplyColor(puff, Color.white);
    }

    void BuildMenuCanvas()
    {
        Canvas canvas = RuntimeUIFactory.CreateCanvas("MenuCanvas", 10);
        Transform root = canvas.transform;

        var topBar = RuntimeUIFactory.CreatePanel(root, "TopBar", new Color(0.08f, 0.12f, 0.22f, 0.78f),
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 88));

        Text titleText = RuntimeUIFactory.CreateText(root, "Title", "KIDS RACING ADVENTURE 3D", 56,
            new Color(1f, 0.92f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -98), new Vector2(0, 80));
        AddOutline(titleText, new Color(0.15f, 0.1f, 0.45f));

        Text coinText = RuntimeUIFactory.CreateText(topBar, "CoinText", "Coins: 0", 34,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleRight,
            new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), new Vector2(-35, 0), new Vector2(420, 0));

        Text vehicleText = RuntimeUIFactory.CreateText(topBar, "VehicleText", "Vehicle: Red Sports Car", 28,
            Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(35, 0), new Vector2(750, 0));

        var leftPanel = RuntimeUIFactory.CreatePanel(root, "LeftButtons", new Color(0.08f, 0.12f, 0.22f, 0.72f),
            new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(30, -30), new Vector2(400, 700));

        var playBtn = RuntimeUIFactory.CreateButton(leftPanel, "PlayBtn", "PLAY GAME", 40,
            new Color(0.18f, 0.82f, 0.3f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(345, 88), null);

        var modesBtn = RuntimeUIFactory.CreateButton(leftPanel, "ModesBtn", "GAME MODES", 32,
            new Color(0.22f, 0.52f, 0.95f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -122), new Vector2(345, 76), null);

        var carsBtn = RuntimeUIFactory.CreateButton(leftPanel, "CarsBtn", "SELECT CAR", 32,
            new Color(0.95f, 0.35f, 0.25f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -212), new Vector2(345, 76), null);

        var bikesBtn = RuntimeUIFactory.CreateButton(leftPanel, "BikesBtn", "SELECT BIKE", 32,
            new Color(0.95f, 0.62f, 0.12f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -302), new Vector2(345, 76), null);

        var garageBtn = RuntimeUIFactory.CreateButton(leftPanel, "GarageBtn", "GARAGE", 32,
            new Color(0.55f, 0.35f, 0.88f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -392), new Vector2(345, 76), null);

        var levelsBtn = RuntimeUIFactory.CreateButton(leftPanel, "LevelsBtn", "LEVELS", 32,
            new Color(0.1f, 0.72f, 0.72f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -482), new Vector2(345, 76), null);

        var settingsBtn = RuntimeUIFactory.CreateButton(leftPanel, "SettingsBtn", "SETTINGS", 32,
            new Color(0.35f, 0.4f, 0.48f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -572), new Vector2(345, 76), null);

        var infoPanel = RuntimeUIFactory.CreatePanel(root, "InfoPanel", new Color(0.08f, 0.12f, 0.22f, 0.75f),
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-30, 30), new Vector2(540, 185));

        Text modeText = RuntimeUIFactory.CreateText(infoPanel, "ModeText", "Mode: Car Racing", 28,
            Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(-25, 45));

        Text levelText = RuntimeUIFactory.CreateText(infoPanel, "LevelText", "Level 1: Green Valley", 28,
            Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -66), new Vector2(-25, 45));

        Text vehicleInfo = RuntimeUIFactory.CreateText(infoPanel, "VehicleInfo", "Tap a vehicle to select/unlock", 22,
            new Color(0.8f, 0.95f, 1f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(-25, 45));

        GameObject modePanel = BuildModePanel(root);
        GameObject levelPanel = BuildLevelPanel(root);
        GameObject carPanel = BuildVehiclePanel(root, false);
        GameObject bikePanel = BuildVehiclePanel(root, true);
        GameObject settingsPanel = BuildSettingsPanel(root);
        GameObject garagePanel = BuildGaragePanel(root);

        modePanel.SetActive(false);
        levelPanel.SetActive(false);
        carPanel.SetActive(false);
        bikePanel.SetActive(false);
        settingsPanel.SetActive(false);
        garagePanel.SetActive(false);

        menuUI = gameObject.AddComponent<MainMenuUI>();
        menuUI.coinText = coinText;
        menuUI.modeText = modeText;
        menuUI.levelText = levelText;
        menuUI.vehicleText = vehicleText;
        menuUI.vehicleInfo = vehicleInfo;
        menuUI.modePanel = modePanel;
        menuUI.levelPanel = levelPanel;
        menuUI.vehiclePanel = carPanel;
        menuUI.settingsPanel = settingsPanel;

        var soundToggle = settingsPanel.GetComponentInChildren<Toggle>();
        menuUI.soundToggle = soundToggle;

        playBtn.onClick.AddListener(menuUI.OnPlay);
        modesBtn.onClick.AddListener(menuUI.OpenModePanel);
        carsBtn.onClick.AddListener(() =>
        {
            if (SoundSynth.Instance) SoundSynth.Instance.PlayClick();
            menuUI.CloseAllPanels();
            carPanel.SetActive(true);
        });
        bikesBtn.onClick.AddListener(() =>
        {
            if (SoundSynth.Instance) SoundSynth.Instance.PlayClick();
            menuUI.CloseAllPanels();
            bikePanel.SetActive(true);
        });
        garageBtn.onClick.AddListener(() =>
        {
            if (SoundSynth.Instance) SoundSynth.Instance.PlayClick();
            menuUI.CloseAllPanels();
            garagePanel.SetActive(true);
        });
        levelsBtn.onClick.AddListener(menuUI.OpenLevelPanel);
        settingsBtn.onClick.AddListener(menuUI.OpenSettings);

        menuUI.RefreshUI();
    }

    GameObject BuildModePanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "ModePanel", new Color(0.06f, 0.1f, 0.2f, 0.94f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880, 800));

        RuntimeUIFactory.CreateText(panel, "Header", "SELECT GAME MODE", 44,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(0, 65));

        string[] names = { "CAR RACING", "BIKE RACING", "FREE DRIVING", "TIME CHALLENGE", "COIN COLLECTION" };
        Color[] colors = {
            new Color(0.9f, 0.25f, 0.2f),
            new Color(0.2f, 0.45f, 0.95f),
            new Color(0.2f, 0.78f, 0.3f),
            new Color(0.95f, 0.6f, 0.1f),
            new Color(0.65f, 0.3f, 0.9f)
        };

        for (int i = 0; i < names.Length; i++)
        {
            int idx = i;
            RuntimeUIFactory.CreateButton(panel, "Mode_" + i, names[i], 32, colors[i], Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -115 - i * 100), new Vector2(620, 82),
                () => { if (menuUI != null) menuUI.SelectMode(idx); });
        }

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 30, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 28), new Vector2(300, 68),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildLevelPanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "LevelPanel", new Color(0.06f, 0.1f, 0.2f, 0.94f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880, 800));

        RuntimeUIFactory.CreateText(panel, "Header", "SELECT LEVEL", 44,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(0, 65));

        string[] names = {
            "1. CARTOON GREEN VALLEY",
            "2. BEAUTIFUL BEACH RACING",
            "3. MODERN CARTOON CITY",
            "4. DESERT ADVENTURE",
            "5. SNOW MOUNTAIN RACING"
        };
        Color[] colors = {
            new Color(0.25f, 0.72f, 0.25f),
            new Color(0.95f, 0.78f, 0.2f),
            new Color(0.35f, 0.45f, 0.75f),
            new Color(0.9f, 0.55f, 0.15f),
            new Color(0.45f, 0.75f, 0.95f)
        };

        for (int i = 0; i < names.Length; i++)
        {
            int idx = i;
            RuntimeUIFactory.CreateButton(panel, "Level_" + i, names[i], 30, colors[i], Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -115 - i * 100), new Vector2(740, 82),
                () => { if (menuUI != null) menuUI.SelectLevel(idx); });
        }

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 30, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 28), new Vector2(300, 68),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildVehiclePanel(Transform root, bool bikes)
    {
        string panelName = bikes ? "BikePanel" : "CarPanel";
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, panelName, new Color(0.06f, 0.1f, 0.2f, 0.94f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940, 830));

        RuntimeUIFactory.CreateText(panel, "Header", bikes ? "SELECT BIKE" : "SELECT CAR", 44,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(0, 65));

        var list = bikes ? VehicleCatalog.GetBikes() : VehicleCatalog.GetCars();
        for (int i = 0; i < list.Count; i++)
        {
            string id = list[i].id;
            string label = list[i].displayName + "  (" + (list[i].unlockCost <= 0 ? "FREE" : list[i].unlockCost + " Coins") + ")";
            Color btnColor = list[i].bodyColor;

            RuntimeUIFactory.CreateButton(panel, "Veh_" + i, label, 26, btnColor, Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -115 - i * 100), new Vector2(760, 82),
                () =>
                {
                    if (menuUI != null) menuUI.SelectVehicle(id);
                    UpdateShowroomVehicle(id);
                });
        }

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 30, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 28), new Vector2(300, 68),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildSettingsPanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "SettingsPanel", new Color(0.06f, 0.1f, 0.2f, 0.94f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780, 500));

        RuntimeUIFactory.CreateText(panel, "Header", "SETTINGS", 44,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(0, 65));

        RuntimeUIFactory.CreateToggle(panel, "SoundToggle", "SOUND ON / OFF",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(500, 78),
            GameManager.Instance == null || GameManager.Instance.SoundEnabled,
            (val) =>
            {
                if (GameManager.Instance != null) GameManager.Instance.SetSound(val);
                if (SoundSynth.Instance != null) SoundSynth.Instance.RefreshState();
            });

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 30, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 28), new Vector2(300, 68),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildGaragePanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "GaragePanel", new Color(0.06f, 0.1f, 0.2f, 0.94f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 520));

        RuntimeUIFactory.CreateText(panel, "Header", "GARAGE", 44,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(0, 65));

        RuntimeUIFactory.CreateText(panel, "GarageInfo", "Your selected 3D vehicle is on display!\nSwitch cars & bikes using SELECT buttons.", 28,
            Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(700, 110));

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 30, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 28), new Vector2(300, 68),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    void UpdateShowroomVehicle(string id)
    {
        if (showroomVehicle != null)
            Destroy(showroomVehicle.gameObject);

        VehicleInfo info = VehicleCatalog.Get(id);
        GameObject veh = ProceduralVehicleBuilder.BuildVehicle(info, new Vector3(0f, 0.35f, 0f), Quaternion.Euler(0f, 35f, 0f), false);
        showroomVehicle = veh.transform;
        basePos = showroomVehicle.position;

        AIVehicle ai = veh.GetComponent<AIVehicle>();
        if (ai != null) Destroy(ai);
        Rigidbody rb = veh.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        CacheShowroomWheels();
    }

    void Update()
    {
        // Rotate, bob and spin wheels of the 3D showroom vehicle
        if (showroomVehicle != null)
        {
            showcaseAngle += Time.deltaTime * 32f;
            bobTime += Time.deltaTime * 3f;
            float bob = Mathf.Sin(bobTime) * 0.06f;
            showroomVehicle.position = basePos + Vector3.up * bob;
            showroomVehicle.rotation = Quaternion.Euler(Mathf.Sin(bobTime * 0.5f) * 1.5f, showcaseAngle, 0f);

            if (showroomWheels != null)
            {
                float spin = Time.deltaTime * 120f;
                foreach (var w in showroomWheels)
                    if (w != null) w.Rotate(Vector3.right, spin, Space.Self);
            }
        }

        // Animate clouds slowly
        if (clouds != null)
        {
            foreach (var c in clouds)
            {
                if (c == null) continue;
                c.position += Vector3.right * Time.deltaTime * 0.35f;
                if (c.position.x > 22f)
                {
                    Vector3 pos = c.position;
                    pos.x = -22f;
                    c.position = pos;
                }
            }
        }
    }

    static void DestroyCollider(GameObject go)
    {
        Collider c = go.GetComponent<Collider>();
        if (c != null) Destroy(c);
    }

    static void ApplyColor(GameObject go, Color color, bool emission = false)
    {
        Renderer r = go.GetComponent<Renderer>();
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

    static void AddOutline(Text txt, Color outlineColor)
    {
        if (txt == null) return;
        var outline = txt.gameObject.AddComponent<Outline>();
        outline.effectColor = outlineColor;
        outline.effectDistance = new Vector2(3f, -3f);
    }
}
