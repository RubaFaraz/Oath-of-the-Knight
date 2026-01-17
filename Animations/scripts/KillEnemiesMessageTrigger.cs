using UnityEngine;
using TMPro;

public class KillEnemiesMessageTrigger : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 2f;

    private void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            ShowMessage("Kill all the enemies first");
        }
    }

    private void ShowMessage(string msg)
    {
        if (messageText == null) return;

        messageText.text = msg;
        messageText.gameObject.SetActive(true);

        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), messageDuration);
    }

    private void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }
}
