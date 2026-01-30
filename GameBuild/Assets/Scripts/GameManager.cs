using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Fall Settings")]
    public float fallY = -2f;
    public float fallDelay = 1.5f;

    [Header("Level Settings")]
    public bool isLevel1 = true;          // check in Level 1, uncheck in Level 2
    public float level1Duration = 20f;    // seconds needed to unlock Level 2
    public string nextLevelSceneName = "Level2";  // set to your Level 2 scene name

    [Header("UI")]
    public GameObject losePanel;          // "You fell / Try again"
    public GameObject levelCompletePanel; // panel with "Repeat / Next level" (Level 1 only)
    public TextMeshProUGUI timerText;     // single timer text

    private bool fallDetected = false;
    private bool gameOver = false;
    private bool levelCompleted = false;
    private float survivalTime = 0f;

    private void Start()
    {
        HideCursor();

        if (losePanel != null)
            losePanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        Time.timeScale = 1f;
        UpdateTimerUI();
    }

    private void Update()
    {
        // 1) Timer runs only while we're alive and not completed
        if (!fallDetected && !gameOver && !levelCompleted)
        {
            survivalTime += Time.deltaTime;
            UpdateTimerUI();

            // Check if Level 1 time target reached
            if (isLevel1 && survivalTime >= level1Duration)
            {
                LevelComplete();
            }
        }

        // 2) Detect fall (only if not already completed)
        if (!fallDetected && !gameOver && !levelCompleted && player.position.y < fallY)
        {
            fallDetected = true;
            StartCoroutine(HandleFall());
        }
    }

    private System.Collections.IEnumerator HandleFall()
    {
        // let the player watch the fall
        yield return new WaitForSeconds(fallDelay);
        GameOver();
    }

    private void GameOver()
    {
        if (gameOver) return;
        gameOver = true;

        if (losePanel != null)
            losePanel.SetActive(true);

        ShowCursor();
        Time.timeScale = 0f;
    }

    // ---------- Level 1 completion ----------

    private void LevelComplete()
    {
        if (levelCompleted) return;
        levelCompleted = true;

        // Hide the timer
        if (timerText != null)
            timerText.gameObject.SetActive(false);

        Time.timeScale = 0f;
        ShowCursor();

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }


    public void RestartLevel()
    {
        Time.timeScale = 1f;
        HideCursor();

        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void GoToNextLevel()
    {
        Time.timeScale = 1f;
        HideCursor();

        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            SceneManager.LoadScene(nextLevelSceneName);
        }
        else
        {
            Debug.LogWarning("Next level scene name is empty!");
        }
    }

    // ---------- Timer helpers ----------

    private void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = FormatTime(survivalTime);
    }

    private string FormatTime(float t)
    {
        return t.ToString("F2") + " s";
    }

    // ---------- Cursor helpers ----------

    private void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
