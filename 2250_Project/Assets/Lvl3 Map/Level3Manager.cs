using UnityEngine;
using UnityEngine.SceneManagement;

public class Level3Manager : MonoBehaviour
{
    public static Level3Manager Instance;
    public LevelTimer levelTimer;

    private bool shardCollected = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // Find level timer if not assigned in inspector
        if (levelTimer == null)
        {
            levelTimer = FindObjectOfType<LevelTimer>();
        }
    }

    // Simple method to call when shard is collected
    public void ShardCollected()
    {
        Debug.Log("EmberForgeShard collected!");
        shardCollected = true;
        LevelCompleted();
    }

    // Triggers the level completion sequence
    private void LevelCompleted()
    {
        Debug.Log("Level 3 completed!");
        
        // Stop timer and calculate stars
        if (levelTimer != null)
        {
            levelTimer.StopTimer();
            int stars = levelTimer.GetStarsEarned();
            
            // Show win screen with earned stars
            GameUIManager gameUIManager = FindObjectOfType<GameUIManager>();
            if (gameUIManager != null)
            {
                gameUIManager.ShowWinText(stars);
                Debug.Log($"Showing win screen with {stars} stars");
            }
            else
            {
                Debug.LogWarning("GameUIManager not found!");
            }
        }
        else
        {
            // Fallback if no timer exists
            GameUIManager gameUIManager = FindObjectOfType<GameUIManager>();
            if (gameUIManager != null)
            {
                gameUIManager.ShowWinText(3); // Default to 3 stars
                Debug.Log("Showing win screen with default 3 stars");
            }
            else
            {
                Debug.LogWarning("GameUIManager not found!");
            }
        }
        
        // Unlock cursor for win UI interaction
        PlayerController playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            playerController.OnLevelComplete();
            Debug.Log("Player controller notified of level completion");
        }
        else
        {
            Debug.LogWarning("PlayerController not found!");
        }
    }
} 