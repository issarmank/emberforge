using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class WolfBoss : MonoBehaviour
{
    [Header("General Settings")]
    public float health = 275f;
    public float damage = 30f;
    public float timeBetweenAttacks = 2f;
    protected bool alreadyAttacked;
    protected bool isDead = false;

    [Header("AI Detection")]
    public float sightRange = 12f;
    public float attackRange = 3f;
    public LayerMask playerMask;

    protected bool playerInSightRange, playerInAttackRange;
    protected Transform player;
    protected NavMeshAgent agent;

    [Header("Patrolling")]
    public float walkPointRange = 10f;
    protected Vector3 walkPoint;
    protected bool walkPointSet;
    public LayerMask groundMask;
    
    [Header("Rewards")]
    public int xpReward = 50;
    
    public AudioClip hitSound;
    private AudioSource audioSource;
    public AudioClip deathSound;
    
    public GameObject gemPrefab;

    // WolfBoss specific
    public GameObject healthBarPrefab;
    private GameObject healthBar;
    private Slider healthSlider;
    public Animator ani;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();
        
        // Register with level manager
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RegisterEnemy();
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

    private void Update()
    {
        if (player == null) 
        {
            // Try to get player reference if it got lost
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (player == null) return;
        }
        
        if (isDead) return;

        // Avoid excessive Physics checks by using a timer
        UpdateDetection();
        
        // Keep wolf rotation flat
        KeepRotationFlat();
        
        // Update health bar - only if it exists and is visible
        if (healthBar != null && Camera.main != null && Vector3.Distance(transform.position, player.position) < 20f)
        {
            healthBar.transform.position = transform.position + Vector3.up * 2;
            healthBar.transform.rotation = Quaternion.LookRotation(healthBar.transform.position - Camera.main.transform.position);
        }

        // Main AI state machine
        if (!playerInSightRange && !playerInAttackRange) 
        {
            // If we were previously chasing, make sure IsChasing is turned off
            if (ani != null && ani.GetBool("IsChasing"))
            {
                ani.SetBool("IsChasing", false);
            }
            Patrol();
        }
        else if (playerInSightRange && !playerInAttackRange) 
        {
            if (ani != null)
            {
                ani.SetBool("IsChasing", true);
            }
            ChasePlayer();
        }
        else if (playerInSightRange && playerInAttackRange) 
        {
            if (ani != null)
            {
                ani.SetTrigger("Attack");
            }
            AttackPlayer();
        }
    }

    // Timer for physics checks to improve performance
    private float detectionTimer = 0f;
    private float detectionInterval = 0.2f; // Check every 0.2 seconds instead of every frame
    
    private void UpdateDetection()
    {
        detectionTimer -= Time.deltaTime;
        if (detectionTimer <= 0f)
        {
            // Reset timer
            detectionTimer = detectionInterval;
            
            // Do detection checks
            playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerMask);
            playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerMask);
        }
    }

    public void Patrol()
    {
        // Stay in place, don't patrol
        if (agent != null)
        {
            agent.SetDestination(transform.position);
        }
    }

    public void ChasePlayer()
    {
        // Force speed to maximum when chasing
        if (agent != null && agent.isActiveAndEnabled)
        {
            // Reset any previous stops
            agent.isStopped = false;
            
            // Set destination with proper distance check to avoid frequent path recalculations
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            
            // Only recalculate path if player has moved significantly
            if (distanceToPlayer > agent.stoppingDistance + 1f || !agent.hasPath)
            {
                agent.SetDestination(player.position);
            }
            
            // Add extra push to ensure momentum
            if (agent.velocity.magnitude < 1.0f)
            {
                // Calculate direction to player
                Vector3 dirToPlayer = (player.position - transform.position).normalized;
                // Apply force in that direction
                agent.velocity = dirToPlayer * 3.0f;
            }
        }
    }

    public void AttackPlayer()
    {
        if (isDead) return;

        // Stop moving when attacking
        if (agent != null)
        {
            agent.SetDestination(transform.position);
            agent.isStopped = true;
        }
        
        // Modified LookAt that keeps the wolf flat
        LookAtPlayerFlat();

        if (!alreadyAttacked)
        {
            // Apply damage to player
            if (player != null && player.TryGetComponent(out PlayerCharacter pc))
            {
                pc.takeDamage((int)damage);
                Debug.Log($"Applied {damage} damage to player");
            }
            
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        Debug.Log($"Boss took {amount} damage. Health: {health}");

        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        if (health <= 0 && !isDead)
        {
            ani.SetBool("IsDead", true);
            Die();
        }
        
        UpdateHealthBar();
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        
        // Stop all movement
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }
        
        // Disable script after delay
        Invoke(nameof(DisableScript), 0.5f);
        
        // Give XP to player
        if (player != null && player.TryGetComponent(out PlayerCharacter pc))
        {
            XPManager xpManager = FindObjectOfType<XPManager>();
            if (xpManager != null)
            {
                xpManager.AddXP(xpReward);
            }
        }
        
        // Notify level manager
        try
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.BossDefeated();
                LevelManager.Instance.EnemyDefeated();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error with LevelManager: {e.Message}");
        }
        
        // Play death sound
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        // Spawn gem reward
        if (gemPrefab != null)
        {
            Instantiate(gemPrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        }
        
        // Destroy after delay
        Destroy(gameObject, 3.0f);
    }

    // Helper method to disable the script but leave the gameObject
    private void DisableScript()
    {
        enabled = false;
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.value = health;
        }
    }
    
    // Terrain adaption methods
    private void KeepRotationFlat()
    {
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
    
    // Debug visualization
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }

    // Fix potential issues with NavMeshAgent when it gets disabled/enabled
    private void OnEnable()
    {
        if (agent != null && !agent.isActiveAndEnabled && !isDead)
        {
            agent.enabled = true;
        }
    }
}