using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class WolfMiniBoss : Enemy
{
    public GameObject healthBarPrefab;
    private GameObject healthBar;
    private Slider healthSlider;
    private Animator animator;

    protected override void Start()
    {
        base.Start();

        // Mini Boss stats
        health = 200f;
        damage = 25f;
        sightRange = 12f;
        attackRange = 3f;
        walkPointRange = 10f;
        timeBetweenAttacks = 2.25f;
        agent.speed = 2.5f;
        agent.angularSpeed = 120f;

        animator = GetComponentInChildren<Animator>();

        if (healthBarPrefab != null)
        {
            healthBar = Instantiate(healthBarPrefab, transform.position + Vector3.up * 2, Quaternion.identity);
            healthBar.transform.SetParent(transform); // Parent to wolf so it follows
            healthSlider = healthBar.GetComponentInChildren<Slider>();
            
            // Set max value only once at start
            if (healthSlider != null)
            {
                healthSlider.maxValue = 200f; // Set to max health
                healthSlider.value = health;  // Set current value
            }
        }
    }

    protected override void Update()
    {
        base.Update();

        // Keep wolf rotation flat - don't pitch up or down
        KeepRotationFlat();

        // Update walk/run animation based on agent velocity
        if (animator != null)
        {
            // Get the actual velocity magnitude
            float speed = agent.velocity.magnitude;
            
            // Debug the actual speed value
            Debug.Log($"MiniBoss Actual Speed: {speed:F2}");
            
            // Pass the actual speed to the animator without normalizing
            animator.SetFloat("Speed", speed);
            
            // Explicitly trigger walk/run animations based on speed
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
        
        // Update health bar position to follow wolf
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
        agent.SetDestination(transform.position); // stop moving
        
        // Modified LookAt that keeps the wolf flat
        LookAtPlayerFlat();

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
        Debug.Log("WolfMiniBoss TakeDamage called. Current health: " + health + ", Damage amount: " + amount);
        if (isDead)
        {
            Debug.Log("WolfMiniBoss is already dead!");
            return;
        }

        health -= amount;
        Debug.Log("WolfMiniBoss health after damage: " + health + ", isDead: " + isDead);

        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && hitSound != null)
        {
            audio.PlayOneShot(hitSound);
        }

        if (health <= 0 && !isDead)
        {
            Debug.Log("WolfMiniBoss health is <= 0, calling Die()");
            Die();
        }
        
        UpdateHealthBar();
    }

    public override void Die()
    {
        if (isDead)
        {
            Debug.Log("WolfMiniBoss is already dead!");
            return;
        }

        Debug.Log("WolfMiniBoss Die() method called");
        isDead = true;
        
        if (animator != null)
        {
            Debug.Log("Triggering death animation");
            animator.SetTrigger("Death");
        }
        else
        {
            Debug.Log("No animator found!");
        }
        
        // Disable the NavMeshAgent so it stops following
        if (agent != null)
        {
            Debug.Log("Disabling NavMeshAgent");
            agent.isStopped = true;
            agent.enabled = false;
        }
        else
        {
            Debug.Log("No NavMeshAgent found!");
        }
        
        // Disable this script's Update function
        enabled = false;
        Debug.Log("Script disabled");
        
        // Give XP to player
        if (player != null)
        {
            Debug.Log("Found player, attempting to give XP");
            if (player.TryGetComponent(out PlayerCharacter pc))
            {
                Debug.Log("Found PlayerCharacter component");
                XPManager xpManager = FindObjectOfType<XPManager>();
                if (xpManager != null)
                {
                    Debug.Log("Found XPManager, adding " + xpReward + " XP");
                    xpManager.AddXP(xpReward);
                }
                else
                {
                    Debug.Log("No XPManager found!");
                }
            }
            else
            {
                Debug.Log("No PlayerCharacter component found!");
            }
        }
        else
        {
            Debug.Log("No player reference found!");
        }
        
        try
        {
            Debug.Log("Calling BossDefeated");
            LevelManager.Instance.BossDefeated();
            Debug.Log("Calling EnemyDefeated");
            LevelManager.Instance.EnemyDefeated();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error with LevelManager: " + e.Message);
        }
        
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && deathSound != null)
        {
            Debug.Log("Playing death sound");
            audioSource.PlayOneShot(deathSound);
        }
        else
        {
            Debug.Log("No AudioSource or deathSound found");
        }

        if (gemPrefab != null)
        {
            Debug.Log("Spawning gem");
            Instantiate(gemPrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        }
        
        Destroy(gameObject, 1.0f);
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            // Only update the current value, not the max value
            healthSlider.value = health;
        }
    }
}