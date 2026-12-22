using UnityEngine;
using UnityEngine.UI;

public class MenuBootstrapper : MonoBehaviour
{
    public static bool Initialized;

    MainMenuUI menuUI;
    Transform showroomVehicle;
    float showcaseAngle;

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

    void BuildShowroomScene()
    {
        // Camera
        Camera cam = Camera.main;
        if (cam == null)
        {
            var cgo = new GameObject("Main Camera");
            cgo.tag = "MainCamera";
            cam = cgo.AddComponent<Camera>();
            cgo.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(0f, 2.8f, -6.5f);
        cam.transform.rotation = Quaternion.Euler(12f, 0f, 0f);
        cam.backgroundColor = new Color(0.45f, 0.78f, 1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.fieldOfView = 55f;

        // Light
        if (FindObjectOfType<Light>() == null)
        {
            var lgo = new GameObject("Directional Light");
            var light = lgo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.86f);
            light.intensity = 1.15f;
            lgo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            light.shadows = LightShadows.Soft;
        }

        // Ground
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "ShowroomGround";
        ground.transform.position = new Vector3(0f, -0.55f, 0f);
        ground.transform.localScale = new Vector3(40f, 1f, 40f);
        ApplyColor(ground, new Color(0.25f, 0.72f, 0.3f));

        // Display platform
        var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        platform.name = "Platform";
        platform.transform.position = new Vector3(0f, 0.05f, 0f);
        platform.transform.localScale = new Vector3(4.5f, 0.15f, 4.5f);
        ApplyColor(platform, new Color(0.95f, 0.85f, 0.3f));

        // Showroom vehicle
        string vehicleId = GameManager.Instance != null ? GameManager.Instance.SelectedVehicle : "RedCar";
        VehicleInfo info = VehicleCatalog.Get(vehicleId);

        GameObject veh = ProceduralVehicleBuilder.BuildVehicle(info, new Vector3(0f, 0.3f, 0f), Quaternion.Euler(0f, 35f, 0f), false);
        showroomVehicle = veh.transform;

        // Disable AI on showroom vehicle
        AIVehicle ai = veh.GetComponent<AIVehicle>();
        if (ai != null) Destroy(ai);
        Rigidbody rb = veh.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    void BuildMenuCanvas()
    {
        Canvas canvas = RuntimeUIFactory.CreateCanvas("MenuCanvas", 10);
        Transform root = canvas.transform;

        // Top coin bar
        var topBar = RuntimeUIFactory.CreatePanel(root, "TopBar", new Color(0.1f, 0.15f, 0.25f, 0.75f),
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 90));

        Text titleText = RuntimeUIFactory.CreateText(root, "Title", "KIDS RACING ADVENTURE 3D", 58,
            new Color(1f, 0.92f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -105), new Vector2(0, 90));
        AddOutline(titleText, new Color(0.15f, 0.1f, 0.45f));

        Text coinText = RuntimeUIFactory.CreateText(topBar, "CoinText", "Coins: 0", 36,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleRight,
            new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), new Vector2(-35, 0), new Vector2(420, 0));

        Text vehicleText = RuntimeUIFactory.CreateText(topBar, "VehicleText", "Vehicle: Red Sports Car", 30,
            Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(35, 0), new Vector2(750, 0));

        // Left main button column
        var leftPanel = RuntimeUIFactory.CreatePanel(root, "LeftButtons", new Color(0.08f, 0.12f, 0.22f, 0.78f),
            new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(35, -30), new Vector2(430, 700));

        var playBtn = RuntimeUIFactory.CreateButton(leftPanel, "PlayBtn", "PLAY GAME", 42,
            new Color(0.18f, 0.82f, 0.3f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(370, 90),
            null);

        var modesBtn = RuntimeUIFactory.CreateButton(leftPanel, "ModesBtn", "GAME MODES", 34,
            new Color(0.22f, 0.52f, 0.95f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -125), new Vector2(370, 80),
            null);

        var carsBtn = RuntimeUIFactory.CreateButton(leftPanel, "CarsBtn", "SELECT CAR", 34,
            new Color(0.95f, 0.35f, 0.25f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -220), new Vector2(370, 80),
            null);

        var bikesBtn = RuntimeUIFactory.CreateButton(leftPanel, "BikesBtn", "SELECT BIKE", 34,
            new Color(0.95f, 0.62f, 0.12f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -315), new Vector2(370, 80),
            null);

        var garageBtn = RuntimeUIFactory.CreateButton(leftPanel, "GarageBtn", "GARAGE", 34,
            new Color(0.55f, 0.35f, 0.88f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -410), new Vector2(370, 80),
            null);

        var levelsBtn = RuntimeUIFactory.CreateButton(leftPanel, "LevelsBtn", "LEVELS", 34,
            new Color(0.1f, 0.72f, 0.72f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -505), new Vector2(370, 80),
            null);

        var settingsBtn = RuntimeUIFactory.CreateButton(leftPanel, "SettingsBtn", "SETTINGS", 34,
            new Color(0.35f, 0.4f, 0.48f), Color.white,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -600), new Vector2(370, 80),
            null);

        // Info texts (bottom right)
        var infoPanel = RuntimeUIFactory.CreatePanel(root, "InfoPanel", new Color(0.08f, 0.12f, 0.22f, 0.75f),
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-35, 35), new Vector2(560, 190));

