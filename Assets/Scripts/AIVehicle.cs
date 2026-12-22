using UnityEngine;
using System.Collections.Generic;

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
            fl = wheels[0];
            fr = wheels[1];
            bl = wheels[2];
            br = wheels[3];
        }

        if (waypoints == null || waypoints.Length == 0)
            GenerateWaypoints();
    }

    void GenerateWaypoints()
    {
        var list = new List<Transform>();
        Vector3 pos = transform.position + transform.forward * 25f;
        for (int i = 0; i < 30; i++)
        {
            var g = new GameObject("AI_WP_" + i);
            g.transform.position = pos;
            list.Add(g.transform);
            pos += transform.forward * 22f;
        }
        waypoints = list.ToArray();
    }

    void FixedUpdate()
    {
        if (fl == null || fr == null || bl == null || br == null) return;
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypoint];
        if (target == null)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            return;
        }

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
