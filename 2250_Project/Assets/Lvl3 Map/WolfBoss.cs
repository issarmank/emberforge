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

        // Keep wolf rotation flat - don't pitch up or down
        KeepRotationFlat();

        if (animator != null && !isDead)
        {
            // Only update movement animation if not attacking or hit
            if (!isAttacking && !isHit)
            {
                // Get the actual velocity magnitude
                float speed = agent.velocity.magnitude;
                
                // Debug the actual speed value
                Debug.Log($"Wolf Actual Speed: {speed:F2}");
                
                // Don't normalize the speed for animation - use a higher threshold for better detection
                // This ensures the animator receives values high enough to trigger transitions
                animator.SetFloat("Speed", speed);
                
                // Explicitly trigger walk/run animation if moving
                if (speed > 0.2f)
                {
                    if (speed > 2.0f)
                    {
                        // Directly trigger run animation for more reliable state change
                        animator.SetTrigger("run");
                    }
                    else
                    {
                        // Directly trigger walk animation for more reliable state change
                        animator.SetTrigger("walk");
                    }
                }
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

    public override void ChasePlayer()
    {
        // Force speed to maximum when chasing
        if (agent != null)
        {
            agent.speed = 2.5f; // Ensure maximum speed when chasing
        }
        
        base.ChasePlayer();
        
        // Force run animation when chasing
        if (animator != null)
        {
            animator.SetTrigger("run");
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
        
        // Modified LookAt that keeps the wolf flat
        LookAtPlayerFlat();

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

    // Method to keep rotation flat but allow terrain adaptation
    private void KeepRotationFlat()
    {
        if (isDead) return;
        
        // Get the normal of the ground below the wolf
        RaycastHit hit;
        Vector3 groundNormal = Vector3.up;
        
        // Cast a ray downward to detect ground
        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 1f, groundMask))
        {
            groundNormal = hit.normal;
        }
        
        // Calculate forward direction that follows terrain but doesn't look up/down at player
        Vector3 forward = transform.forward;
        forward.y = 0; // Zero out the y component to prevent looking up/down
        forward.Normalize();
        
        // Calculate right vector
        Vector3 right = Vector3.Cross(groundNormal, forward).normalized;
        
        // Recalculate forward to be perpendicular to both the ground normal and right vector
        forward = Vector3.Cross(right, groundNormal).normalized;
        
        // Create rotation that aligns with terrain slope
        Quaternion targetRotation = Quaternion.LookRotation(forward, groundNormal);
        
        // Set the rotation
        if (agent.velocity.magnitude > 0.2f)
        {
            // When moving, gradually align with terrain
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }
    
    // Method to look at player while staying terrain-aligned
    private void LookAtPlayerFlat()
    {
        if (player == null) return;
        
        // Get direction to player
        Vector3 direction = player.position - transform.position;
        
        // Flatten the direction vector (ignore Y component)
        direction.y = 0;
        
        // Only rotate if we have a valid direction
        if (direction != Vector3.zero)
        {
            // Look in that direction, but only rotate around the Y axis
            Quaternion yRotation = Quaternion.LookRotation(direction);
            
            // Keep the current X and Z rotation (for terrain alignment) but take the Y rotation from looking at player
            Vector3 eulerAngles = transform.eulerAngles;
            eulerAngles.y = yRotation.eulerAngles.y;
            transform.eulerAngles = eulerAngles;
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