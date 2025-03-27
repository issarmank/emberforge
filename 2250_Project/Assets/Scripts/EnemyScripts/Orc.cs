using UnityEngine;
using UnityEngine.AI;

public class Orc : Enemy
{
    private Animator animator;

    protected override void Awake()
    {
        base.Awake();

        // Orc stats (strong, slow, deadly)
        health = 50f;
        damage = 20f;
        sightRange = 12f;
        attackRange = 2.5f;
        walkPointRange = 8f;
        timeBetweenAttacks = 2f;
        agent.speed = 2.5f;
        agent.angularSpeed = 120f;

        // Get animator from the orc model (must be a child)
        animator = GetComponentInChildren<Animator>();
    }

    protected override void Update()
    {
        base.Update();

        // Update movement animation
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    public override void AttackPlayer()
    {
        agent.SetDestination(transform.position); // Stop moving while attacking
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            // Damage the player
            player.GetComponent<PlayerCharacter>()?.takeDamage((int)damage);

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    public override void Die()
    {
        base.Die();
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // Wait for death animation before destroying
        Destroy(gameObject, 2.5f);
    }
}