        Text modeText = RuntimeUIFactory.CreateText(infoPanel, "ModeText", "Mode: Car Racing", 30,
            Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -15), new Vector2(-30, 50));

        Text levelText = RuntimeUIFactory.CreateText(infoPanel, "LevelText", "Level 1: Green Valley", 30,
            Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(-30, 50));

        Text vehicleInfo = RuntimeUIFactory.CreateText(infoPanel, "VehicleInfo", "Tap a vehicle to select/unlock", 24,
            new Color(0.8f, 0.95f, 1f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -125), new Vector2(-30, 50));

        // Panels (hidden initially)
        GameObject modePanel = BuildModePanel(root);
        GameObject levelPanel = BuildLevelPanel(root);
        GameObject carPanel = BuildVehiclePanel(root, false);
        GameObject bikePanel = BuildVehiclePanel(root, true);
        GameObject settingsPanel = BuildSettingsPanel(root);
        GameObject garagePanel = BuildGaragePanel(root, vehicleInfo);

        modePanel.SetActive(false);
        levelPanel.SetActive(false);
        carPanel.SetActive(false);
        bikePanel.SetActive(false);
        settingsPanel.SetActive(false);
        garagePanel.SetActive(false);

        // Attach MainMenuUI and wire up
        menuUI = gameObject.AddComponent<MainMenuUI>();
        menuUI.coinText = coinText;
        menuUI.modeText = modeText;
        menuUI.levelText = levelText;
        menuUI.vehicleText = vehicleText;
        menuUI.vehicleInfo = vehicleInfo;
        menuUI.modePanel = modePanel;
        menuUI.levelPanel = levelPanel;
        menuUI.vehiclePanel = carPanel; // cars & bikes toggled via buttons
        menuUI.settingsPanel = settingsPanel;
        menuUI.levelPanel = levelPanel;

        // Sound toggle inside settings
        var soundToggle = settingsPanel.GetComponentInChildren<Toggle>();
        menuUI.soundToggle = soundToggle;

        // Wire main buttons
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
            garagePanel.GetComponent<GaragePanelHelper>().Refresh(vehicleInfo, showroomVehicle);
        });
        levelsBtn.onClick.AddListener(menuUI.OpenLevelPanel);
        settingsBtn.onClick.AddListener(menuUI.OpenSettings);

        menuUI.RefreshUI();
    }

    GameObject BuildModePanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "ModePanel", new Color(0.06f, 0.1f, 0.2f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 820));

        RuntimeUIFactory.CreateText(panel, "Header", "SELECT GAME MODE", 46,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 70));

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
            var btn = RuntimeUIFactory.CreateButton(panel, "Mode_" + i, names[i], 34,
                colors[i], Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -120 - i * 105), new Vector2(640, 85),
                () => { if (menuUI != null) menuUI.SelectMode(idx); });
        }

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 32, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(300, 70),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildLevelPanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "LevelPanel", new Color(0.06f, 0.1f, 0.2f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 820));

        RuntimeUIFactory.CreateText(panel, "Header", "SELECT LEVEL", 46,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 70));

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
            RuntimeUIFactory.CreateButton(panel, "Level_" + i, names[i], 32,
                colors[i], Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -120 - i * 105), new Vector2(760, 85),
                () => { if (menuUI != null) menuUI.SelectLevel(idx); });
        }

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 32, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(300, 70),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildVehiclePanel(Transform root, bool bikes)
    {
        string panelName = bikes ? "BikePanel" : "CarPanel";
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, panelName, new Color(0.06f, 0.1f, 0.2f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 860));

        RuntimeUIFactory.CreateText(panel, "Header", bikes ? "SELECT BIKE" : "SELECT CAR", 46,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 70));

        var list = bikes ? VehicleCatalog.GetBikes() : VehicleCatalog.GetCars();
        for (int i = 0; i < list.Count; i++)
        {
            string id = list[i].id;
            string label = list[i].displayName + "  (" + (list[i].unlockCost <= 0 ? "FREE" : list[i].unlockCost + " Coins") + ")";
            Color btnColor = list[i].bodyColor;

            RuntimeUIFactory.CreateButton(panel, "Veh_" + i, label, 28, btnColor, Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -120 - i * 105), new Vector2(780, 85),
                () =>
                {
                    if (menuUI != null) menuUI.SelectVehicle(id);
                    UpdateShowroomVehicle(id);
                });
        }

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 32, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(300, 70),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildSettingsPanel(Transform root)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "SettingsPanel", new Color(0.06f, 0.1f, 0.2f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 520));

        RuntimeUIFactory.CreateText(panel, "Header", "SETTINGS", 46,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 70));

        RuntimeUIFactory.CreateToggle(panel, "SoundToggle", "SOUND ON / OFF",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(520, 80),
            GameManager.Instance == null || GameManager.Instance.SoundEnabled,
            (val) =>
            {
                if (GameManager.Instance != null) GameManager.Instance.SetSound(val);
                if (SoundSynth.Instance != null) SoundSynth.Instance.RefreshState();
            });

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 32, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(300, 70),
            () => menuUI.CloseAllPanels());

        return panel.gameObject;
    }

    GameObject BuildGaragePanel(Transform root, Text vehicleInfo)
    {
        RectTransform panel = RuntimeUIFactory.CreatePanel(root, "GaragePanel", new Color(0.06f, 0.1f, 0.2f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820, 560));

        RuntimeUIFactory.CreateText(panel, "Header", "GARAGE", 46,
            new Color(1f, 0.9f, 0.2f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 70));

        RuntimeUIFactory.CreateText(panel, "GarageInfo", "Your selected vehicle is on display!", 30,
            Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(720, 100));

        RuntimeUIFactory.CreateButton(panel, "Close", "CLOSE", 32, new Color(0.5f, 0.2f, 0.2f), Color.white,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(300, 70),
            () => menuUI.CloseAllPanels());

        var helper = panel.gameObject.AddComponent<GaragePanelHelper>();
        return panel.gameObject;
    }

    void UpdateShowroomVehicle(string id)
    {
        if (showroomVehicle != null)
            Destroy(showroomVehicle.gameObject);

        VehicleInfo info = VehicleCatalog.Get(id);
        GameObject veh = ProceduralVehicleBuilder.BuildVehicle(info, new Vector3(0f, 0.3f, 0f), Quaternion.Euler(0f, 35f, 0f), false);
        showroomVehicle = veh.transform;

        AIVehicle ai = veh.GetComponent<AIVehicle>();
        if (ai != null) Destroy(ai);
        Rigidbody rb = veh.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    void Update()
    {
        if (showroomVehicle != null)
        {
            showcaseAngle += Time.deltaTime * 25f;
            showroomVehicle.rotation = Quaternion.Euler(0f, showcaseAngle, 0f);
        }
    }

    static void ApplyColor(GameObject go, Color color)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (r == null) return;
        Material mat = new Material(ProceduralVehicleBuilder.GetSafeShader());
        mat.color = color;
        r.material = mat;
    }

    static void AddOutline(Text txt, Color outlineColor)
    {
        var outline = txt.gameObject.AddComponent<Outline>();
        outline.effectColor = outlineColor;
        outline.effectDistance = new Vector2(3f, -3f);
    }
}

public class GaragePanelHelper : MonoBehaviour
{
    public void Refresh(Text info, Transform vehicle)
    {
        if (info != null && GameManager.Instance != null)
        {
            VehicleInfo vi = VehicleCatalog.Get(GameManager.Instance.SelectedVehicle);
            info.text = vi.displayName + "\nSpeed: " + vi.maxSpeed + "  Handling: " + vi.handling;
        }
    }
}
