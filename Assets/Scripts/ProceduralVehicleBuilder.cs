using UnityEngine;

public static class ProceduralVehicleBuilder
{
    public static GameObject BuildVehicle(VehicleInfo info, Vector3 pos, Quaternion rot, bool isPlayer)
    {
        if (info == null) info = VehicleCatalog.Get("RedCar");

        GameObject root = new GameObject((isPlayer ? "Player_" : "AI_") + info.id);
        root.transform.position = pos;
        root.transform.rotation = rot;

        float sc = Mathf.Max(0.7f, info.scale);
        float wheelRadius = (info.isBike ? 0.36f : 0.42f) * info.wheelSize;
        float wheelWidth = info.isBike ? 0.18f : 0.32f;

        // Wheel X and Z positions
        float halfTrack = (info.isBike ? 0.12f : 0.88f) * sc;
        float frontZ = (info.isBike ? 0.95f : 1.25f) * sc;
        float backZ = (info.isBike ? -0.95f : -1.25f) * sc;
        float chassisY = info.isBike ? 0.55f * sc : 0.68f * sc;

        if (info.isMonster)
            chassisY += 0.25f * sc;

        // Rigidbody
        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.mass = info.isBike ? 350f : 1100f;
        rb.drag = 0.05f;
        rb.angularDrag = 0.6f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.centerOfMass = new Vector3(0f, -0.45f * sc, 0f);

        // Main body collider (raised slightly so it does not scrape road)
        BoxCollider bodyCol = root.AddComponent<BoxCollider>();
        bodyCol.center = new Vector3(0f, chassisY + 0.35f * sc, 0f);
        bodyCol.size = new Vector3(info.isBike ? 0.45f * sc : 1.65f * sc, 0.85f * sc, info.isBike ? 1.8f * sc : 3.1f * sc);

        // Wheels
        WheelCollider fl = CreateWheel(root.transform, "FL", new Vector3(-halfTrack, wheelRadius, frontZ), wheelRadius, wheelWidth);
        WheelCollider fr = CreateWheel(root.transform, "FR", new Vector3(halfTrack, wheelRadius, frontZ), wheelRadius, wheelWidth);
        WheelCollider bl = CreateWheel(root.transform, "BL", new Vector3(-halfTrack, wheelRadius, backZ), wheelRadius, wheelWidth);
        WheelCollider br = CreateWheel(root.transform, "BR", new Vector3(halfTrack, wheelRadius, backZ), wheelRadius, wheelWidth);

        Color wheelColor = new Color(0.12f, 0.12f, 0.14f);
        Transform flMesh = CreateWheelMesh(root.transform, "FL_Mesh", wheelRadius, wheelWidth, wheelColor);
        Transform frMesh = CreateWheelMesh(root.transform, "FR_Mesh", wheelRadius, wheelWidth, wheelColor);
        Transform blMesh = CreateWheelMesh(root.transform, "BL_Mesh", wheelRadius, wheelWidth, wheelColor);
        Transform brMesh = CreateWheelMesh(root.transform, "BR_Mesh", wheelRadius, wheelWidth, wheelColor);

        // Body visuals
        if (info.isBike)
            BuildBikeBody(root.transform, info, sc, chassisY);
        else
            BuildCarBody(root.transform, info, sc, chassisY);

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
            vc.maxMotorTorque = info.isBike ? 1200f * sc : 2000f * sc;
            vc.maxSteerAngle = 30f;
            vc.jumpForce = rb.mass * 5.5f;
        }
        else
        {
            AIVehicle ai = root.AddComponent<AIVehicle>();
            ai.motorTorque = 1400f * sc;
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

    static Transform CreateWheelMesh(Transform parent, string name, float radius, float width, Color color)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        w.name = name;
        w.transform.SetParent(parent, false);
        w.transform.localScale = new Vector3(radius * 2f, width * 0.5f, radius * 2f);
        w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        DestroyCollider(w);
        SetColor(w, color);
        return w.transform;
    }

