using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 140f;
    public float bobSpeed = 2.5f;
    public float bobHeight = 0.25f;
    public int value = 1;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    void OnTriggerEnter(Collider other)
    {
        var v = other.GetComponentInParent<VehicleController>();
        if (v != null && v.isPlayer)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddCoins(value);
            if (SoundSynth.Instance != null)
                SoundSynth.Instance.PlayCoin();
            Destroy(gameObject);
        }
    }
}
