using UnityEngine;

public class DoorQuizOpener : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SimpleQuiz3 quizManager;   // drag your quiz object here
    [SerializeField] private GameObject quizUIRoot;     // quiz canvas / panel
    [SerializeField] private Transform doorTransform;

    [Header("Door Settings")]
    public float openAngle = 90f;
    public float openSpeed = 2f;

    [Header("Quiz Delay")]
    public float quizEnableDelay = 2.5f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool doorOpening = false;

    private void Start()
    {
        closedRotation = doorTransform.rotation;
        openRotation = Quaternion.Euler(0, openAngle, 0) * closedRotation;

        // Disable quiz UI at start
        if (quizUIRoot != null)
            quizUIRoot.SetActive(false);

        // Enable quiz after delay
        Invoke(nameof(EnableQuiz), quizEnableDelay);
    }

    void EnableQuiz()
    {
        if (quizUIRoot != null)
            quizUIRoot.SetActive(true);
    }

    private void Update()
    {
        // When all questions are answered → open door
        if (quizManager != null && quizManager.allQuestionsAnswered)
        {
            doorOpening = true;
        }

        if (doorOpening)
        {
            doorTransform.rotation = Quaternion.Slerp(
                doorTransform.rotation,
                openRotation,
                Time.deltaTime * openSpeed
            );
        }
    }
}
