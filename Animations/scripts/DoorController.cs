using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class DoorController : MonoBehaviour
{
    public float openAngle = 90f;
    public float openSpeed = 2f;

    public TMP_Text doorMessage;
    public float messageDuration = 2f;

    [Header("Scene Transition")]
    public string nextSceneName;
    public Image blackScreen;
    public float fadeDuration = 1f;
    public float blackScreenHoldTime = 1f;

    private bool isOpen = false;
    private bool sceneLoading = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Start()
    {
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(0, openAngle, 0) * closedRotation;

        if (doorMessage != null)
            doorMessage.gameObject.SetActive(false);

        if (blackScreen != null)
        {
            Color c = blackScreen.color;
            c.a = 0f;
            blackScreen.color = c;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            PlayerKeyHolder keyHolder = other.GetComponent<PlayerKeyHolder>();

            if (keyHolder != null && keyHolder.hasKey && !isOpen)
            {
                isOpen = true;
                StartCoroutine(TransitionToNextScene());
            }
            else if (keyHolder == null || !keyHolder.hasKey)
            {
                ShowMessage("Door locked. Key required");
            }
        }
    }

    private void Update()
    {
        if (isOpen)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                openRotation,
                Time.deltaTime * openSpeed
            );
        }
    }

    IEnumerator TransitionToNextScene()
    {
        if (sceneLoading) yield break;
        sceneLoading = true;

        // Fade to black
        yield return StartCoroutine(Fade(0f, 1f));

        // Hold black screen
        yield return new WaitForSeconds(blackScreenHoldTime);

        // Load scene
        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float t = 0f;
        Color c = blackScreen.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, endAlpha, t / fadeDuration);
            blackScreen.color = c;
            yield return null;
        }

        c.a = endAlpha;
        blackScreen.color = c;
    }

    void ShowMessage(string message)
    {
        if (doorMessage == null) return;

        doorMessage.text = message;
        doorMessage.gameObject.SetActive(true);

        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), messageDuration);
    }

    void HideMessage()
    {
        doorMessage.gameObject.SetActive(false);
    }
}
