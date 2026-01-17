using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject loadingPanel;    // Assign the panel in Inspector
    public Slider loadingSlider;       // Assign the slider in Inspector
    public float loadingDuration = 3f; // Duration for fake loading slider

    [Header("Scene Settings")]
    public string nextSceneName;       // Name of the scene to load

    [Header("Cutscene Settings")]
    public float cutsceneDuration = 23f; // Duration of your cutscene

    void Start()
    {
        if (loadingSlider != null)
            loadingSlider.value = 0;

        if (loadingPanel != null)
            loadingPanel.SetActive(false);

        // Start the sequence
        StartCoroutine(CutsceneThenLoad());
    }

    IEnumerator CutsceneThenLoad()
    {
        // 1️⃣ Wait for the cutscene to finish
        yield return new WaitForSeconds(cutsceneDuration);

        // 2️⃣ Show loading panel
        if (loadingPanel != null)
            loadingPanel.SetActive(true);

        // 3️⃣ Play loading slider
        float timer = 0f;
        while (timer < loadingDuration)
        {
            timer += Time.deltaTime;
            if (loadingSlider != null)
                loadingSlider.value = Mathf.Clamp01(timer / loadingDuration);

            yield return null;
        }

        // 4️⃣ Load the next scene
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }
}
