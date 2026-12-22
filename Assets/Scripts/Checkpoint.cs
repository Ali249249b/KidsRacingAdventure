using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public RaceManager raceManager;
    bool passed;

    void OnTriggerEnter(Collider other)
    {
        if (passed) return;
        var v = other.GetComponentInParent<VehicleController>();
        if (v != null && v.isPlayer)
        {
            passed = true;
            if (raceManager == null) raceManager = FindObjectOfType<RaceManager>();
            if (raceManager != null) raceManager.PassCheckpoint();
        }
    }
}
