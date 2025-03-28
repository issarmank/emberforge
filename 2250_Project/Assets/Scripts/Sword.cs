using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    public int damage = 10;
    public float attackSpeed = 1.2f;

    // This method is called to perform a basic attack
    public void Attack()
    {
        // Insert your sword attack logic (animations, hit detection, etc.)
        Debug.Log("Sword attack executed.");
    }

    // This method is for any special attack of the sword
    public void SpecialAttack()
    {
        // Insert special attack logic
        Debug.Log("Sword special attack executed.");
    }

    // This method upgrades the sword’s damage based on the level passed
    public void Upgrade(int level)
    {
        damage += level * 2;
        Debug.Log("Sword upgraded to level " + level + " with damage " + damage);
    }
}
