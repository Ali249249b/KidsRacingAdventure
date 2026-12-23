using UnityEngine;

public static class ProceduralVehicleBuilder
{
    public static GameObject BuildVehicle(VehicleInfo info, Vector3 pos, Quaternion rot, bool isPlayer)
    {
        if (info == null) info = VehicleCatalog.Get("RedCar");

        GameObject root = new GameObject((isPlayer ? "Player_" : "AI_") + info.id);
        root.transform.position = pos;
        root.transform.rotation = rot;

        float sc = Mathf.Max(0.75f, info.scale);
        float wheelRadius = (info.isBike ? 0.36f : 0.42f) * info.wheelSize;
        float wheelWidth = info.isBike ? 0.18f : 0.32f;

        float halfTrack = (info.isBike ? 0.14f : 0.88f) * sc;
        float frontZ = (info.isBike ? 0.98f : 1.28f) * sc;
        float backZ = (info.isBike ? -0.98f : -1.28f) * sc;
        float chassisY = (info.isBike ? 0.56f : 0.68f) * sc;
        if (info.isMonster) chassisY += 0.26f * sc;

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.mass = info.isBike ? 350f : 1100f;
        rb.drag = 0.05f;
        rb.angularDrag = 0.6f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.centerOfMass = new Vector3(0f, -0.42f * sc, 0f);

        BoxCollider bodyCol = root.AddComponent<BoxCollider>();
        bodyCol.center = new Vector3(0f, chassisY + 0.35f * sc, 0f);
        bodyCol.size = info.isBike
            ? new Vector3(0.45f * sc, 0.85f * sc, 1.85f * sc)
            : new Vector3(1.65f * sc, 0.85f * sc, 3.15f * sc);

        WheelCollider fl = CreateWheel(root.transform, "FL", new Vector3(-halfTrack, wheelRadius, frontZ), wheelRadius, wheelWidth);
        WheelCollider fr = CreateWheel(root.transform, "FR", new Vector3(halfTrack, wheelRadius, frontZ), wheelRadius, wheelWidth);
        WheelCollider bl = CreateWheel(root.transform, "BL", new Vector3(-halfTrack, wheelRadius, backZ), wheelRadius, wheelWidth);
        WheelCollider br = CreateWheel(root.transform, "BR", new Vector3(halfTrack, wheelRadius, backZ), wheelRadius, wheelWidth);

        Color tireCol = new Color(0.1f, 0.1f, 0.12f);
        Color rimCol = info.isMonster ? new Color(1f, 0.85f, 0.2f) : new Color(0.85f, 0.88f, 0.92f);

        Transform flMesh = CreateWheelMesh(root.transform, "FL_Mesh", wheelRadius, wheelWidth, tireCol, rimCol, sc);
        Transform frMesh = CreateWheelMesh(root.transform, "FR_Mesh", wheelRadius, wheelWidth, tireCol, rimCol, sc);
        Transform blMesh = CreateWheelMesh(root.transform, "BL_Mesh", wheelRadius, wheelWidth, tireCol, rimCol, sc);
        Transform brMesh = CreateWheelMesh(root.transform, "BR_Mesh", wheelRadius, wheelWidth, tireCol, rimCol, sc);

        if (info.isBike)
            BuildBikeBody(root.transform, info, sc, chassisY, wheelRadius);
        else
            BuildCarBody(root.transform, info, sc, chassisY, wheelRadius);

        // Nitro flames
        CreateNitroFlame(root.transform, "BoostFlameL", new Vector3(-0.35f * sc, chassisY - 0.12f * sc, (info.isBike ? -1.15f : -1.72f) * sc), new Color(0.2f, 0.85f, 1f));
        CreateNitroFlame(root.transform, "BoostFlameR", new Vector3(0.35f * sc, chassisY - 0.12f * sc, (info.isBike ? -1.15f : -1.72f) * sc), new Color(1f, 0.55f, 0.1f));

        if (isPlayer)
        {
            VehicleController vc = root.AddComponent<VehicleController>();
            vc.frontLeft = fl;
            vc.frontRight = fr;
            vc.backLeft = bl;
            vc.backRight = br;
            vc.frontLeftMesh = flMesh;
            vc.frontRightMesh = frMesh;
            vc.backLeftMesh = blMesh;
            vc.backRightMesh = brMesh;
            vc.isPlayer = true;
            vc.maxSpeed = info.maxSpeed;
            vc.maxMotorTorque = info.isBike ? 1250f * sc : 2100f * sc;
            vc.maxSteerAngle = 30f;
            vc.jumpForce = rb.mass * 5.8f;
        }
        else
        {
            AIVehicle ai = root.AddComponent<AIVehicle>();
            ai.motorTorque = 1450f * sc;
            ai.maxSpeed = info.maxSpeed;
        }

        return root;
    }

