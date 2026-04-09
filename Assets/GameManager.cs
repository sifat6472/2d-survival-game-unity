using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the overall game state, including score tracking, 
/// saving/loading game progress, and handling level completion logic.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance to allow global access to the GameManager.
    /// </summary>
    public static GameManager instance;

    /// <summary>
    /// Flag indicating whether the game is currently active.
    /// Used to control gameplay flow (e.g., pausing or ending the game).
    /// </summary>
    public bool isGameActive = true;

    /// <summary>
    /// Tracks the current score of the player.
    /// </summary>
    public int score = 0;

    /// <summary>
    /// Tracks the number of enemies the player has killed.
    /// </summary>
    public int enemiesKilled = 0;

    /// <summary>
    /// The number of enemy kills required to complete the current level.
    /// </summary>
    public int killTarget = 7;

    /// <summary>
    /// Optional reference to a UI Text component to display the current score.
    /// Should be assigned in the Unity Inspector.
    /// </summary>
    public Text scoreText;

    /// <summary>
    /// Ensures that only one instance of GameManager exists (Singleton pattern)
    /// and persists across scene loads.
    /// </summary>
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persist between scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate GameManager
        }
    }

    /// <summary>
    /// Checks for user input each frame to optionally save or load game progress.
    /// </summary>
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveGame();
        }

        if (Input.GetKeyDown(KeyCode.F9))
        {
            LoadGame();
        }
    }

    /// <summary>
    /// Adds to the player's score and updates the UI if available.
    /// </summary>
    /// <param name="amount">The number of points to add to the score.</param>
    public void AddScore(int amount)
    {
        score += amount;

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    /// <summary>
    /// Saves important game data including player position, health, and score
    /// using Unity's PlayerPrefs system.
    /// </summary>
    public void SaveGame()
    {
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            PlayerPrefs.SetFloat("PlayerX", player.transform.position.x);
            PlayerPrefs.SetFloat("PlayerY", player.transform.position.y);
            PlayerPrefs.SetInt("PlayerHealth", player.maxHealth);
            PlayerPrefs.SetInt("PlayerScore", score);
            PlayerPrefs.Save();

            Debug.Log("Game Saved!");
        }
    }

    /// <summary>
    /// Loads game data from PlayerPrefs and restores player position,
    /// health, and score. Also triggers enemy state loading if available.
    /// </summary>
    public void LoadGame()
    {
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            float x = PlayerPrefs.GetFloat("PlayerX", 0);
            float y = PlayerPrefs.GetFloat("PlayerY", 0);
            player.transform.position = new Vector2(x, y);

            player.maxHealth = PlayerPrefs.GetInt("PlayerHealth", 3);
            score = PlayerPrefs.GetInt("PlayerScore", 0);

            if (scoreText != null)
            {
                scoreText.text = "Score: " + score;
            }

            EnemyManager enemyManager = FindObjectOfType<EnemyManager>();
            if (enemyManager != null)
            {
                enemyManager.LoadEnemyStates();
            }
            else
            {
                Debug.LogWarning("EnemyManager not found in the scene!");
            }

            Debug.Log("Game Loaded!");
        }
    }

    /// <summary>
    /// Increases the count of killed enemies.
    /// Checks if the kill target is reached to trigger level completion.
    /// </summary>
    public void EnemyKilled()
    {
        enemiesKilled++;
        Debug.Log("Enemies Killed: " + enemiesKilled);

        if (enemiesKilled >= killTarget)
        {
            CompleteLevel();
        }
    }

    /// <summary>
    /// Triggers when the player completes the level by killing enough enemies.
    /// Freezes the game and logs a completion message.
    /// </summary>
    public void CompleteLevel()
    {
        isGameActive = false;
        Debug.Log("🎉 Congratulations! Level 1 Completed!");
        Time.timeScale = 0f; // Pause game
    }
}
