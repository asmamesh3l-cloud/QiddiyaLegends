using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles Win Scene button interactions and celebration effects.
/// Attach to a Canvas or empty GameObject in the WinScene.
/// Wire button OnClick events in the Unity Inspector.
/// </summary>
public class WinSceneUI : MonoBehaviour
{
    [Header("Celebration")]
    [Tooltip("Particle system(s) for the celebration effect. All will be played on Start.")]
    public ParticleSystem[] celebrationEffects;

    [Header("Scene Names")]
    [Tooltip("Name of the Main Menu scene to return to when 'Play Again' is pressed.")]
    public string mainMenuSceneName = "MainMenu";

    /// <summary>
    /// Unity Start — play all celebration particle effects on scene load.
    /// </summary>
    private void Start()
    {
        PlayCelebration();
    }

    /// <summary>
    /// Plays all assigned celebration particle systems.
    /// </summary>
    private void PlayCelebration()
    {
        if (celebrationEffects == null) return;

        foreach (ParticleSystem ps in celebrationEffects)
        {
            if (ps != null)
            {
                ps.Play();
            }
        }
    }

    /// <summary>
    /// Called by the "Play Again" button OnClick event.
    /// Resets game state and returns to the Main Menu.
    /// </summary>
    public void PlayAgain()
    {
        Debug.Log("[WinSceneUI] Play Again pressed — returning to Main Menu...");

        // Reset all stamp flags for a fresh playthrough.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }

        // Load the Main Menu scene with fade if SceneLoader is available.
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadSceneWithFade(mainMenuSceneName);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    /// <summary>
    /// Called by the "Exit" button OnClick event.
    /// Quits the application (or stops play in the editor).
    /// </summary>
    public void ExitGame()
    {
        Debug.Log("[WinSceneUI] Exit pressed — quitting application...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}