    static void BuildCarBody(Transform root, VehicleInfo info, float sc, float y)
    {
        GameObject chassis = CreateBox(root, "Chassis", new Vector3(0f, y, 0f), new Vector3(1.7f * sc, 0.52f * sc, 3.3f * sc), info.bodyColor);
        CreateBox(root, "Cabin", new Vector3(0f, y + 0.42f * sc, -0.15f * sc), new Vector3(1.35f * sc, 0.48f * sc, 1.65f * sc), info.accentColor);
        CreateBox(root, "Windshield", new Vector3(0f, y + 0.42f * sc, 0.68f * sc), new Vector3(1.25f * sc, 0.42f * sc, 0.12f * sc), new Color(0.65f, 0.88f, 1f));

        // Bumpers & spoiler
        CreateBox(root, "FrontBumper", new Vector3(0f, y - 0.08f * sc, 1.68f * sc), new Vector3(1.72f * sc, 0.22f * sc, 0.22f * sc), info.accentColor);
        CreateBox(root, "RearBumper", new Vector3(0f, y - 0.08f * sc, -1.68f * sc), new Vector3(1.72f * sc, 0.22f * sc, 0.22f * sc), info.accentColor);
        CreateBox(root, "Spoiler", new Vector3(0f, y + 0.42f * sc, -1.55f * sc), new Vector3(1.55f * sc, 0.08f * sc, 0.35f * sc), info.accentColor);

        // Headlights
        Color lightCol = new Color(1f, 0.95f, 0.55f);
        CreateSphere(root, "HeadlightL", new Vector3(-0.52f * sc, y + 0.05f * sc, 1.66f * sc), Vector3.one * 0.22f * sc, lightCol);
        CreateSphere(root, "HeadlightR", new Vector3(0.52f * sc, y + 0.05f * sc, 1.66f * sc), Vector3.one * 0.22f * sc, lightCol);

        // Taillights
        Color tailCol = new Color(1f, 0.2f, 0.2f);
        CreateBox(root, "TailL", new Vector3(-0.55f * sc, y + 0.05f * sc, -1.68f * sc), new Vector3(0.32f * sc, 0.16f * sc, 0.08f * sc), tailCol);
        CreateBox(root, "TailR", new Vector3(0.55f * sc, y + 0.05f * sc, -1.68f * sc), new Vector3(0.32f * sc, 0.16f * sc, 0.08f * sc), tailCol);

        if (info.isPolice)
        {
            CreateBox(root, "PoliceStripeL", new Vector3(-0.86f * sc, y, 0f), new Vector3(0.05f * sc, 0.36f * sc, 2.8f * sc), new Color(0.1f, 0.35f, 0.9f));
            CreateBox(root, "PoliceStripeR", new Vector3(0.86f * sc, y, 0f), new Vector3(0.05f * sc, 0.36f * sc, 2.8f * sc), new Color(0.1f, 0.35f, 0.9f));
            CreateBox(root, "SirenRed", new Vector3(-0.25f * sc, y + 0.72f * sc, -0.1f * sc), new Vector3(0.35f * sc, 0.16f * sc, 0.22f * sc), new Color(1f, 0.15f, 0.15f));
            CreateBox(root, "SirenBlue", new Vector3(0.25f * sc, y + 0.72f * sc, -0.1f * sc), new Vector3(0.35f * sc, 0.16f * sc, 0.22f * sc), new Color(0.15f, 0.35f, 1f));
        }

        if (info.isMonster)
        {
            CreateBox(root, "RollBar", new Vector3(0f, y + 0.75f * sc, -0.2f * sc), new Vector3(1.2f * sc, 0.14f * sc, 1.0f * sc), new Color(0.15f, 0.15f, 0.15f));
        }

        // Exhaust pipes
        CreateCylinder(root, "ExhaustL", new Vector3(-0.5f * sc, y - 0.18f * sc, -1.72f * sc), new Vector3(0.08f * sc, 0.12f * sc, 0.08f * sc), new Color(0.7f, 0.7f, 0.75f), new Vector3(90f, 0f, 0f));
        CreateCylinder(root, "ExhaustR", new Vector3(0.5f * sc, y - 0.18f * sc, -1.72f * sc), new Vector3(0.08f * sc, 0.12f * sc, 0.08f * sc), new Color(0.7f, 0.7f, 0.75f), new Vector3(90f, 0f, 0f));
    }

