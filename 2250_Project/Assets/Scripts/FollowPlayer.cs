using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 locationOffset = new Vector3(0, 5, -10);
    public Vector3 rotationOffset = new Vector3(20, 0, 0);

    void Start()
    {
        if (target != null)
        {
            transform.position = target.position + locationOffset;
            transform.rotation = Quaternion.Euler(rotationOffset);
        }
    }



    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + locationOffset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        Quaternion desiredRotation = Quaternion.Euler(rotationOffset);
        transform.rotation = Quaternion.Lerp(transform.rotation, desiredRotation, smoothSpeed);
    }
}
