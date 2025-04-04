using UnityEngine;
using UnityEngine.AI;

public class FinalGoblinBoss : Enemy
{
    private Animator animator;

    protected override void Start()
    {
        base.Start();

        // Boss stats
        health = 250f;
        damage = 25f;
        sightRange = 12f;
        attackRange = 3f;
        walkPointRange = 10f;
        timeBetweenAttacks = 2f;
        agent.speed = 2.5f;
        agent.angularSpeed = 120f;

        animator = GetComponentInChildren<Animator>();
    }

    protected override void Update()
    {
        base.Update();

        // Update walk/run animation based on agent velocity
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    public override void AttackPlayer()
    {
        agent.SetDestination(transform.position); // stop moving
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            player.GetComponent<PlayerCharacter>()?.takeDamage((int)damage);

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);

        if (animator != null)
        {
            animator.SetTrigger("TakeDamage");
        }
    }

    public override void Die()
    {
        if (animator != null)
        {
            animator.SetTrigger("Death");
        }
        
        LevelManager.Instance.BossDefeated();
        
        base.Die();
    }
}