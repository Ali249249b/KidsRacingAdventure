using UnityEngine;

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