    static WheelCollider CreateWheel(Transform parent, string name, Vector3 localPos, float radius, float width)
    {
        GameObject w = new GameObject(name + "_WC");
        w.transform.SetParent(parent, false);
        w.transform.localPosition = localPos;

        WheelCollider wc = w.AddComponent<WheelCollider>();
        wc.radius = radius;
        wc.wheelDampingRate = 0.25f;
        wc.suspensionDistance = 0.25f;
        wc.forceAppPointDistance = 0.1f;
        wc.mass = 25f;

        JointSpring spring = wc.suspensionSpring;
        spring.spring = 35000f;
        spring.damper = 4500f;
        spring.targetPosition = 0.5f;
        wc.suspensionSpring = spring;

        WheelFrictionCurve forward = wc.forwardFriction;
        forward.extremumSlip = 0.35f;
        forward.extremumValue = 1.4f;
        forward.asymptoteSlip = 0.8f;
        forward.asymptoteValue = 1.0f;
        wc.forwardFriction = forward;

        WheelFrictionCurve sideways = wc.sidewaysFriction;
        sideways.extremumSlip = 0.25f;
        sideways.extremumValue = 1.2f;
        sideways.asymptoteSlip = 0.6f;
        sideways.asymptoteValue = 0.85f;
        wc.sidewaysFriction = sideways;

        return wc;
    }

    static Transform CreateWheelMesh(Transform parent, string name, float radius, float width, Color tireCol, Color rimCol, float sc)
    {
        GameObject w = new GameObject(name);
        w.transform.SetParent(parent, false);

        GameObject tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tire.name = "Tire";
        tire.transform.SetParent(w.transform, false);
        tire.transform.localScale = new Vector3(radius * 2f, width * 0.5f, radius * 2f);
        tire.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        DestroyCollider(tire);
        SetColor(tire, tireCol);

        // Hubcap / rim
        GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rim.name = "Rim";
        rim.transform.SetParent(w.transform, false);
        rim.transform.localScale = new Vector3(radius * 1.15f, width * 0.53f, radius * 1.15f);
        rim.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        DestroyCollider(rim);
        SetColor(rim, rimCol);

        // Spokes so rotation is clearly visible
        for (int i = 0; i < 2; i++)
        {
            GameObject spoke = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spoke.name = "Spoke" + i;
            spoke.transform.SetParent(w.transform, false);
            spoke.transform.localScale = new Vector3(radius * 1.75f, width * 0.56f, radius * 0.16f);
            spoke.transform.localRotation = Quaternion.Euler(i * 90f, 0f, 0f);
            DestroyCollider(spoke);
            SetColor(spoke, tireCol);
        }

        return w.transform;
    }