    static void BuildBikeBody(Transform root, VehicleInfo info, float sc, float y)
    {
        CreateBox(root, "BikeFrame", new Vector3(0f, y, 0f), new Vector3(0.38f * sc, 0.38f * sc, 1.75f * sc), info.bodyColor);
        CreateBox(root, "FuelTank", new Vector3(0f, y + 0.26f * sc, 0.25f * sc), new Vector3(0.42f * sc, 0.26f * sc, 0.65f * sc), info.bodyColor);
        CreateBox(root, "Seat", new Vector3(0f, y + 0.22f * sc, -0.42f * sc), new Vector3(0.34f * sc, 0.14f * sc, 0.62f * sc), new Color(0.12f, 0.12f, 0.12f));
        CreateBox(root, "Fairing", new Vector3(0f, y + 0.2f * sc, 0.88f * sc), new Vector3(0.4f * sc, 0.36f * sc, 0.35f * sc), info.accentColor);

        // Handlebar
        CreateBox(root, "HandleBar", new Vector3(0f, y + 0.52f * sc, 0.68f * sc), new Vector3(0.88f * sc, 0.07f * sc, 0.07f * sc), new Color(0.2f, 0.2f, 0.2f));
        // Front fork
        CreateBox(root, "ForkL", new Vector3(-0.1f * sc, y + 0.05f * sc, 0.82f * sc), new Vector3(0.06f * sc, 0.6f * sc, 0.08f * sc), new Color(0.75f, 0.75f, 0.8f));
        CreateBox(root, "ForkR", new Vector3(0.1f * sc, y + 0.05f * sc, 0.82f * sc), new Vector3(0.06f * sc, 0.6f * sc, 0.08f * sc), new Color(0.75f, 0.75f, 0.8f));

        // Headlight & taillight
        CreateSphere(root, "BikeHeadlight", new Vector3(0f, y + 0.22f * sc, 1.05f * sc), Vector3.one * 0.18f * sc, new Color(1f, 0.95f, 0.55f));
        CreateBox(root, "BikeTailLight", new Vector3(0f, y + 0.16f * sc, -0.95f * sc), new Vector3(0.2f * sc, 0.1f * sc, 0.08f * sc), new Color(1f, 0.2f, 0.2f));

        // Rider cartoon figure (friendly simple helmeted rider)
        Color riderColor = info.accentColor;
        CreateSphere(root, "RiderTorso", new Vector3(0f, y + 0.48f * sc, -0.1f * sc), new Vector3(0.36f * sc, 0.46f * sc, 0.32f * sc), riderColor);
        CreateSphere(root, "RiderHelmet", new Vector3(0f, y + 0.85f * sc, 0.02f * sc), Vector3.one * 0.32f * sc, info.bodyColor);
        CreateBox(root, "HelmetVisor", new Vector3(0f, y + 0.86f * sc, 0.14f * sc), new Vector3(0.24f * sc, 0.1f * sc, 0.08f * sc), new Color(0.15f, 0.22f, 0.3f));
    }

    static GameObject CreateBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        DestroyCollider(go);
        SetColor(go, color);
        return go;
    }

    static GameObject CreateSphere(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        DestroyCollider(go);
        SetColor(go, color);
        return go;
    }

    static GameObject CreateCylinder(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color, Vector3 localRot)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.transform.localRotation = Quaternion.Euler(localRot);
        DestroyCollider(go);
        SetColor(go, color);
        return go;
    }

    static void DestroyCollider(GameObject go)
    {
        Collider c = go.GetComponent<Collider>();
        if (c != null) Object.Destroy(c);
    }

    static void SetColor(GameObject go, Color color)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (r == null) return;
        Material mat = new Material(GetSafeShader());
        mat.color = color;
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
