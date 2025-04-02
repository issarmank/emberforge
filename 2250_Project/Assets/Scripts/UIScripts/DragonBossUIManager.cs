using UnityEngine;
using TMPro;

public class DragonBossObjectiveUIManager : MonoBehaviour
{
    public TextMeshProUGUI bossText;
    public TextMeshProUGUI shardText;

    private bool bossDone = false;
    private bool shardDone = false;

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
        bossText.text = (bossDone ? "[X]" : "[]") + " Defeat the Dragon Boss";
        shardText.text = (shardDone ? "[X]" : "[]") + " Collect the Emberforge Shard";
    }
}