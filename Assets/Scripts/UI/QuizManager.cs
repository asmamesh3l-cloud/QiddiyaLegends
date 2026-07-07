using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the quiz panel that appears after collecting a stamp.
/// Displays a question with 4 options; correct answers give bonus points.
/// Mirrors the web game's QuizPanel component.
/// </summary>
public class QuizManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────────
    public static QuizManager Instance { get; private set; }

    [Header("UI References")]
    [Tooltip("The quiz panel GameObject (canvas or panel).")]
    public GameObject quizPanel;

    [Tooltip("Text element for the question.")]
    public TMP_Text questionText;

    [Tooltip("Array of 4 button GameObjects for the answer options.")]
    public GameObject[] optionButtons = new GameObject[4];

    [Tooltip("Text elements for each option button (4 total).")]
    public TMP_Text[] optionTexts = new TMP_Text[4];

    [Tooltip("Text element for the explanation/feedback.")]
    public TMP_Text feedbackText;

    [Tooltip("Continue button (shown after answering).")]
    public GameObject continueButton;

    [Header("Colors")]
    public Color correctColor = new Color(0.2f, 0.8f, 0.3f, 1f);
    public Color wrongColor = new Color(0.9f, 0.2f, 0.2f, 1f);
    public Color defaultColor = new Color(0.3f, 0.3f, 0.4f, 1f);

    // Current quiz state
    private QuizQuestion currentQuestion;
    private int currentZoneIndex = -1;
    private bool answered = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    /// <summary>
    /// Shows the quiz for the given zone index.
    /// Called by GameManager after stamp collection.
    /// </summary>
    public void ShowQuiz(int zoneIndex)
    {
        currentZoneIndex = zoneIndex;
        currentQuestion = QuizData.GetQuestion(zoneIndex);
        answered = false;

        if (currentQuestion == null || quizPanel == null)
        {
            // No quiz available — just continue
            GameManager.Instance?.OnQuizComplete(zoneIndex, 0, false);
            return;
        }

        quizPanel.SetActive(true);

        // Set question text
        if (questionText != null)
            questionText.text = currentQuestion.question;

        // Set option texts and reset colors
        for (int i = 0; i < 4; i++)
        {
            if (optionTexts[i] != null)
            {
                optionTexts[i].text = currentQuestion.options[i];
            }
            if (optionButtons[i] != null)
            {
                optionButtons[i].SetActive(true);
                SetButtonColor(optionButtons[i], defaultColor);
            }
        }

        // Hide feedback and continue button
        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
        if (continueButton != null)
            continueButton.SetActive(false);
    }

    /// <summary>
    /// Called by option button OnClick events (pass 0-3 as the index).
    /// </summary>
    public void OnOptionSelected(int optionIndex)
    {
        if (answered) return;
        answered = true;

        bool isCorrect = (optionIndex == currentQuestion.correctIndex);

        // Highlight correct and wrong answers
        for (int i = 0; i < 4; i++)
        {
            if (i == currentQuestion.correctIndex)
            {
                SetButtonColor(optionButtons[i], correctColor);
            }
            else if (i == optionIndex && !isCorrect)
            {
                SetButtonColor(optionButtons[i], wrongColor);
            }
            else
            {
                // Dim non-selected options
                Color dim = defaultColor;
                dim.a = 0.5f;
                SetButtonColor(optionButtons[i], dim);
            }
        }

        // Play sound
        if (isCorrect)
        {
            SoundManager.Instance?.PlayCorrectSound();
        }
        else
        {
            SoundManager.Instance?.PlayWrongSound();
        }

        // Show explanation
        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);
            string prefix = isCorrect ? "✓ إجابة صحيحة! " : "✗ إجابة خاطئة. ";
            feedbackText.text = prefix + currentQuestion.explanation;
            feedbackText.color = isCorrect ? correctColor : wrongColor;
        }

        // Show continue button
        if (continueButton != null)
            continueButton.SetActive(true);
    }

    /// <summary>
    /// Called by the Continue button OnClick event.
    /// Notifies GameManager that the quiz is done.
    /// </summary>
    public void OnContinuePressed()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);

        bool isCorrect = answered && (currentQuestion != null);
        int bonus = isCorrect ? 50 : 0;
        GameManager.Instance?.OnQuizComplete(currentZoneIndex, bonus, isCorrect);
    }

    /// <summary>
    /// Sets the background color of a button's Image component.
    /// </summary>
    private void SetButtonColor(GameObject button, Color color)
    {
        if (button == null) return;
        Image img = button.GetComponent<Image>();
        if (img != null)
            img.color = color;
    }
}