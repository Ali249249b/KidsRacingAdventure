using UnityEngine;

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