    static void BuildCarBody(Transform root, VehicleInfo info, float sc, float y, float wheelR)
    {
        Color body = info.bodyColor;
        Color accent = info.accentColor;

        // Main chassis
        CreateBox(root, "Chassis", new Vector3(0f, y, 0f), new Vector3(1.72f * sc, 0.50f * sc, 3.25f * sc), body);
        // Side skirts
        CreateBox(root, "SkirtL", new Vector3(-0.88f * sc, y - 0.16f * sc, 0f), new Vector3(0.08f * sc, 0.20f * sc, 2.6f * sc), accent);
        CreateBox(root, "SkirtR", new Vector3(0.88f * sc, y - 0.16f * sc, 0f), new Vector3(0.08f * sc, 0.20f * sc, 2.6f * sc), accent);
        // Cabin & glass
        CreateBox(root, "Cabin", new Vector3(0f, y + 0.42f * sc, -0.18f * sc), new Vector3(1.36f * sc, 0.46f * sc, 1.62f * sc), accent);
        CreateBox(root, "Windshield", new Vector3(0f, y + 0.44f * sc, 0.66f * sc), new Vector3(1.24f * sc, 0.40f * sc, 0.12f * sc), new Color(0.6f, 0.88f, 1f));
        CreateBox(root, "RearGlass", new Vector3(0f, y + 0.44f * sc, -1.00f * sc), new Vector3(1.2f * sc, 0.36f * sc, 0.12f * sc), new Color(0.55f, 0.8f, 0.95f));
        CreateBox(root, "SideGlassL", new Vector3(-0.69f * sc, y + 0.44f * sc, -0.18f * sc), new Vector3(0.06f * sc, 0.32f * sc, 1.2f * sc), new Color(0.6f, 0.88f, 1f));
        CreateBox(root, "SideGlassR", new Vector3(0.69f * sc, y + 0.44f * sc, -0.18f * sc), new Vector3(0.06f * sc, 0.32f * sc, 1.2f * sc), new Color(0.6f, 0.88f, 1f));

        // Bumpers & spoiler
        CreateBox(root, "FrontBumper", new Vector3(0f, y - 0.10f * sc, 1.66f * sc), new Vector3(1.76f * sc, 0.22f * sc, 0.22f * sc), accent);
        CreateBox(root, "RearBumper", new Vector3(0f, y - 0.10f * sc, -1.66f * sc), new Vector3(1.76f * sc, 0.22f * sc, 0.22f * sc), accent);
        CreateBox(root, "SpoilerPostL", new Vector3(-0.55f * sc, y + 0.30f * sc, -1.50f * sc), new Vector3(0.08f * sc, 0.28f * sc, 0.12f * sc), accent);
        CreateBox(root, "SpoilerPostR", new Vector3(0.55f * sc, y + 0.30f * sc, -1.50f * sc), new Vector3(0.08f * sc, 0.28f * sc, 0.12f * sc), accent);
        CreateBox(root, "Spoiler", new Vector3(0f, y + 0.45f * sc, -1.52f * sc), new Vector3(1.58f * sc, 0.08f * sc, 0.38f * sc), accent);

        // Headlights (glowing)
        Color headCol = new Color(1f, 0.96f, 0.65f);
        CreateSphere(root, "HeadlightL", new Vector3(-0.52f * sc, y + 0.04f * sc, 1.64f * sc), Vector3.one * 0.24f * sc, headCol, true);
        CreateSphere(root, "HeadlightR", new Vector3(0.52f * sc, y + 0.04f * sc, 1.64f * sc), Vector3.one * 0.24f * sc, headCol, true);

        // Taillights
        Color tailCol = new Color(1f, 0.15f, 0.15f);
        CreateBox(root, "TailL", new Vector3(-0.56f * sc, y + 0.04f * sc, -1.66f * sc), new Vector3(0.32f * sc, 0.15f * sc, 0.08f * sc), tailCol, true);
        CreateBox(root, "TailR", new Vector3(0.56f * sc, y + 0.04f * sc, -1.66f * sc), new Vector3(0.32f * sc, 0.15f * sc, 0.08f * sc), tailCol, true);

        // Wheel arches
        CreateBox(root, "ArchFL", new Vector3(-0.86f * sc, y + 0.05f, 1.28f * sc), new Vector3(0.14f * sc, 0.28f * sc, wheelR * 2.2f), body);
        CreateBox(root, "ArchFR", new Vector3(0.86f * sc, y + 0.05f, 1.28f * sc), new Vector3(0.14f * sc, 0.28f * sc, wheelR * 2.2f), body);
        CreateBox(root, "ArchBL", new Vector3(-0.86f * sc, y + 0.05f, -1.28f * sc), new Vector3(0.14f * sc, 0.28f * sc, wheelR * 2.2f), body);
        CreateBox(root, "ArchBR", new Vector3(0.86f * sc, y + 0.05f, -1.28f * sc), new Vector3(0.14f * sc, 0.28f * sc, wheelR * 2.2f), body);

        if (info.isPolice)
        {
            CreateBox(root, "StripeL", new Vector3(-0.87f * sc, y, 0f), new Vector3(0.05f * sc, 0.36f * sc, 2.85f * sc), accent);
            CreateBox(root, "StripeR", new Vector3(0.87f * sc, y, 0f), new Vector3(0.05f * sc, 0.36f * sc, 2.85f * sc), accent);
            CreateBox(root, "SirenRed", new Vector3(-0.25f * sc, y + 0.72f * sc, -0.1f * sc), new Vector3(0.35f * sc, 0.16f * sc, 0.22f * sc), new Color(1f, 0.15f, 0.15f), true);
            CreateBox(root, "SirenBlue", new Vector3(0.25f * sc, y + 0.72f * sc, -0.1f * sc), new Vector3(0.35f * sc, 0.16f * sc, 0.22f * sc), new Color(0.15f, 0.35f, 1f), true);
        }

        if (info.isMonster)
        {
            CreateBox(root, "RollBarTop", new Vector3(0f, y + 0.78f * sc, -0.2f * sc), new Vector3(1.25f * sc, 0.14f * sc, 1.05f * sc), new Color(0.15f, 0.15f, 0.15f));
            CreateBox(root, "RollBarL", new Vector3(-0.58f * sc, y + 0.55f * sc, -0.2f * sc), new Vector3(0.1f * sc, 0.5f * sc, 0.1f * sc), new Color(0.15f, 0.15f, 0.15f));
            CreateBox(root, "RollBarR", new Vector3(0.58f * sc, y + 0.55f * sc, -0.2f * sc), new Vector3(0.1f * sc, 0.5f * sc, 0.1f * sc), new Color(0.15f, 0.15f, 0.15f));
        }

        // Exhausts
        CreateCylinder(root, "ExhaustL", new Vector3(-0.48f * sc, y - 0.16f * sc, -1.70f * sc), new Vector3(0.09f * sc, 0.14f * sc, 0.09f * sc), new Color(0.75f, 0.78f, 0.82f), new Vector3(90f, 0f, 0f));
        CreateCylinder(root, "ExhaustR", new Vector3(0.48f * sc, y - 0.16f * sc, -1.70f * sc), new Vector3(0.09f * sc, 0.14f * sc, 0.09f * sc), new Color(0.75f, 0.78f, 0.82f), new Vector3(90f, 0f, 0f));
    }

