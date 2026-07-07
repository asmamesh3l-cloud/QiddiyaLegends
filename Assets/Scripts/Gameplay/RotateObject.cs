using UnityEngine;

/// <summary>
/// Slowly rotates a GameObject on the Y axis.
/// Used for decorative elements (e.g., floating passport stamps, stars, lights).
/// Attach to any GameObject and set the rotation speed.
/// </summary>
public class RotateObject : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second.")]
    public float rotationSpeed = 50f;

    [Tooltip("Rotation axis (usually Y for horizontal spin).")]
    public Vector3 rotationAxis = Vector3.up;

    /// <summary>
    /// Unity Update — rotate the object each frame.
    /// </summary>
    private void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}