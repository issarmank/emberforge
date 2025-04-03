using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Wolf : Enemy
{
    public GameObject healthBarPrefab;
    private GameObject healthBar;
    private Slider healthSlider;
    private Animator animator;

    protected override void Start()
    {
        base.Start();

        // Boss stats
        health = 100f;
        damage = 10f;
        sightRange = 12f;
        attackRange = 3f;
        walkPointRange = 10f;
        timeBetweenAttacks = 2f;
        agent.speed = 2.5f;
        agent.angularSpeed = 120f;

        animator = GetComponentInChildren<Animator>();

        Debug.Log("Setting up health bar...");
        if (healthBarPrefab != null)
        {
            Debug.Log("Health bar prefab found, instantiating...");
            // Instantiate the health bar above the wolf
            healthBar = Instantiate(healthBarPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);
            Debug.Log($"Health bar instantiated at position: {healthBar.transform.position}");
            
            // Set the parent to this wolf
            healthBar.transform.SetParent(null); // Keep it in world space for now
            
            // Configure the Canvas component
            Canvas canvas = healthBar.GetComponent<Canvas>();
            if (canvas != null)
            {
                Debug.Log("Found Canvas component, configuring...");
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.worldCamera = Camera.main;
                
                // Set the canvas size
                RectTransform canvasRect = canvas.GetComponent<RectTransform>();
                if (canvasRect != null)
                {
                    canvasRect.sizeDelta = new Vector2(100f, 30f);
                    Debug.Log($"Set canvas size to: {canvasRect.sizeDelta}");
                }
            }
            else
            {
                Debug.LogError("No Canvas component found on health bar prefab!");
            }
            
            // Scale the health bar appropriately - trying a larger scale
            healthBar.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            Debug.Log($"Set health bar scale to: {healthBar.transform.localScale}");
            
            // Get the slider component
            healthSlider = healthBar.GetComponentInChildren<Slider>();
            if (healthSlider != null)
            {
                Debug.Log("Found Slider component, configuring...");
                healthSlider.maxValue = 100f;
                healthSlider.value = health;
                
                // Make sure the fill area is visible
                Image fillImage = healthSlider.fillRect?.GetComponent<Image>();
                if (fillImage != null)
                {
                    fillImage.color = Color.red;
                    Debug.Log("Set fill color to red");
                }
                
                // Make sure the background is visible
                Image backgroundImage = healthSlider.GetComponentInChildren<Image>();
                if (backgroundImage != null)
                {
                    backgroundImage.color = new Color(0.2f, 0.2f, 0.2f, 1f); // Dark gray
                    Debug.Log("Set background color to dark gray");
                }
            }
            else
            {
                Debug.LogError("Health bar prefab does not have a Slider component!");
            }
        }
        else
        {
            Debug.LogError("Health bar prefab is not assigned!");
        }
    }

    protected override void Update()
    {
        base.Update();

        // Update walk/run animation based on agent velocity
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
        
        // Update health bar position and rotation to face camera
        if (healthBar != null && Camera.main != null)
        {
            // Position above the wolf
            Vector3 targetPos = transform.position + Vector3.up * 2f;
            healthBar.transform.position = targetPos;
            
            // Rotate to face the camera
            healthBar.transform.LookAt(Camera.main.transform);
            healthBar.transform.Rotate(0, 180, 0); // Make it face the camera directly
            
            if (Time.frameCount % 60 == 0) // Log every 60 frames to avoid spam
            {
                Debug.Log($"Health bar position: {healthBar.transform.position}, rotation: {healthBar.transform.rotation}");
            }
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
        Debug.Log("Wolf TakeDamage called. Current health: " + health + ", Damage amount: " + amount);
        if (isDead)
        {
            Debug.Log("Wolf is already dead!");
            return;
        }

        health -= amount;
        Debug.Log("Wolf health after damage: " + health + ", isDead: " + isDead);

        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && hitSound != null)
        {
            audio.PlayOneShot(hitSound);
        }

        if (health <= 0 && !isDead)
        {
            Debug.Log("Wolf health is <= 0, calling Die()");
            Die();
        }
        
        UpdateHealthBar();
    }

    public override void Die()
    {
        if (isDead)
        {
            Debug.Log("Wolf is already dead!");
            return;
        }

        Debug.Log("Wolf Die() method called");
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