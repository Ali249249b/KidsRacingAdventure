using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouchControls : MonoBehaviour
{
    public VehicleController vehicle;
    public Button leftBtn, rightBtn, accelBtn, brakeBtn, jumpBtn, boostBtn;

    bool leftDown, rightDown, accelDown, brakeDown;

    public void BindButtons(Button left, Button right, Button accel, Button brake, Button jump, Button boost)
    {
        leftBtn = left;
        rightBtn = right;
        accelBtn = accel;
        brakeBtn = brake;
        jumpBtn = jump;
        boostBtn = boost;

        WireHold(leftBtn, () => leftDown = true, () => leftDown = false);
        WireHold(rightBtn, () => rightDown = true, () => rightDown = false);
        WireHold(accelBtn, () => accelDown = true, () => accelDown = false);
        WireHold(brakeBtn, () => brakeDown = true, () => brakeDown = false);

        if (jumpBtn != null)
            jumpBtn.onClick.AddListener(() => { if (vehicle != null) vehicle.jumpRequested = true; });
        if (boostBtn != null)
            boostBtn.onClick.AddListener(() => { if (vehicle != null) vehicle.boostRequested = true; });
    }

    void WireHold(Button btn, UnityEngine.Events.UnityAction onDown, UnityEngine.Events.UnityAction onUp)
    {
        if (btn == null) return;
        EventTrigger trigger = btn.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = btn.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        down.callback.AddListener(_ => onDown());
        trigger.triggers.Add(down);

        EventTrigger.Entry up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        up.callback.AddListener(_ => onUp());
        trigger.triggers.Add(up);

        EventTrigger.Entry exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => onUp());
        trigger.triggers.Add(exit);
    }

    void Update()
    {
        if (vehicle == null)
        {
            VehicleController[] all = FindObjectsOfType<VehicleController>();
            foreach (var v in all)
            {
                if (v != null && v.isPlayer) { vehicle = v; break; }
            }
        }
        if (vehicle == null) return;

        float steer = 0f;
        if (leftDown) steer -= 1f;
        if (rightDown) steer += 1f;
        vehicle.steerInput = steer;
        vehicle.accelInput = accelDown ? 1f : 0f;
        vehicle.brakeInput = brakeDown ? 1f : 0f;

        if (boostBtn != null && boostBtn.image != null)
        {
            Color c = boostBtn.image.color;
            c.a = vehicle.BoostReady ? 1f : 0.45f;
            boostBtn.image.color = c;
        }
    }
}
