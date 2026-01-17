using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using StarterAssets;

public class SimpleQuiz3 : MonoBehaviour
{
    [Serializable]
    public class QA
    {
        [TextArea(1, 3)] public string question;
        public string answer;
    }

    [Header("UI References")]
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button submitButton;

    [Header("Quiz UI Root (Canvas or Panel)")]
    [SerializeField] private GameObject quizUIRoot;

    [Header("Starter Assets Input")]
    [SerializeField] private StarterAssetsInputs starterInputs;

    [Header("Disable these while Quiz UI is active")]
    [SerializeField] private MonoBehaviour[] scriptsToDisableWhileUI;

    [Header("Questions")]
    public List<QA> questions = new List<QA>();

    [Header("State")]
    public bool allQuestionsAnswered = false;

    private int currentIndex = 0;
    private bool uiActive = false;

    private void Awake()
    {
        if (submitButton != null)
            submitButton.onClick.AddListener(OnSubmitClicked);
    }

    private void Start()
    {
        StartQuiz();
    }

    public void StartQuiz()
    {
        allQuestionsAnswered = false;
        currentIndex = 0;

        EnterQuizUIMode();
        ShowCurrentQuestion();
    }

    private void Update()
    {
        if (uiActive && starterInputs != null)
        {
            starterInputs.look = Vector2.zero;
        }

        if (uiActive && !allQuestionsAnswered && Input.GetKeyDown(KeyCode.Return))
        {
            OnSubmitClicked();
        }
    }

    private void ShowCurrentQuestion()
    {
        if (questions == null || questions.Count == 0)
        {
            if (questionText) questionText.text = "No questions added.";
            return;
        }

        if (currentIndex >= questions.Count)
        {
            allQuestionsAnswered = true;
            ExitQuizUIMode();
            return;
        }

        if (questionText)
            questionText.text = questions[currentIndex].question;

        FocusInputField();
    }

    private void FocusInputField()
    {
        if (!inputField) return;

        inputField.interactable = true;
        inputField.text = "";
        inputField.Select();
        inputField.ActivateInputField();
    }

    private void OnSubmitClicked()
    {
        if (allQuestionsAnswered) return;

        string userAnswer = inputField ? inputField.text : "";
        string correctAnswer = questions[currentIndex].answer;

        if (IsCorrect(userAnswer, correctAnswer))
        {
            currentIndex++;
            ShowCurrentQuestion();
        }
        else
        {
            if (questionText)
                questionText.text =
                    questions[currentIndex].question +
                    "\n\nWrong answer, try again.";

            FocusInputField();
        }
    }

    private bool IsCorrect(string user, string correct)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(correct))
            return false;

        return user.Trim()
            .Equals(correct.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    // =========================
    // UI MODE CONTROL
    // =========================
    private void EnterQuizUIMode()
    {
        uiActive = true;

        if (quizUIRoot != null)
            quizUIRoot.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (starterInputs != null)
        {
            starterInputs.cursorLocked = false;
            starterInputs.cursorInputForLook = false;
            starterInputs.look = Vector2.zero;
        }

        if (scriptsToDisableWhileUI != null)
        {
            foreach (var s in scriptsToDisableWhileUI)
                if (s != null) s.enabled = false;
        }
    }

    private void ExitQuizUIMode()
    {
        uiActive = false;

        if (quizUIRoot != null)
            quizUIRoot.SetActive(false); // 🔥 UI COMPLETELY GONE

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (starterInputs != null)
        {
            starterInputs.cursorLocked = true;
            starterInputs.cursorInputForLook = true;
        }

        if (scriptsToDisableWhileUI != null)
        {
            foreach (var s in scriptsToDisableWhileUI)
                if (s != null) s.enabled = true;
        }
    }
}
