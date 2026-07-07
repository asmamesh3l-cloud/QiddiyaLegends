using UnityEngine;

/// <summary>
/// Bobs a GameObject up and down smoothly using a sine wave.
/// Used for collectible stamps to make them visually pop.
/// Attach to the stamp visual child object.
/// </summary>
public class BobbingEffect : MonoBehaviour
{
    [Tooltip("How high the object bobs (units).")]
    public float amplitude = 0.3f;

    [Tooltip("How fast the object bobs (cycles per second).")]
    public float frequency = 1.5f;

    // Starting position of the object.
    private Vector3 startPos;

    /// <summary>
    /// Unity Start — record the initial position.
    /// </summary>
    private void Start()
    {
        startPos = transform.localPosition;
    }

    /// <summary>
    /// Unity Update — apply the bobbing offset.
    /// </summary>
    private void Update()
    {
        float yOffset = Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * amplitude;
        transform.localPosition = startPos + new Vector3(0f, yOffset, 0f);
    }
}