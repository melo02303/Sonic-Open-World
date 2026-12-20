using UnityEngine;

public class RingPickup : MonoBehaviour
{
    public float spinSpeed = 120f;
    void Update() { transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World); }
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<SonicPlayerController>())
            Destroy(gameObject);
    }
}
