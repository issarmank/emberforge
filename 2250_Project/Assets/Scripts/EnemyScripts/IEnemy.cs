using UnityEngine;

public interface IEnemy
{
    void Patrol();
    void ChasePlayer();
    void AttackPlayer();
    void TakeDamage(int amount);
    void Die();
}
