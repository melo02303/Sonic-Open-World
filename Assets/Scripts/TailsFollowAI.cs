using UnityEngine;

public class TailsFollowAI : MonoBehaviour
{
    public Transform sonic;
    public float followDistance = 3f;
    public float speed = 8f;

    void Update()
    {
        if (sonic == null) return;

        Vector3 target = sonic.position - sonic.forward * followDistance;
        target.y = transform.position.y;

        transform.position = Vector3.Lerp(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        transform.LookAt(sonic);
    }
}
