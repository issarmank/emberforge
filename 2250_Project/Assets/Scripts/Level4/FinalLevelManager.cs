using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalLevelManager : MonoBehaviour
{
    public static FinalLevelManager Instance;
    public DragonBossObjectiveUIManager objectiveUI;
    public LevelTimer levelTimer;
    public CrystalManager crystalManager;

    private bool bossDefeated = false;
    private bool shardCollected = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        // Locate the Dragon Boss-specific Objective UI Manager
        objectiveUI = FindObjectOfType<DragonBossObjectiveUIManager>();
    }
    
    public void RegisterBoss()
    {
        // e.g. track the boss or increment a boss count
        Debug.Log("Boss Registered in FinalLevelManager.");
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
        
        FinalShardManager.Instance.finalShardCollected = true;
    }

    private void CheckCompletion()
    {
        if (bossDefeated && shardCollected)
        {
            FinalLevelCompleted();
        }
    }
    
    private void FinalLevelCompleted()
    {
        if (levelTimer != null)
        {
            levelTimer.StopTimer();
            int stars = levelTimer.GetStarsEarned();
            FindObjectOfType<GameUIManager>()?.ShowWinText(stars);
        }
        
        FindObjectOfType<PlayerController>()?.OnLevelComplete();
    }
}