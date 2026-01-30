using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    // We store the scene names here so we can change them in the Inspector later
    // without touching the code again.
    public string lavaModeSceneName = "SampleScene";
    public string secondModeSceneName = "GameMode2"; // Placeholder name

    public void PlayLavaMode()
    {
        // Logic for Mode 1
        Time.timeScale = 1f;
        SceneManager.LoadScene(lavaModeSceneName);
    }

    public void PlaySecondMode()
    {
        // Logic for Mode 2 (Future implementation)
        Time.timeScale = 1f;

        // Safety check: Does the scene exist yet?
        if (Application.CanStreamedLevelBeLoaded(secondModeSceneName))
        {
            SceneManager.LoadScene(secondModeSceneName);
        }
        else
        {
            Debug.LogWarning("Scene '" + secondModeSceneName + "' not found! Have you created and added it to Build Settings?");
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}