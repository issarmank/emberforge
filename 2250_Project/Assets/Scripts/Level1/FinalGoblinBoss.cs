using UnityEngine;

public class FinalGoblinBoss : Enemy
{
    private Animator animator;
    private bool isPhaseTwo = false;
    private float phaseTwoHealthThreshold = 125f; // 50% of 250

    protected override void Start()
    {
        base.Start();

        // Phase 1 stats
        health = 250f;
        damage = 20f;
        sightRange = 14f;
        attackRange = 2.5f;
        walkPointRange = 10f;
        timeBetweenAttacks = 1.8f;
        agent.speed = 3.5f;
        agent.angularSpeed = 120f;

        animator = GetComponentInChildren<Animator>();
    }

    protected override void Update()
    {
        base.Update();

        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }

        if (!isPhaseTwo && health <= phaseTwoHealthThreshold)
        {
            EnterPhaseTwo();
        }
    }

    private void EnterPhaseTwo()
    {
        isPhaseTwo = true;

        // Buff stats
        damage = 35f;
        agent.speed = 5.5f;
        timeBetweenAttacks = 1.2f;

        if (animator != null)
        {
            animator.SetTrigger("PhaseTwo");
        }

        Debug.Log("Final Goblin Boss has entered Phase 2!");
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

