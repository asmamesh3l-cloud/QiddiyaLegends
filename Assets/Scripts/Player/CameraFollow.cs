using UnityEngine;

/// <summary>
/// Third-person camera that smoothly follows the player from a fixed offset.
/// Attach to the Main Camera and assign the player as the target.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The transform the camera should follow (usually the player).")]
    public Transform target;

    [Header("Offset")]
    [Tooltip("Offset from the player position. Default gives a behind-and-above view.")]
    public Vector3 offset = new Vector3(0f, 6f, -8f);

    [Header("Smoothing")]
    [Tooltip("How quickly the camera catches up to the target (higher = snappier).")]
    public float smoothSpeed = 5f;

    /// <summary>
    /// Unity LateUpdate — runs after the player has moved so the camera
    /// always follows the up-to-date position.
    /// </summary>
    private void LateUpdate()
    {
        if (target == null) return;

        // Desired camera position = player position + offset.
        Vector3 desiredPosition = target.position + offset;

        // Smoothly interpolate from current position to desired position.
        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // Apply the smoothed position.
        transform.position = smoothedPosition;

        // Look at the player so the camera always points at them.
        transform.LookAt(target);
    }
}