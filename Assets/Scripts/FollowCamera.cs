using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -8);
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 position = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position, position, smoothSpeed * Time.deltaTime
        );
        transform.LookAt(target);
    }
}
