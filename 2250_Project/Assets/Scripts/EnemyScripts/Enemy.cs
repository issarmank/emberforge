using UnityEngine;
using UnityEngine.AI;

public abstract class Enemy : MonoBehaviour, IEnemy
{
    [Header("General Settings")]
    public float health = 100f;
    public float damage = 10f;
    public float timeBetweenAttacks = 1.5f;
    protected bool alreadyAttacked;
    protected bool isDead = false;

    [Header("AI Detection")]
    public float sightRange = 10f;
    public float attackRange = 2f;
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
    public int xpReward = 10;
    
    public AudioClip hitSound;
    private AudioSource audioSource;
    public AudioClip deathSound;
    
    public GameObject gemPrefab;

    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();
        LevelManager.Instance.RegisterEnemy();
    }

    protected virtual void Update()
    {
        if (player == null) return;

        // Check ranges
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerMask);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerMask);

        if (!playerInSightRange && !playerInAttackRange) Patrol();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInSightRange && playerInAttackRange) AttackPlayer();
    }

    public virtual void Patrol()
    {
        if (!walkPointSet)
        {
            SearchWalkPoint();
            return;
        }

        agent.SetDestination(walkPoint);

        float distance = Vector3.Distance(transform.position, walkPoint);

        // ✅ If close enough or stuck, reset walk point
        if (distance < 1f || agent.pathPending || agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            walkPointSet = false;
            agent.ResetPath(); // Stop current movement
        }
    }

    private void SearchWalkPoint()
    {
        for (int i = 0; i < 10; i++)
        {
            float randomZ = Random.Range(-walkPointRange, walkPointRange);
            float randomX = Random.Range(-walkPointRange, walkPointRange);
            Vector3 potentialPoint = new Vector3(transform.position.x + randomX, transform.position.y + 5f, transform.position.z + randomZ);

            if (Physics.Raycast(potentialPoint, Vector3.down, out RaycastHit hit, 10f, groundMask))
            {
                // Make sure it's reachable on NavMesh
                if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 1f, NavMesh.AllAreas))
                {
                    walkPoint = navHit.position;
                    walkPointSet = true;
                    return;
                }
            }
        }
    }

    public virtual void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    public virtual void AttackPlayer()
    {
        agent.SetDestination(transform.position); // stop moving
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            if (player.TryGetComponent(out PlayerCharacter pc))
            {
                pc.takeDamage((int)damage);
            }

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    protected void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public virtual void TakeDamage(int amount)
    {
        if (isDead) return; // Prevent taking damage after dying
        
        health -= amount;

        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        
        if (health <= 0 && !isDead)
        {
            isDead = true;
            Die();
        }
    }

    public virtual void Die()
    {
        // Give XP to player
        if (player != null && player.TryGetComponent(out PlayerCharacter pc))
        {
            XPManager xpManager = FindObjectOfType<XPManager>();
            if (xpManager != null)
            {
                xpManager.AddXP(xpReward);
            }
        }
        
        LevelManager.Instance.EnemyDefeated();
        
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        if (gemPrefab != null)
        {
            Instantiate(gemPrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        }
        
        Destroy(gameObject, 1.0f);
    }

    // For debug visualization
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}