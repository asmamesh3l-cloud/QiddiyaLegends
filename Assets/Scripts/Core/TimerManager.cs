using UnityEngine;
using TMPro;

/// <summary>
/// Count-up timer that rewards fast completion.
/// Starts at 0 when a challenge begins and counts up.
/// The faster the player collects the stamp, the higher the time bonus.
/// Displays praise messages for quick completion.
/// </summary>
public class TimerManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────────
    public static TimerManager Instance { get; private set; }

    [Header("Timer UI")]
    [Tooltip("TextMeshPro text element showing the elapsed time.")]
    public TMP_Text timerText;

    [Header("Thresholds (seconds)")]
    [Tooltip("Below this time = 'Amazing speed!' praise.")]
    public float fastThreshold = 15f;

    [Tooltip("Below this time = 'Well done!' praise.")]
    public float goodThreshold = 30f;

    [Tooltip("Above this time = no time bonus (max time for bonus).")]
    public float maxBonusTime = 60f;

    // ─── State ────────────────────────────────────────────────────────
    private float elapsedTime = 0f;
    private bool isRunning = false;

    // Current zone index being timed (0=speed, 1=adventure, 2=entertainment, 3=exploration)
    private int currentZoneIndex = -1;

    /// <summary>
    /// Unity Awake — singleton setup.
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
    /// Unity Update — count up while running.
    /// </summary>
    private void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateTimerDisplay();
    }

    /// <summary>
    /// Starts the timer for a new zone challenge.
    /// </summary>
    /// <param name="zoneIndex">0=speed, 1=adventure, 2=entertainment, 3=exploration</param>
    public void StartTimer(int zoneIndex)
    {
        currentZoneIndex = zoneIndex;
        elapsedTime = 0f;
        isRunning = true;
        UpdateTimerDisplay();
    }

    /// <summary>
    /// Stops the timer and returns the elapsed time.
    /// Also calculates the time bonus and returns a praise message.
    /// </summary>
    /// <param name="timeBonus">Output: bonus points based on speed.</param>
    /// <param name="praiseMessage">Output: praise message for fast completion (empty if slow).</param>
    /// <returns>Elapsed time in seconds.</returns>
    public float StopTimer(out int timeBonus, out string praiseMessage)
    {
        isRunning = false;
        float elapsed = elapsedTime;
        int elapsedInt = Mathf.RoundToInt(elapsed);

        // Calculate time bonus: faster = more points (max 120 at 0s, 0 at 60s+)
        timeBonus = Mathf.Max(0, (int)((maxBonusTime - elapsed) * 2f));

        // Determine praise message
        if (elapsedInt <= fastThreshold)
        {
            praiseMessage = "⚡ سرعة مذهلة! شكراً لإنجازك السريع!";
        }
        else if (elapsedInt <= goodThreshold)
        {
            praiseMessage = "👍 أحسنت! أداء جيد!";
        }
        else
        {
            praiseMessage = "";
        }

        return elapsed;
    }

    /// <summary>
    /// Returns the current elapsed time without stopping.
    /// </summary>
    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    /// <summary>
    /// Resets the timer to zero and stops it.
    /// </summary>
    public void ResetTimer()
    {
        isRunning = false;
        elapsedTime = 0f;
        if (timerText != null)
            timerText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Updates the timer text display with color based on speed.
    /// </summary>
    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        timerText.gameObject.SetActive(true);
        int seconds = Mathf.RoundToInt(elapsedTime);
        timerText.text = seconds.ToString();

        // Color: cyan (fast) → amber (medium) → red (slow)
        if (seconds <= fastThreshold)
            timerText.color = new Color(0.13f, 0.83f, 0.93f); // cyan
        else if (seconds <= goodThreshold)
            timerText.color = new Color(0.96f, 0.62f, 0.04f); // amber
        else
            timerText.color = new Color(0.94f, 0.27f, 0.27f); // red
    }
}