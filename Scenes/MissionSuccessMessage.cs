using UnityEngine;
using TMPro;

public class MissionSuccessMessage : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text messageText;

    [Header("Timing")]
    public float delay = 60f;

    private void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);

        Invoke(nameof(ShowMessage), delay);
    }

    void ShowMessage()
    {
        if (messageText == null) return;

        messageText.text = "MISSION SUCCESSFUL";
        messageText.gameObject.SetActive(true);
    }
}
