using UnityEngine;
using UnityEngine.AI;

public class Goblin : Enemy
{
    private Animator animator;

    protected override void Awake()
    {
        base.Awake();

        // Assign base values specific to this goblin
        health = 20f;
        damage = 5f;
        sightRange = 8f;
        attackRange = 1.5f;
        walkPointRange = 6f;
        timeBetweenAttacks = 1f;
        agent.speed = 4.5f;

        // Grab the animator from the child model
        animator = GetComponentInChildren<Animator>();
    }

    protected override void Update()
    {
        base.Update();

        // Update movement animation based on velocity
        if (animator != null)
        {
            float speed = agent.velocity.magnitude;
            animator.SetFloat("Speed", speed);
        }
    }

    public override void AttackPlayer()
    {
        agent.SetDestination(transform.position); // Stop moving while attacking

        if (!alreadyAttacked)
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            // Damage player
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

        // Delay destroy to let animation play
        Destroy(gameObject, 2f);
    }

}
