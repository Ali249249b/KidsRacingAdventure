using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public WheelCollider frontLeft, frontRight, backLeft, backRight;
    public Transform frontLeftMesh, frontRightMesh, backLeftMesh, backRightMesh;

    public float maxMotorTorque = 2000f;
    public float maxBrakeTorque = 5000f;
    public float maxSteerAngle = 30f;
    public float maxSpeed = 32f;
    public float boostMultiplier = 1.7f;
    public float boostDuration = 2f;
    public float boostCooldown = 5f;
    public float jumpForce = 8000f;
    public float downforce = 100f;
    public Vector3 centerOfMass = new Vector3(0, -0.4f, 0);

    [Range(-1, 1)] public float steerInput;
    [Range(0, 1)] public float accelInput;
    [Range(0, 1)] public float brakeInput;
    public bool jumpRequested;
    public bool boostRequested;
    public bool isPlayer = true;

    Rigidbody rb;
    float boostTimer, boostCooldownTimer;
    bool boosting, canJump = true;

    public float CurrentSpeedKmh => rb != null ? rb.velocity.magnitude * 3.6f : 0f;
    public bool IsBoosting => boosting;
    public bool BoostReady => boostCooldownTimer <= 0f && !boosting;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.centerOfMass = centerOfMass;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }
    }

    void Update()
    {
        if (boostCooldownTimer > 0f) boostCooldownTimer -= Time.deltaTime;

        if (boosting)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f) { boosting = false; boostCooldownTimer = boostCooldown; }
        }

        if (boostRequested && !boosting && boostCooldownTimer <= 0f)
        {
            boosting = true;
            boostTimer = boostDuration;
            if (SoundSynth.Instance) SoundSynth.Instance.PlayBoost();
        }
        boostRequested = false;

        if (jumpRequested && canJump) DoJump();
        jumpRequested = false;

        if (isPlayer && SoundSynth.Instance)
            SoundSynth.Instance.SetEnginePitch(CurrentSpeedKmh / (maxSpeed * 3.6f));
    }

    void FixedUpdate()
    {
        if (rb == null || frontLeft == null || frontRight == null || backLeft == null || backRight == null) return;
        ApplyMotor();
        ApplySteering();
        ApplyBrakes();
        ApplyDownforce();
        UpdateWheelMeshes();
    }

    void ApplyMotor()
    {
        float speed = rb.velocity.magnitude;
        float torque = maxMotorTorque * accelInput;
        if (boosting) torque *= boostMultiplier;
        if (speed > maxSpeed && !boosting) torque = 0f;

        frontLeft.motorTorque = frontRight.motorTorque = backLeft.motorTorque = backRight.motorTorque = torque;
    }

    void ApplySteering()
    {
        float speedFactor = Mathf.Lerp(1f, 0.45f, rb.velocity.magnitude / Mathf.Max(1f, maxSpeed));
        float target = maxSteerAngle * steerInput * speedFactor;
        float rate = 6f * Time.fixedDeltaTime;
        frontLeft.steerAngle = Mathf.Lerp(frontLeft.steerAngle, target, rate);
        frontRight.steerAngle = Mathf.Lerp(frontRight.steerAngle, target, rate);
    }

    void ApplyBrakes()
    {
        float brake = maxBrakeTorque * brakeInput;
        if (accelInput < 0.05f && brakeInput < 0.05f) brake = maxBrakeTorque * 0.08f;
        frontLeft.brakeTorque = frontRight.brakeTorque = backLeft.brakeTorque = backRight.brakeTorque = brake;
    }

    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.velocity.magnitude);
    }

    void UpdateWheelMeshes()
    {
        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(backLeft, backLeftMesh);
        UpdateWheel(backRight, backRightMesh);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        if (mesh == null || col == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }

    void DoJump()
    {
        if (Mathf.Abs(rb.velocity.y) > 1f) return;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        canJump = false;
        if (SoundSynth.Instance) SoundSynth.Instance.PlayJump();
        Invoke(nameof(ResetJump), 0.6f);
    }

    void ResetJump() => canJump = true;

    void OnCollisionEnter(Collision c)
    {
        if (isPlayer && c.relativeVelocity.magnitude > 5f && SoundSynth.Instance)
            SoundSynth.Instance.PlayCrash();
    }
}

[RequireComponent(typeof(Rigidbody))]
public class AIVehicle : MonoBehaviour
{
    public Transform[] waypoints;
    public float motorTorque = 1400f;
    public float maxSteerAngle = 30f;
    public float waypointReach = 8f;
    public float maxSpeed = 20f;
    public float skill = 0.9f;

    WheelCollider fl, fr, bl, br;
    Rigidbody rb;
    int currentWaypoint;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.centerOfMass = new Vector3(0, -0.4f, 0);
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
        var wheels = GetComponentsInChildren<WheelCollider>();
        if (wheels.Length >= 4)
        {
            fl = wheels[0]; fr = wheels[1]; bl = wheels[2]; br = wheels[3];
        }
        if (waypoints == null || waypoints.Length == 0) GenerateWaypoints();
    }

    void GenerateWaypoints()
    {
        var list = new List<Transform>();
        Vector3 pos = transform.position + transform.forward * 25f;
        for (int i = 0; i < 30; i++)
        {
            var g = new GameObject("AI_WP_" + i);
            g.transform.position = pos;
            g.transform.SetParent(null);
            list.Add(g.transform);
            pos += transform.forward * 22f;
        }
        waypoints = list.ToArray();
    }

    void FixedUpdate()
    {
        if (fl == null || waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypoint];
        if (target == null) { currentWaypoint = (currentWaypoint + 1) % waypoints.Length; return; }

        Vector3 local = transform.InverseTransformPoint(target.position);
        float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        float steer = Mathf.Clamp(angle / 45f, -1f, 1f);

        if (Vector3.Distance(transform.position, target.position) < waypointReach)
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;

        float speed = rb != null ? rb.velocity.magnitude : 0f;
        float throttle = speed < maxSpeed * skill ? 1f : 0f;

        fl.steerAngle = steer * maxSteerAngle;
        fr.steerAngle = steer * maxSteerAngle;
        float t = motorTorque * throttle;
        fl.motorTorque = fr.motorTorque = bl.motorTorque = br.motorTorque = t;
    }
}

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4.5f, -8f);
    public float smoothSpeed = 5f;
    public float rotationSpeed = 4f;
    public float lookAtHeight = 1.5f;

    Vector3 velocity;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.TransformPoint(offset);
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, 1f / smoothSpeed);

        Vector3 lookTarget = target.position + Vector3.up * lookAtHeight;
        Vector3 dir = lookTarget - transform.position;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * rotationSpeed);
        }
    }
}
