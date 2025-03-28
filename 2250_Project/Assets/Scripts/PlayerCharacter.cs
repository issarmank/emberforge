using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [Header("Player Stats")]
    public int health = 100;
    public int stamina = 50;
    public int gemCount = 0;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = 20f;
    
    public float dodgeDistance = 20f;   
    public float dodgeDecay = 10f;
    
    private Vector3 moveDirection = Vector3.zero;
    private Vector3 dodgeVelocity = Vector3.zero;
    private CharacterController controller;
    
    [Header("Weapon")]
    public IWeapon currentWeapon;

    [Header("References")]
    public UIManager uiManager;

    void Start()
    {
        currentWeapon = GetComponentInChildren<IWeapon>();
        
        // Get the CharacterController component on this GameObject
        controller = GetComponent<CharacterController>();
        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
            uiManager.UpdateStamina(stamina);
            uiManager.UpdateGems(gemCount);
        }
    }
 
void Update()
    {
        // Only calculate horizontal movement if grounded.
        if (controller.isGrounded)
        {
            // Get WASD input
            float h = Input.GetAxis("Horizontal"); // A/D or Left/Right arrow keys
            float v = Input.GetAxis("Vertical");   // W/S or Up/Down arrow keys
            
            // Calculate the desired movement direction relative to the player's facing.
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            Vector3 desiredMove = (forward * v + right * h);
            moveDirection = desiredMove * moveSpeed;
            
            // Jump: If Space is pressed and the player is grounded, set upward velocity.
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpForce;
            }
            
            if (Input.GetMouseButtonDown(0)) // Left click
            {
                Attack();
            }
        }
        
        // Apply gravity every frame (even if not grounded).
        moveDirection.y -= gravity * Time.deltaTime;
        
        // Move the character controller.
        controller.Move(moveDirection * Time.deltaTime);
        
        // Dodge: Press C key to trigger dodge.
        if (Input.GetKeyDown(KeyCode.C))
        {
            dodge();
        }
        
        // Combine normal movement with any dodge impulse.
        Vector3 finalMove = (moveDirection + dodgeVelocity) * Time.deltaTime;
        controller.Move(finalMove);
        
        // Gradually decay the dodge impulse over time.
        dodgeVelocity = Vector3.Lerp(dodgeVelocity, Vector3.zero, dodgeDecay * Time.deltaTime);
    }

    // 2. Attack with the currently equipped weapon.
    public void Attack()
    {
        if (currentWeapon != null)
        {
            currentWeapon.Attack();
        }
    }

    // 3. Dodge action (consumes stamina).
    public void dodge()
    {
        int dodgeCost = 10;
             if (stamina >= dodgeCost)
             {
                 stamina -= dodgeCost;
                 // Instead of directly moving the controller, assign a dodge impulse.
                 dodgeVelocity = transform.right * dodgeDistance;
                 
                 if (uiManager != null)
                 {
                     uiManager.UpdateStamina(stamina);
                 }
             }
    }

    // 4. Take damage from an enemy or hazard.
    public void takeDamage(int amount)
    {
        health -= amount;
        if (health < 0) health = 0;

        // Update health UI
        if (uiManager != null)
        {
            uiManager.UpdateHealth(health);
        }

        // Check for death, etc.
        if (health <= 0)
        {
            Debug.Log("Player is dead!");
            // Add your death logic here
        }
    }

    // 5. Collect gems from defeating enemies or exploring.
    public void collectGem(int amount)
    {
        gemCount += amount;
        if (uiManager != null)
        {
            uiManager.UpdateGems(gemCount);
        }
    }

    // 6. Equip a new weapon (implements IWeapon).
    public void equipWeapon(IWeapon newWeapon)
    {
        currentWeapon = newWeapon;
        Debug.Log("Equipped new weapon: " + newWeapon);
    }
}
