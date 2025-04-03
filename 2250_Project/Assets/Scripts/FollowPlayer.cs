using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 locationOffset = new Vector3(0, 5, -10);
    public float lookAtHeightOffset = 1.5f; // Height above the player to look at

    void Start()
    {
        if (target != null)
        {
            UpdateCameraPosition();
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        UpdateCameraPosition();
    }

    void UpdateCameraPosition()
    {
        // Calculate the desired position based on the player's rotation
        Vector3 desiredPosition = target.position + target.rotation * locationOffset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Calculate the point to look at (slightly above the player)
        Vector3 lookAtPoint = target.position + Vector3.up * lookAtHeightOffset;
        transform.LookAt(lookAtPoint);
    }
}
