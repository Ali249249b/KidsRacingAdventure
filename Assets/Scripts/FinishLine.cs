using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public RaceManager raceManager;
    bool crossed;

    void OnTriggerEnter(Collider other)
    {
        if (crossed) return;
        var v = other.GetComponentInParent<VehicleController>();
        if (v != null && v.isPlayer)
        {
            crossed = true;
            if (raceManager == null) raceManager = FindObjectOfType<RaceManager>();
            if (raceManager != null) raceManager.OnFinishLineCrossed();
        }
    }
}
