using UnityEngine;

public class XPManager : MonoBehaviour
{
    public int currentXP = 0;
    public int armorUnlockThreshold = 100; // Example threshold
    public bool isArmorUnlocked = false;

    // Call this method when XP is earned (e.g., after killing a monster)
    public void AddXP(int amount)
    {
        currentXP += amount;
        CheckForUnlock();
    }

    // Check if the current XP is enough to unlock new armor
    private void CheckForUnlock()
    {
        if (!isArmorUnlocked && currentXP >= armorUnlockThreshold)
        {
            isArmorUnlocked = true;
            // You can add code here to notify the Armor Shop UI to enable new options
            Debug.Log("New armor unlocked!");
        }
    }
}
