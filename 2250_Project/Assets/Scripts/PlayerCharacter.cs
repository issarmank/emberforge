using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCharacter : MonoBehaviour
{
    //stats
    public int health = 100;
    public int stamina = 100;
    public int gemCount = 0;
    public int attackStaminaCost = 7;
    public float staminaRegenRate = 10f; // stamina points per second
    private float staminaAccumulator = 0f;
    public Transform spawnPoint;
    public float respawnDelay = 1f;  // Seconds to wait before respawning
    private bool isDead = false;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    private AudioSource audioSource;

    //Movement settings
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = 20f;
    
    //Dodging
    public float dodgeDistance = 20f;   
    public float dodgeDecay = 10f;
    
    //Movement
    private Vector3 moveDirection = Vector3.zero;
    private Vector3 dodgeVelocity = Vector3.zero;
    private CharacterController controller;
    
    //Weapon
    public IWeapon currentWeapon;

    //References
    public UIManager uiManager;
    
    //Armor
    public string equippedArmorID = "default";  
    public GameObject armorAura; 
    private ParticleSystem auraParticles;

    void Start()
    {
        //Test the different armors with max gems, comment out after test
        //gemCount = 50;
        //Armor
        string savedArmor = PlayerPrefs.GetString("EquippedArmor", "default");
        EquipArmor(savedArmor);
        //Armor Aura
        if (armorAura != null)
            auraParticles = armorAura.GetComponent<ParticleSystem>();
        
        controller = GetComponent<CharacterController>();
        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
            uiManager.UpdateStamina(stamina);
            uiManager.UpdateGems(gemCount);
        }
        
        if (SceneManager.GetActiveScene().name == "CentralHub")
        {
            gemCount = GameManager.Instance.totalGems;

            if (uiManager != null)
            {
                uiManager.UpdateGems(gemCount);
            }
        }
        else
        {
            gemCount = 0;
            if (uiManager != null)
            {
                uiManager.UpdateGems(gemCount);
            }
        }
        Debug.Log("🌍 Scene: " + SceneManager.GetActiveScene().name);
        Debug.Log("🪙 Gems displayed in hub: " + gemCount);
        
        audioSource = GetComponent<AudioSource>();
        
        IWeapon startingWeapon = GetComponentInChildren<IWeapon>();
        if (startingWeapon != null)
        {
            equipWeapon(startingWeapon);
        }
    }
 
void Update()
    {
        
        if (controller.isGrounded)
        {
          
            float h = Input.GetAxis("Horizontal"); // A/D or Left/Right arrow keys
            float v = Input.GetAxis("Vertical");   // W/S or Up/Down arrow keys
             
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            Vector3 desiredMove = (forward * v + right * h);
            moveDirection = desiredMove * moveSpeed;
            
            // if spaces is pressed jump
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpForce;
            }
        }
        
        // Regen stamina over time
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
        
        // Apply gravity every frame 
        moveDirection.y -= gravity * Time.deltaTime;
        
        controller.Move(moveDirection * Time.deltaTime);
        
        // press c to dodge
        if (Input.GetKeyDown(KeyCode.C))
        {
            dodge();
        }
        
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            attack();
        }
        
        Vector3 finalMove = (moveDirection + dodgeVelocity) * Time.deltaTime;
        controller.Move(finalMove);
        
        dodgeVelocity = Vector3.Lerp(dodgeVelocity, Vector3.zero, dodgeDecay * Time.deltaTime);
    }

    // attack class 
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
        }
    }

    //dodge class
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

    // Take damage class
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

        // check for character death
        if (health <= 0)
        {
            if (deathSound != null && audioSource != null)
                audioSource.PlayOneShot(deathSound);
            
            DieAndRespawn();
        }
    }

   //get collection class
   public void collectGem(int amount)
   {
       gemCount += amount;
       
       if (GameManager.Instance != null)
       {
           GameManager.Instance.AddGems(amount); // Save to global total
       }
       
       if (uiManager != null)
       {
           uiManager.UpdateGems(gemCount);
       }
   }

    // class for equipping new weapons
    public void equipWeapon(IWeapon newWeapon)
    {
        currentWeapon = newWeapon;
        Debug.Log("Equipped new weapon: " + newWeapon);
    }
    
    //Equip armor class
    public void EquipArmor(string armorID)
    {
        equippedArmorID = armorID;
        PlayerPrefs.SetString("EquippedArmor", armorID);
        PlayerPrefs.Save();
    
        Debug.Log("Equipped armor: " + armorID);
    
        ApplyArmorStats(armorID);
        UpdateArmorVisual(armorID);
    }
    
    //Change health bar depending on armor equipped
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
            uiManager.UpdateHealth(health); // Update health bar
        }
    }
    
    private void UpdateArmorVisual(string armorID)
    {
            if (auraParticles == null) return;
        
            armorAura.SetActive(true); 
        
            var main = auraParticles.main;
        
            //Change colour based on armor ID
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
                    armorAura.SetActive(false); // Hide aura if no armor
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

        controller.enabled = true;
        isDead = false;
    }
}
