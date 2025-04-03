using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class WolfBoss : Enemy
{
    public GameObject healthBarPrefab;
    private GameObject healthBar;
    private Slider healthSlider;
    private Animator animator;
    private int attackCount = 0;
    private bool isAttacking = false;
    private bool isHit = false;

    protected override void Start()
    {
        base.Start();

        // Boss stats
        health = 275f;
        damage = 30f;
        sightRange = 12f;
        attackRange = 3f;
        walkPointRange = 10f;
        timeBetweenAttacks = 2f;
        agent.speed = 2.5f;
        agent.angularSpeed = 120f;

        animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogError("No Animator found on WolfBoss!");
        }

        if (healthBarPrefab != null)
        {
            healthBar = Instantiate(healthBarPrefab, transform.position + Vector3.up * 2, Quaternion.identity);
            healthBar.transform.SetParent(transform);
            healthSlider = healthBar.GetComponentInChildren<Slider>();
            
            if (healthSlider != null)
            {
                healthSlider.maxValue = 275f;
                healthSlider.value = health;
            }
        }
    }

    protected override void Update()
    {
        base.Update();

        if (animator != null && !isDead)
        {
            // Only update movement animation if not attacking or hit
            if (!isAttacking && !isHit)
            {
                float speed = agent.velocity.magnitude;
                // Normalize speed to a 0-1 range for better animation transitions
                float normalizedSpeed = speed / agent.speed;
                animator.SetFloat("Speed", normalizedSpeed);
                
                // Debug speed value
                Debug.Log($"Wolf Speed: {normalizedSpeed:F2}");
            }
            else
            {
                // Force speed to 0 during attack or hit
                animator.SetFloat("Speed", 0);
            }

            // Check if current animation is done
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.normalizedTime >= 0.9f) // Slightly earlier to prevent animation gaps
            {
                if (isAttacking)
                {
                    isAttacking = false;
                    animator.SetBool("IsAttacking", false);
                }
                if (isHit)
                {
                    isHit = false;
                    animator.SetBool("IsHit", false);
                }
            }
        }
        
        if (healthBar != null)
        {
            healthBar.transform.position = transform.position + Vector3.up * 2;
            healthBar.transform.rotation = Quaternion.LookRotation(healthBar.transform.position - Camera.main.transform.position);
        }
    }

    public override void Patrol()
    {
        // Stay in place, don't patrol
        if (agent != null && !isDead)
        {
            agent.SetDestination(transform.position);
            
            // Set speed to 0 for idle animation
            if (animator != null)
            {
                animator.SetFloat("Speed", 0);
            }
        }
    }

    public override void AttackPlayer()
    {
        if (isDead || isAttacking || isHit) return;

        agent.SetDestination(transform.position);
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            if (animator != null)
            {
                isAttacking = true;
                animator.SetBool("IsAttacking", true);
                
                // Cycle through different attack animations
                attackCount = (attackCount % 3) + 1;
                string attackTrigger = "Attack" + attackCount;
                animator.SetTrigger(attackTrigger);
            }

            player.GetComponent<PlayerCharacter>()?.takeDamage((int)damage);
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    public override void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        Debug.Log("WolfBoss health after damage: " + health);

        if (animator != null && !isAttacking)
        {
            isHit = true;
            animator.SetBool("IsHit", true);
            animator.SetTrigger("Hit");
        }

        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && hitSound != null)
        {
            audio.PlayOneShot(hitSound);
        }

        if (health <= 0 && !isDead)
        {
            Die();
        }
        
        UpdateHealthBar();
    }

    public override void Die()
    {
        if (isDead) return;

        isDead = true;
        
        if (animator != null)
        {
            animator.SetBool("IsDead", true);
            animator.SetTrigger("Death");
        }
        
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }
        
        enabled = false;
        
        // Give XP to player
        if (player != null)
        {
            if (player.TryGetComponent(out PlayerCharacter pc))
            {
                XPManager xpManager = FindObjectOfType<XPManager>();
                if (xpManager != null)
                {
                    xpManager.AddXP(xpReward);
                }
            }
        }
        
        try
        {
            LevelManager.Instance.BossDefeated();
            LevelManager.Instance.EnemyDefeated();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error with LevelManager: " + e.Message);
        }
        
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        if (gemPrefab != null)
        {
            Instantiate(gemPrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        }
        
        Destroy(gameObject, 3.0f);
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.value = health;
        }
    }
}