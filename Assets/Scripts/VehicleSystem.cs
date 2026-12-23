using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public WheelCollider frontLeft, frontRight, backLeft, backRight;
    public Transform frontLeftMesh, frontRightMesh, backLeftMesh, backRightMesh;

    public float maxMotorTorque = 2000f;
    public float maxBrakeTorque = 5000f;
    public float maxSteerAngle = 30f;
    public float maxSpeed = 32f;
    public float boostMultiplier = 1.75f;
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
    Transform flameL, flameR;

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

        flameL = transform.Find("BoostFlameL");
        flameR = transform.Find("BoostFlameR");
        SetFlames(false);
    }

    void SetFlames(bool on)
    {
        if (flameL != null) flameL.gameObject.SetActive(on);
        if (flameR != null) flameR.gameObject.SetActive(on);
    }

    void Update()
    {
        if (boostCooldownTimer > 0f) boostCooldownTimer -= Time.deltaTime;

        if (boosting)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f) { boosting = false; boostCooldownTimer = boostCooldown; SetFlames(false); }

            float s = 0.85f + Mathf.Sin(Time.time * 40f) * 0.25f;
            if (flameL != null) flameL.localScale = new Vector3(0.35f, 0.35f, 1.4f * s);
            if (flameR != null) flameR.localScale = new Vector3(0.35f, 0.35f, 1.4f * s);
        }

        if (boostRequested && !boosting && boostCooldownTimer <= 0f)
        {
            boosting = true;
            boostTimer = boostDuration;
            SetFlames(true);
            if (SoundSynth.Instance) SoundSynth.Instance.PlayBoost();
        }
        boostRequested = false;

        if (jumpRequested && canJump) DoJump();
        jumpRequested = false;

        if (isPlayer && SoundSynth.Instance)
            SoundSynth.Instance.SetEnginePitch(CurrentSpeedKmh / Mathf.Max(1f, maxSpeed * 3.6f));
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
