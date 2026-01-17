using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    public GameObject loadingPanel;

    void Start()
    {
        Time.timeScale = 1f;
        loadingPanel.SetActive(false); // hide at start
        Invoke("StartLoading", 25f);
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            StartLoading();
        }
    }

    void StartLoading()
    {
        CancelInvoke();
        StartCoroutine(LoadWithDelay());
    }

    IEnumerator LoadWithDelay()
    {
        loadingPanel.SetActive(true); // show ONLY now
        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene("Scene2");
    }
}
