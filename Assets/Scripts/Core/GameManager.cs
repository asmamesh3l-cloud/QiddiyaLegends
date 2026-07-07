using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton GameManager — the central authority for game state.
/// Tracks collected passport stamps, score, timer, and quiz flow.
/// Loads the Win Scene once all four stamps have been collected.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ─── Singleton Pattern ───────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ─── Stamp Tracking ──────────────────────────────────────────────
    [Header("Stamp Status")]
    public bool speedCollected = false;
    public bool adventureCollected = false;
    public bool entertainmentCollected = false;
    public bool explorationCollected = false;

    // ─── Score ───────────────────────────────────────────────────────
    [Header("Score")]
    [Tooltip("Current total score.")]
    public int totalScore = 0;

    [Tooltip("Base points awarded for collecting a stamp.")]
    public int stampBasePoints = 100;

    [Tooltip("Bonus points for a correct quiz answer.")]
    public int quizCorrectBonus = 50;

    // ─── Scene Names ─────────────────────────────────────────────────
    [Header("Scene Names")]
    public string winSceneName = "WinScene";

    // ─── Internal ─────────────────────────────────────────────────────
    private const int TOTAL_STAMPS = 4;

    // Zone index currently being played (set when a zone starts)
    private int currentZoneIndex = -1;

    // Whether a quiz is pending for the current zone
    private bool quizPending = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Called when the player enters a zone challenge area.
    /// Starts the timer and records which zone is active.
    /// </summary>
    /// <param name="zoneIndex">0=speed, 1=adventure, 2=entertainment, 3=exploration</param>
    public void StartZoneChallenge(int zoneIndex)
    {
        currentZoneIndex = zoneIndex;
        TimerManager.Instance?.StartTimer(zoneIndex);
    }

    /// <summary>
    /// Called by ZoneStamp when the player collects a stamp.
    /// Stops the timer, calculates score with time bonus,
    /// updates the UI with praise, then triggers the quiz.
    /// </summary>
    /// <param name="zoneName">The name of the zone whose stamp was collected.</param>
    /// <param name="zoneIndex">Zone index (0-3).</param>
    public void CollectStamp(string zoneName, int zoneIndex)
    {
        // Mark the stamp as collected
        switch (zoneName.ToLower())
        {
            case "speed":
                speedCollected = true;
                break;
            case "adventure":
                adventureCollected = true;
                break;
            case "entertainment":
                entertainmentCollected = true;
                break;
            case "exploration":
                explorationCollected = true;
                break;
            default:
                Debug.LogWarning($"[GameManager] Unknown zone name: {zoneName}");
                return;
        }

        // Stop the timer and get the time bonus + praise message
        int timeBonus = 0;
        string praiseMessage = "";
        float elapsed = TimerManager.Instance?.StopTimer(out timeBonus, out praiseMessage) ?? 0f;

        // Calculate stamp score = base + time bonus
        int stampScore = stampBasePoints + timeBonus;
        totalScore += stampScore;

        // Update the passport UI and show notification with praise
        string notification = "";
        if (!string.IsNullOrEmpty(praiseMessage))
        {
            notification = praiseMessage + " ";
        }
        notification += $"{Capitalize(zoneName)} Stamp Collected! +{stampScore}";
        PassportManager.Instance?.RefreshUI(zoneName, notification);

        Debug.Log($"[GameManager] {zoneName} stamp collected! Score: {stampScore} (base {stampBasePoints} + time bonus {timeBonus}). Elapsed: {elapsed:F1}s");

        // Trigger the quiz after a brief delay
        quizPending = true;
        Invoke(nameof(ShowQuiz), 1.5f);
    }

    /// <summary>
    /// Shows the quiz for the current zone.
    /// </summary>
    private void ShowQuiz()
    {
        QuizManager.Instance?.ShowQuiz(currentZoneIndex);
    }

    /// <summary>
    /// Called by QuizManager when the quiz is completed.
    /// Adds quiz bonus to the score and checks for game completion.
    /// </summary>
    /// <param name="zoneIndex">The zone that was completed.</param>
    /// <param name="bonus">Bonus points from the quiz.</param>
    /// <param name="isCorrect">Whether the quiz answer was correct.</param>
    public void OnQuizComplete(int zoneIndex, int bonus, bool isCorrect)
    {
        totalScore += bonus;
        quizPending = false;

        Debug.Log($"[GameManager] Quiz complete for zone {zoneIndex}. Correct: {isCorrect}. Bonus: {bonus}. Total score: {totalScore}");

        CheckCompletion();
    }

    /// <summary>
    /// Returns true if all four stamps have been collected.
    /// </summary>
    public bool AllStampsCollected()
    {
        return speedCollected && adventureCollected
            && entertainmentCollected && explorationCollected;
    }

    /// <summary>
    /// Checks whether all stamps are collected and, if so, loads the Win Scene.
    /// </summary>
    private void CheckCompletion()
    {
        if (AllStampsCollected())
        {
            Debug.Log($"[GameManager] All stamps collected! Total score: {totalScore}. Loading Win Scene...");

            // Play victory fanfare
            SoundManager.Instance?.PlayVictorySound();

            // Load the win scene with fade
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadSceneWithFade(winSceneName);
            }
            else
            {
                SceneManager.LoadScene(winSceneName);
            }
        }
    }

    /// <summary>
    /// Resets all game state. Called when the player chooses "Play Again".
    /// </summary>
    public void ResetGame()
    {
        speedCollected = false;
        adventureCollected = false;
        entertainmentCollected = false;
        explorationCollected = false;
        totalScore = 0;
        currentZoneIndex = -1;
        quizPending = false;
        TimerManager.Instance?.ResetTimer();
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