using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public ObjectiveUIManager objectiveUI;
    public LevelTimer levelTimer;


    private int totalEnemies = 0;
    private int enemiesDefeated = 0;
    private bool bossDefeated = false;
    private bool shardCollected = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        objectiveUI = FindObjectOfType<ObjectiveUIManager>();

    }

    public void RegisterEnemy()
    {
        totalEnemies++;
    }

    public void EnemyDefeated()
    {
        enemiesDefeated++;
        if (enemiesDefeated >= totalEnemies)
        {
            objectiveUI.SetEnemiesComplete();
        }
        CheckCompletion();
    }

    public void BossDefeated()
    {
        bossDefeated = true;
        objectiveUI.SetBossComplete();
        CheckCompletion();
    }

    public void ShardCollected()
    {
        shardCollected = true;
        objectiveUI.SetShardComplete();
        CheckCompletion();
    }

    private void CheckCompletion()
    {
        if (enemiesDefeated >= totalEnemies && bossDefeated && shardCollected)
        {
            LevelCompleted();
        }
    }
    
    private void LevelCompleted()
    {
        if (levelTimer != null)
        {
            levelTimer.StopTimer();
            int stars = levelTimer.GetStarsEarned();
            FindObjectOfType<GameUIManager>()?.ShowWinText(stars);
        }
        // Unlock cursor for win UI interaction
        FindObjectOfType<PlayerController>()?.OnLevelComplete();
    }
    
    
}