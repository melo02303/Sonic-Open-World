using UnityEngine;

public class TailsFollowAI : MonoBehaviour
{
    public Transform target;
    public Vector3 followOffset = new Vector3(-1.5f, 0.5f, -2.2f);
    public float followSpeed = 5f;
    public float catchupDistance = 7f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.TransformPoint(followOffset);
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > catchupDistance) transform.position = Vector3.Lerp(transform.position, desired, 8f * Time.deltaTime);
        else transform.position = Vector3.Lerp(transform.position, desired, followSpeed * Time.deltaTime);

        Vector3 look = target.position - transform.position;
        look.y = 0;
        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 5f * Time.deltaTime);
    }
}
