using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // assign Player here
    public Vector3 offset = new Vector3(0f, 6f, -6f);
    public float followSpeed = 5f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);
        transform.LookAt(target.position);
    }
}
