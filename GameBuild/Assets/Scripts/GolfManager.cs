using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GolfManager : MonoBehaviour
{
    [Header("References")]
    public GameObject holePrefab;
    public GameObject groundObject;
    public Transform player;
    public TargetIndicator arrowIndicator;

    [Header("Gameplay UI (Will Hide on Win)")]
    public TextMeshProUGUI timerText; // Top center timer
    public TextMeshProUGUI scoreText; // Top left score

    [Header("Win Panel Settings")]
    public GameObject winPanel;
    public TextMeshProUGUI finalTimeText; // <--- NEW: Drag the text INSIDE your Win Panel here

    [Header("Settings")]
    public int totalHolesToWin = 10;
    public float fallY = -10f;
    public Vector3 spawnPoint = new Vector3(-190, 2, -433);

    private GameObject currentHole;
    private int holesScored = 0;
    private float currentTimer = 0f;
    private bool gameActive = true;
    private Rigidbody playerRb;
    private Collider playerCol;
    private Collider groundCol;
    private float minX, maxX, minZ, maxZ;

    void Start()
    {
        // 1. Setup Physics
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody>();
            playerCol = player.GetComponent<Collider>();
        }
        if (groundObject != null) groundCol = groundObject.GetComponent<Collider>();

        // 2. Setup Game
        RespawnPlayer();
        CalculateBounds();
        SpawnNewHole();
        UpdateUI();

        // Ensure UI is visible at start
        if (timerText != null) timerText.gameObject.SetActive(true);
        if (scoreText != null) scoreText.gameObject.SetActive(true);

        // Hide Win Panel at start
        if (winPanel != null) winPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (gameActive)
        {
            currentTimer += Time.deltaTime;
            if (timerText != null) timerText.text = "Time: " + currentTimer.ToString("F2");

            if (player != null && player.position.y < fallY)
            {
                RespawnPlayer();
            }
        }
    }

    public void DropBallInHole(Collider ballCollider)
    {
        if (groundCol != null && ballCollider != null) Physics.IgnoreCollision(ballCollider, groundCol, true);

        if (playerRb != null)
        {
            Vector3 currentVel = playerRb.linearVelocity;
            playerRb.linearVelocity = new Vector3(0, currentVel.y - 5f, 0);
        }

        holesScored++;
        UpdateUI();

        if (holesScored >= totalHolesToWin)
        {
            WinGame();
        }
        else
        {
            Destroy(currentHole, 1.0f);
            Invoke("SpawnNewHole", 2.0f);
        }
    }

    void RespawnPlayer()
    {
        player.position = spawnPoint;
        if (playerRb != null) playerRb.linearVelocity = Vector3.zero;
        if (playerCol != null && groundCol != null) Physics.IgnoreCollision(playerCol, groundCol, false);
    }

    public void SpawnNewHole()
    {
        if (currentHole != null) Destroy(currentHole);

        Vector3 randomPos = new Vector3(Random.Range(minX, maxX), 0.02f, Random.Range(minZ, maxZ));
        currentHole = Instantiate(holePrefab, randomPos, Quaternion.identity);

        if (currentHole.GetComponent<HoleTrigger>())
            currentHole.GetComponent<HoleTrigger>().manager = this;

        if (arrowIndicator != null)
        {
            arrowIndicator.target = currentHole.transform;
        }
    }

    void CalculateBounds()
    {
        if (groundObject == null) return;
        Renderer r = groundObject.GetComponent<Renderer>();
        minX = r.bounds.min.x + 4f; maxX = r.bounds.max.x - 4f;
        minZ = r.bounds.min.z + 4f; maxZ = r.bounds.max.z - 4f;
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Holes: " + holesScored + " / " + totalHolesToWin;
    }

    // --- CORRECTED WIN FUNCTION ---
    void WinGame()
    {
        gameActive = false;

        // 1. Hide the Gameplay HUD (So they disappear)
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (scoreText != null) scoreText.gameObject.SetActive(false);

        // 2. Show Win Panel
        if (winPanel != null) winPanel.SetActive(true);

        // 3. Set the text INSIDE the Win Panel (Optional)
        if (finalTimeText != null)
            finalTimeText.text = "COURSE CLEAR!\nFinal Time: " + currentTimer.ToString("F2") + "s";

        // 4. Freeze Game
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}