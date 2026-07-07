using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles smooth fade-in / fade-out transitions between scenes.
/// Attach to a persistent GameObject with a full-screen black Image (Canvas).
/// Also serves as a singleton so other scripts can call SceneLoader.Instance.LoadSceneWithFade().
/// </summary>
public class SceneLoader : MonoBehaviour
{
    // ─── Singleton Pattern ───────────────────────────────────────────
    public static SceneLoader Instance { get; private set; }

    [Header("Fade UI")]
    [Tooltip("Full-screen black Image used for the fade overlay.")]
    public Image fadeOverlay;

    [Tooltip("Duration of the fade transition in seconds.")]
    public float fadeDuration = 0.8f;

    /// <summary>
    /// Unity Awake — enforce the singleton pattern and persist across scenes.
    /// </summary>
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
    /// Unity Start — begin fully transparent (no fade on initial load).
    /// </summary>
    private void Start()
    {
        if (fadeOverlay != null)
        {
            SetOverlayAlpha(0f);
            fadeOverlay.raycastTarget = false;
        }
    }

    /// <summary>
    /// Public entry point — loads a scene with a fade-out/fade-in transition.
    /// Called by GameManager (on win) and MainMenuUI (on start).
    /// </summary>
    /// <param name="sceneName">The name of the scene to load (must be in Build Settings).</param>
    public void LoadSceneWithFade(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    /// <summary>
    /// Coroutine: fade to black → load scene → fade back in.
    /// </summary>
    private IEnumerator FadeAndLoad(string sceneName)
    {
        // Enable raycast target so the overlay blocks input during transition.
        if (fadeOverlay != null)
        {
            fadeOverlay.raycastTarget = true;
        }

        // Fade OUT (to black).
        yield return StartCoroutine(Fade(0f, 1f));

        // Load the new scene.
        SceneManager.LoadScene(sceneName);

        // Fade IN (from black to transparent).
        yield return StartCoroutine(Fade(1f, 0f));

        // Disable raycast target so the overlay doesn't block gameplay input.
        if (fadeOverlay != null)
        {
            fadeOverlay.raycastTarget = false;
        }
    }

    /// <summary>
    /// Coroutine that smoothly interpolates the overlay alpha from startAlpha to targetAlpha.
    /// </summary>
    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        if (fadeOverlay == null) yield break;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            SetOverlayAlpha(alpha);
            yield return null;
        }

        SetOverlayAlpha(targetAlpha);
    }

    /// <summary>
    /// Sets the alpha of the fade overlay image.
    /// </summary>
    private void SetOverlayAlpha(float alpha)
    {
        if (fadeOverlay == null) return;

        Color c = fadeOverlay.color;
        c.a = alpha;
        fadeOverlay.color = c;
    }
}