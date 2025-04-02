using UnityEngine;
using UnityEngine.AI;

public class DragonBoss : Enemy
{
    private Animator animator;

    protected override void Start()
    {
        base.Start();

        // Dragon-specific stats
        health = 500f;           // Higher health for the dragon
        damage = 25f;            // Stronger damage output
        sightRange = 100f;        // Can see the player from further away
        attackRange = 30f;        // Attack range 
        walkPointRange = 100f;    // Patrol area size
        timeBetweenAttacks = 2.5f; // attach speed

        // Adjust NavMeshAgent settings for the dragon
        agent.speed = 4f;        // Dragon's movement speed
        agent.angularSpeed = 120f; // How quickly the dragon turns

        // Retrieve the Animator from the dragon's model (assumes it's on a child object)
        animator = GetComponentInChildren<Animator>();
    }

    protected override void Update()
    {
        base.Update();
        
        Debug.Log("In Sight Range: " + playerInSightRange + " | In Attack Range: " + playerInAttackRange);

        // Update movement animation based on the agent's velocity
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    public override void AttackPlayer()
    {
        // Stop the dragon's movement while attacking and face the player
        agent.SetDestination(transform.position);
        transform.LookAt(player);
        Debug.Log("Attacking!");

        if (!alreadyAttacked)
        {
            // Trigger the dragon's attack animation
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            // Inflict damage to the player
            if (player.TryGetComponent(out PlayerCharacter playerCharacter))
            {
                playerCharacter.takeDamage((int)damage);
            }

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    public override void Die()
    {
        // Trigger the dragon's death animation
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        base.Die();
    }
}
