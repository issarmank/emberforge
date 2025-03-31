using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public ObjectiveUIManager objectiveUI;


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
            Debug.Log("🏆 LEVEL COMPLETE!");
            // You can trigger UI, scene load, animation, etc.
            // SceneManager.LoadScene("HubScene");
        }
    }
}