    static void BuildBikeBody(Transform root, VehicleInfo info, float sc, float y, float wheelR)
    {
        Color body = info.bodyColor;
        Color accent = info.accentColor;

        CreateBox(root, "Frame", new Vector3(0f, y, 0f), new Vector3(0.36f * sc, 0.36f * sc, 1.72f * sc), body);
        CreateBox(root, "Tank", new Vector3(0f, y + 0.26f * sc, 0.24f * sc), new Vector3(0.44f * sc, 0.26f * sc, 0.68f * sc), body);
        CreateBox(root, "Seat", new Vector3(0f, y + 0.22f * sc, -0.44f * sc), new Vector3(0.34f * sc, 0.14f * sc, 0.62f * sc), new Color(0.1f, 0.1f, 0.1f));
        CreateBox(root, "Fairing", new Vector3(0f, y + 0.20f * sc, 0.88f * sc), new Vector3(0.42f * sc, 0.36f * sc, 0.36f * sc), accent);

        // Handlebar & fork
        CreateBox(root, "HandleBar", new Vector3(0f, y + 0.54f * sc, 0.68f * sc), new Vector3(0.86f * sc, 0.07f * sc, 0.07f * sc), new Color(0.18f, 0.18f, 0.18f));
        CreateBox(root, "ForkL", new Vector3(-0.12f * sc, y + 0.04f * sc, 0.84f * sc), new Vector3(0.06f * sc, 0.62f * sc, 0.08f * sc), new Color(0.78f, 0.8f, 0.85f));
        CreateBox(root, "ForkR", new Vector3(0.12f * sc, y + 0.04f * sc, 0.84f * sc), new Vector3(0.06f * sc, 0.62f * sc, 0.08f * sc), new Color(0.78f, 0.8f, 0.85f));
        // Front fender & rear fender
        CreateBox(root, "FrontFender", new Vector3(0f, wheelR * 2f + 0.05f * sc, 0.96f * sc), new Vector3(0.22f * sc, 0.08f * sc, 0.65f * sc), accent);
        CreateBox(root, "RearFender", new Vector3(0f, wheelR * 2f + 0.05f * sc, -0.96f * sc), new Vector3(0.22f * sc, 0.08f * sc, 0.55f * sc), accent);

        // Lights
        CreateSphere(root, "Headlight", new Vector3(0f, y + 0.22f * sc, 1.06f * sc), Vector3.one * 0.20f * sc, new Color(1f, 0.96f, 0.65f), true);
        CreateBox(root, "TailLight", new Vector3(0f, y + 0.16f * sc, -0.96f * sc), new Vector3(0.22f * sc, 0.10f * sc, 0.08f * sc), new Color(1f, 0.15f, 0.15f), true);

        // Rider
        CreateSphere(root, "RiderTorso", new Vector3(0f, y + 0.50f * sc, -0.08f * sc), new Vector3(0.36f * sc, 0.48f * sc, 0.32f * sc), accent);
        CreateBox(root, "RiderArmL", new Vector3(-0.22f * sc, y + 0.52f * sc, 0.30f * sc), new Vector3(0.09f * sc, 0.09f * sc, 0.55f * sc), accent);
        CreateBox(root, "RiderArmR", new Vector3(0.22f * sc, y + 0.52f * sc, 0.30f * sc), new Vector3(0.09f * sc, 0.09f * sc, 0.55f * sc), accent);
        CreateSphere(root, "RiderHelmet", new Vector3(0f, y + 0.88f * sc, 0.02f * sc), Vector3.one * 0.32f * sc, body);
        CreateBox(root, "HelmetVisor", new Vector3(0f, y + 0.88f * sc, 0.15f * sc), new Vector3(0.24f * sc, 0.10f * sc, 0.08f * sc), new Color(0.12f, 0.2f, 0.32f));
    }

