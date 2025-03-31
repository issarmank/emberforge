using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    public int damage = 10;
    public float attackRange = 2f;
    public Transform attackOriginReference; // drag the player here

    public void Attack()
    {
        if (attackOriginReference == null)
        {
            return;
        }

        Vector3 attackOrigin = attackOriginReference.position + attackOriginReference.forward * 1.5f;
        Collider[] hits = Physics.OverlapSphere(attackOrigin, attackRange);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponentInParent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (attackOriginReference == null) return;

        Gizmos.color = Color.red;
        Vector3 attackOrigin = attackOriginReference.position + attackOriginReference.forward * 1.5f;
        Gizmos.DrawWireSphere(attackOrigin, attackRange);
    }
    
    public void SpecialAttack() { }
    
    // This method upgrades the sword’s damage based on the level passed
    public void Upgrade(int level)
    {
        damage += level * 2;
        Debug.Log("Sword upgraded to level " + level + " with damage " + damage);
    }
}
