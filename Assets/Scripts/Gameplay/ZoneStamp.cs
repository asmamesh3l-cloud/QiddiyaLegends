using UnityEngine;

/// <summary>
/// Attached to each passport stamp collectible in the world.
/// When the player enters the trigger collider:
///   1. Plays a particle effect (collection burst).
///   2. Plays a collection sound.
///   3. Hides the stamp GameObject.
///   4. Notifies the GameManager to register the collection.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ZoneStamp : MonoBehaviour
{
    [Header("Zone Identity")]
    [Tooltip("The name of the zone this stamp belongs to: Speed, Adventure, Entertainment, or Exploration.")]
    public string zoneName = "Speed";

    [Tooltip("Zone index: 0=Speed, 1=Adventure, 2=Entertainment, 3=Exploration.")]
    public int zoneIndex = 0;

    [Header("Effects")]
    [Tooltip("Particle system that plays when the stamp is collected.")]
    public ParticleSystem collectionEffect;

    [Header("Visual")]
    [Tooltip("The visual mesh/renderer to hide after collection.")]
    public GameObject stampVisual;

    // Tracks whether this stamp has already been collected
    // to prevent double-triggering.
    private bool collected = false;

    /// <summary>
    /// Called by Unity when another collider enters this object's trigger.
    /// We check if the entering object is the player.
    /// </summary>
    /// <param name="other">The collider that entered the trigger.</param>
    private void OnTriggerEnter(Collider other)
    {
        // Prevent double collection.
        if (collected) return;

        // Check if the object that entered has the PlayerMovement component
        // (i.e., it's the player).
        if (other.GetComponent<PlayerMovement>() != null)
        {
            CollectStamp();
        }
    }

    /// <summary>
    /// Performs the full collection sequence:
    /// particles, sound, hide visual, notify GameManager.
    /// </summary>
    private void CollectStamp()
    {
        collected = true;

        // 1. Play the particle burst effect at the stamp's position.
        if (collectionEffect != null)
        {
            collectionEffect.transform.parent = null;
            collectionEffect.Play();
            Destroy(collectionEffect.gameObject, collectionEffect.main.duration + 0.5f);
        }

        // 2. Play the cheerful zone-specific melody via SoundManager.
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayStampSound(zoneIndex);
        }

        // 3. Hide the stamp visual.
        if (stampVisual != null)
        {
            stampVisual.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }

        // 4. Notify the GameManager that this stamp was collected.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.CollectStamp(zoneName, zoneIndex);
        }
        else
        {
            Debug.LogError("[ZoneStamp] GameManager.Instance is null! Is the GameManager in the scene?");
        }

        Debug.Log($"[ZoneStamp] {zoneName} stamp collected!");
    }
}