    static void CreateNitroFlame(Transform parent, string name, Vector3 pos, Color color)
    {
        GameObject flame = new GameObject(name);
        flame.transform.SetParent(parent, false);
        flame.transform.localPosition = pos;

        GameObject cone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cone.transform.SetParent(flame.transform, false);
        cone.transform.localScale = new Vector3(0.35f, 0.35f, 1.4f);
        DestroyCollider(cone);
        Renderer r = cone.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = new Material(GetSafeShader());
            m.color = color;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 2.5f);
            r.material = m;
        }
        flame.SetActive(false);
    }

    static GameObject CreateBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color, bool emission = false)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        DestroyCollider(go);
        SetColor(go, color, emission);
        return go;
    }

    static GameObject CreateSphere(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color, bool emission = false)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        DestroyCollider(go);
        SetColor(go, color, emission);
        return go;
    }

    static GameObject CreateCylinder(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color, Vector3 localRot, bool emission = false)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.transform.localRotation = Quaternion.Euler(localRot);
        DestroyCollider(go);
        SetColor(go, color, emission);
        return go;
    }

    static void DestroyCollider(GameObject go)
    {
        Collider c = go.GetComponent<Collider>();
        if (c != null) Object.Destroy(c);
    }

    static void SetColor(GameObject go, Color color, bool emission = false)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (r == null) return;
        Material mat = new Material(GetSafeShader());
        mat.color = color;
        if (emission)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2.2f);
        }
        r.material = mat;
    }

    public static Shader GetSafeShader()
    {
        Shader s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Legacy Shaders/Diffuse");
        if (s == null) s = Shader.Find("Sprites/Default");
        return s;
    }
}
