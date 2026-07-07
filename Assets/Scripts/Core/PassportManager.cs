using UnityEngine;

/// <summary>
/// Manages passport stamp state and bridges between gameplay (ZoneStamp)
/// and the UI (PassportUI). Also handles on-screen collection notifications
/// with praise messages for fast completion.
/// </summary>
public class PassportManager : MonoBehaviour
{
    // ─── Singleton Pattern ───────────────────────────────────────────
    public static PassportManager Instance { get; private set; }

    [Header("UI Reference")]
    [Tooltip("Reference to the PassportUI component that renders the passport panel.")]
    public PassportUI passportUI;

    [Header("Notification")]
    [Tooltip("Canvas group / panel shown when a stamp is collected (optional).")]
    public GameObject notificationPanel;

    [Tooltip("How long the notification stays visible (seconds).")]
    public float notificationDuration = 2.5f;

    /// <summary>
    /// Unity Awake — enforce the singleton pattern.
    /// </summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// Called by GameManager after a stamp is collected.
    /// Updates the UI and shows a notification (with praise) to the player.
    /// </summary>
    /// <param name="zoneName">The zone whose stamp was just collected.</param>
    /// <param name="notificationMessage">The full notification message including praise.</param>
    public void RefreshUI(string zoneName, string notificationMessage = null)
    {
        // Update the passport checklist (turn checkbox green, etc.)
        if (passportUI != null)
        {
            passportUI.MarkCollected(zoneName);
        }
        else
        {
            Debug.LogWarning("[PassportManager] passportUI is not assigned in the Inspector.");
        }

        // Show the on-screen notification.
        if (string.IsNullOrEmpty(notificationMessage))
        {
            ShowNotification(zoneName);
        }
        else
        {
            ShowCustomNotification(notificationMessage);
        }
    }

    /// <summary>
    /// Displays a default notification like "Speed Stamp Collected!".
    /// </summary>
    private void ShowNotification(string zoneName)
    {
        string message = $"{Capitalize(zoneName)} Stamp Collected!";
        ShowCustomNotification(message);
    }

    /// <summary>
    /// Displays a custom notification message (with praise for fast completion).
    /// </summary>
    private void ShowCustomNotification(string message)
    {
        if (passportUI != null)
        {
            passportUI.ShowNotification(message, notificationDuration);
        }
    }

    /// <summary>
    /// Capitalizes the first letter of a string.
    /// </summary>
    private string Capitalize(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return char.ToUpper(input[0]) + input.Substring(1).ToLower();
    }
}