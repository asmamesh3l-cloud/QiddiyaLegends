using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the Adventure Passport UI panel displayed in the top-right corner.
/// Shows four checkboxes (one per zone). When a stamp is collected, the
/// checkbox turns green and the check mark is filled.
/// Also handles the on-screen collection notification text.
/// </summary>
public class PassportUI : MonoBehaviour
{
    [Header("Passport Title")]
    [Tooltip("Text element displaying 'Adventure Passport' header.")]
    public TMP_Text passportTitle;

    [Header("Zone Check Items")]
    [Tooltip("UI container for the Speed zone checkbox row.")]
    public GameObject speedRow;

    [Tooltip("UI container for the Adventure zone checkbox row.")]
    public GameObject adventureRow;

    [Tooltip("UI container for the Entertainment zone checkbox row.")]
    public GameObject entertainmentRow;

    [Tooltip("UI container for the Exploration zone checkbox row.")]
    public GameObject explorationRow;

    [Header("Colors")]
    [Tooltip("Color for an uncollected stamp checkbox (default state).")]
    public Color uncollectedColor = new Color(0.7f, 0.7f, 0.7f, 1f); // gray

    [Tooltip("Color for a collected stamp checkbox (success state).")]
    public Color collectedColor = new Color(0.2f, 0.8f, 0.3f, 1f); // green

    [Header("Notification")]
    [Tooltip("Text element for the temporary 'Stamp Collected!' notification.")]
    public TMP_Text notificationText;

    /// <summary>
    /// Unity Start — initialize the UI state.
    /// </summary>
    private void Start()
    {
        // Hide the notification text at the start.
        if (notificationText != null)
        {
            notificationText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Marks a specific zone's stamp as collected in the UI.
    /// Changes the checkbox color to green and updates the check mark.
    /// </summary>
    /// <param name="zoneName">The zone whose stamp was collected.</param>
    public void MarkCollected(string zoneName)
    {
        GameObject targetRow = GetRow(zoneName);
        if (targetRow == null)
        {
            Debug.LogWarning($"[PassportUI] No UI row found for zone: {zoneName}");
            return;
        }

        // Find the checkbox image within the row and change its color.
        Image checkbox = targetRow.GetComponentInChildren<Image>();
        if (checkbox != null)
        {
            checkbox.color = collectedColor;
        }

        // Optionally find and enable a check mark child object.
        Transform checkMark = targetRow.transform.Find("CheckMark");
        if (checkMark != null)
        {
            checkMark.gameObject.SetActive(true);
        }

        // Update the zone label text color to green for visual feedback.
        TMP_Text label = targetRow.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            label.color = collectedColor;
        }
    }

    /// <summary>
    /// Returns the UI row GameObject for the given zone name.
    /// </summary>
    private GameObject GetRow(string zoneName)
    {
        switch (zoneName.ToLower())
        {
            case "speed": return speedRow;
            case "adventure": return adventureRow;
            case "entertainment": return entertainmentRow;
            case "exploration": return explorationRow;
            default: return null;
        }
    }

    /// <summary>
    /// Shows a temporary notification message (e.g., "Speed Stamp Collected!").
    /// Uses a coroutine to hide it after the specified duration.
    /// </summary>
    /// <param name="message">The notification text to display.</param>
    /// <param name="duration">How long to show it (seconds).</param>
    public void ShowNotification(string message, float duration)
    {
        if (notificationText == null) return;

        notificationText.text = message;
        notificationText.gameObject.SetActive(true);

        // Start the coroutine to hide after delay.
        StartCoroutine(HideNotificationAfter(duration));
    }

    /// <summary>
    /// Coroutine that hides the notification after a delay.
    /// </summary>
    private System.Collections.IEnumerator HideNotificationAfter(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (notificationText != null)
        {
            notificationText.gameObject.SetActive(false);
        }
    }
}