using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    public int damage = 10;
    public float attackRange = 2f;

    public void Attack()
    {
        Vector3 attackOrigin = transform.position + transform.forward * 1.2f;
        Collider[] hits = Physics.OverlapSphere(attackOrigin, attackRange);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
    }
    
    public void SpecialAttack() { }
    
    // This method upgrades the sword’s damage based on the level passed
    public void Upgrade(int level)
    {
        damage += level * 2;
        Debug.Log("Sword upgraded to level " + level + " with damage " + damage);
    }
}
