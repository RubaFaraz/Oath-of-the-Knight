using UnityEngine;
using TMPro; // only if you are using TextMeshPro for canvas messages

public class GameManager : MonoBehaviour
{
    public GameObject cage; // assign cage in inspector
    public TMP_Text messageText; // assign a TextMeshProUGUI text in Canvas
    private int enemiesKilled = 0;

    public void EnemyKilled()
    {
        enemiesKilled++;

        if(enemiesKilled >= 8) // first enemy killed
        {
            if(cage != null)
                Destroy(cage);

            ShowMessage("<color=yellow><b>Now you can claim the key!</b></color>", 3f);
        }
    }

    void ShowMessage(string msg, float duration)
    {
        if(messageText != null)
        {
            messageText.text = msg;
            messageText.gameObject.SetActive(true);
            Invoke(nameof(HideMessage), duration);
        }
    }

    void HideMessage()
    {
        if(messageText != null)
            messageText.gameObject.SetActive(false);
    }
}
