using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles Main Menu button interactions.
/// Attach to a Canvas or empty GameObject in the MainMenu scene.
/// Wire the button OnClick events in the Unity Inspector.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Names")]
    [Tooltip("Name of the Adventure World scene in Build Settings.")]
    public string adventureSceneName = "AdventureWorld";

    /// <summary>
    /// Called by the "Start Adventure" button OnClick event.
    /// Loads the Adventure World scene with a fade transition.
    /// </summary>
    public void StartAdventure()
    {
        Debug.Log("[MainMenuUI] Start Adventure pressed — loading Adventure World...");

        // Reset game state in case of a replay.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }

        // Use SceneLoader for a smooth fade transition if available.
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadSceneWithFade(adventureSceneName);
        }
        else
        {
            SceneManager.LoadScene(adventureSceneName);
        }
    }

    /// <summary>
    /// Called by the "Exit" button OnClick event.
    /// Quits the application (or stops play in the editor).
    /// </summary>
    public void ExitGame()
    {
        Debug.Log("[MainMenuUI] Exit pressed — quitting application...");

#if UNITY_EDITOR
        // In the editor, stop playing.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // In a build, quit the application.
        Application.Quit();
#endif
    }
}