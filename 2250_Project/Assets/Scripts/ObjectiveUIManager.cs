using UnityEngine;
using TMPro;

public class ObjectiveUIManager : MonoBehaviour
{
    public TextMeshProUGUI enemiesText;
    public TextMeshProUGUI bossText;
    public TextMeshProUGUI shardText;

    private bool enemiesDone = false;
    private bool bossDone = false;
    private bool shardDone = false;

    public void SetEnemiesComplete()
    {
        enemiesDone = true;
        UpdateUI();
    }

    public void SetBossComplete()
    {
        bossDone = true;
        UpdateUI();
    }

    public void SetShardComplete()
    {
        shardDone = true;
        UpdateUI();
    }

    private void UpdateUI()
    {
        enemiesText.text = (enemiesDone ? "[X]" : "[]") + " Defeat All Enemies";
        bossText.text = (bossDone ? "[X]" : "[]") + " Defeat the Troll Boss";
        shardText.text = (shardDone ? "[X]" : "[]") + " Collect the Emberforge Shard";
    }
}

