using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCharacter : MonoBehaviour
{
    // Stats
    public int health = 100;
    public int stamina = 100;
    public int gemCount = 0;
    public int attackStaminaCost = 7;
    public float staminaRegenRate = 10f;
    private float staminaAccumulator = 0f;

    // Movement settings
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = 20f;
    public float dodgeDistance = 20f;
    public float dodgeDecay = 10f;

    // State variables
    private bool isDead = false;
    private Vector3 moveDirection = Vector3.zero;
    private Vector3 dodgeVelocity = Vector3.zero;

    // Components
    private CharacterController controller;
    private Animator animator;
    private AudioSource audioSource;

    // References
    public UIManager uiManager;
    public Transform spawnPoint;
    public float respawnDelay = 1f;

    // Weapon
    public IWeapon currentWeapon;

    // Audio
    public AudioClip hurtSound;
    public AudioClip deathSound;

    // Armor
    public string equippedArmorID = "default";
    public GameObject armorAura;
    private ParticleSystem auraParticles;

    void Start()
    {
        // Get components
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        // Armor setup
        string savedArmor = PlayerPrefs.GetString("EquippedArmor", "default");
        EquipArmor(savedArmor);

        // Armor Aura
        if (armorAura != null)
            auraParticles = armorAura.GetComponent<ParticleSystem>();

        // UI updates
        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
            uiManager.UpdateStamina(stamina);
            uiManager.UpdateGems(gemCount);
        }

        // Starting weapon
        IWeapon startingWeapon = GetComponentInChildren<IWeapon>();
        if (startingWeapon != null)
        {
            equipWeapon(startingWeapon);
        }

        // Central Hub gem count
        if (SceneManager.GetActiveScene().name == "CentralHub")
        {
            gemCount = GameManager.Instance.totalGems;
            if (uiManager != null)
            {
                uiManager.UpdateGems(gemCount);
            }
        }
    }

    void Update()
    {
        if (isDead)
            return;
        
        if (controller.isGrounded)
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
             
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            Vector3 desiredMove = (forward * v + right * h);
            moveDirection = desiredMove * moveSpeed;
            
            // Update animator's speed parameter for walking/idle
            if (animator != null)
            {
                animator.SetFloat("Speed", moveDirection.magnitude);
            }
            
            // Jump
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpForce;
            }
        }
        
        // Stamina regeneration
        if (stamina < 100)
        {
            staminaAccumulator += staminaRegenRate * Time.deltaTime;

            if (staminaAccumulator >= 1f)
            {
                int regenPoints = Mathf.FloorToInt(staminaAccumulator);
                stamina += regenPoints;
                stamina = Mathf.Min(stamina, 100);

                staminaAccumulator -= regenPoints;

                if (uiManager != null)
                {
                    uiManager.UpdateStamina(stamina);
                }
            }
        }
        
        // Apply gravity
        moveDirection.y -= gravity * Time.deltaTime;
        
        controller.Move(moveDirection * Time.deltaTime);
        
        // Dodge
        if (Input.GetKeyDown(KeyCode.C))
        {
            dodge();
        }
        
        // Attack
        if (Input.GetMouseButtonDown(0))
        {
            attack();
        }
        
        Vector3 finalMove = (moveDirection + dodgeVelocity) * Time.deltaTime;
        controller.Move(finalMove);
        
        dodgeVelocity = Vector3.Lerp(dodgeVelocity, Vector3.zero, dodgeDecay * Time.deltaTime);
    }

    public void attack()
    {
        if (currentWeapon != null && stamina >= attackStaminaCost)
        {
            currentWeapon.Attack();
            stamina -= attackStaminaCost;

            if (uiManager != null)
            {
                uiManager.UpdateStamina(stamina);
            }

            // Trigger attack animation
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }
        }
    }

    public void dodge()
    {
        int dodgeCost = 10;
        if (stamina >= dodgeCost)
        {
            stamina -= dodgeCost;
            dodgeVelocity = transform.right * dodgeDistance;
            
            if (uiManager != null)
            {
                uiManager.UpdateStamina(stamina);
            }
        }
    }

    public void takeDamage(int amount)
    {
        health -= amount;
        if (health < 0) health = 0;

        if (hurtSound != null && audioSource != null)
            audioSource.PlayOneShot(hurtSound);
        
        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
        }

        // Check for character death
        if (health <= 0)
        {
            if (deathSound != null && audioSource != null)
                audioSource.PlayOneShot(deathSound);
            
            DieAndRespawn();
        }
    }

    public void collectGem(int amount)
    {
        gemCount += amount;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGems(amount);
        }

        if (uiManager != null)
        {
            uiManager.UpdateGems(gemCount);
        }
    }

    public void equipWeapon(IWeapon newWeapon)
    {
        currentWeapon = newWeapon;
        Debug.Log("Equipped new weapon: " + newWeapon);
    }

    public void EquipArmor(string armorID)
    {
        equippedArmorID = armorID;
        PlayerPrefs.SetString("EquippedArmor", armorID);
        PlayerPrefs.Save();
    
        Debug.Log("Equipped armor: " + armorID);
    
        ApplyArmorStats(armorID);
        UpdateArmorVisual(armorID);
    }

    private void ApplyArmorStats(string armorID)
    {
        switch (armorID)
        {
            case "armor1":
                health = 125;
                break;
            case "armor2":
                health = 150;
                break;
            case "armor3":
                health = 200;
                break;
        }

        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
        }
    }

    private void UpdateArmorVisual(string armorID)
    {
        if (auraParticles == null) return;
        
        armorAura.SetActive(true); 
        
        var main = auraParticles.main;
        
        // Change colour based on armor ID
        switch (armorID)
        {
            case "armor1":
                main.startColor = Color.cyan;
                break;
            case "armor2":
                main.startColor = Color.yellow;
                break;
            case "armor3":
                main.startColor = Color.red;
                break;
            default:
                main.startColor = Color.white;
                armorAura.SetActive(false);
                break;
        }
        
        if (!auraParticles.isPlaying)
            auraParticles.Play();
    }

    private void DieAndRespawn()
    {
        FindObjectOfType<GameUIManager>()?.ShowDeathText();
        isDead = true;
        controller.enabled = false;  // Prevents movement
        
        // Trigger death animation
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
        
        Invoke(nameof(Respawn), respawnDelay);
    }

    private void Respawn()
    {
        transform.position = spawnPoint.position;
        health = 100;
        stamina = 100;

        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
            uiManager.UpdateStamina(stamina);
        }

        // Reset animation state
        if (animator != null)
        {
            animator.Rebind(); // Reset all parameters to default
        }

        controller.enabled = true;
        isDead = false;
    }
}
