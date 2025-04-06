using UnityEngine;

public class HealingStation : MonoBehaviour
{
    [Header("Healing Settings")]
    [Tooltip("Cost in gems to use the healing station")]
    public int healingCost = 1;
    
    [Tooltip("Particle effect to play when healing is activated")]
    public GameObject healingEffect;
    
    [Tooltip("Audio clip to play when healing is successful")]
    public AudioClip healingSound;
    
    [Tooltip("Audio clip to play when healing fails (not enough gems)")]
    public AudioClip failSound;
    
    // Static reference to allow dialogue system to find this station
    public static HealingStation instance;
    
    // Reference to the current player
    [SerializeField] private PlayerCharacter playerCharacter;
    private AudioSource audioSource;
    
    // Visual feedback elements
    [Header("Visual Feedback")]
    [Tooltip("Light component for visual feedback")]
    public Light healingLight;
    
    [Tooltip("Color when healing is successful")]
    public Color successColor = Color.green;
    
    [Tooltip("Color when healing fails (not enough gems)")]
    public Color failColor = Color.red;
    
    [Tooltip("Normal color when idle")]
    public Color idleColor = Color.cyan;
    
    private void Start()
    {
        // Get or add an audio source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (healingSound != null || failSound != null))
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Find the player if not set
        if (playerCharacter == null)
        {
            playerCharacter = FindObjectOfType<PlayerCharacter>();
            if (playerCharacter == null)
            {
                Debug.LogWarning("No PlayerCharacter found in the scene. Healing station may not work correctly.");
            }
        }
        
        // Initialize light
        if (healingLight != null)
        {
            healingLight.color = idleColor;
        }
    }
    
    // Called directly from dialogue option event
    public void HealPlayer()
    {
        // Find player again if null
        if (playerCharacter == null)
        {
            playerCharacter = FindObjectOfType<PlayerCharacter>();
            
            if (playerCharacter == null)
            {
                Debug.LogWarning("Cannot heal: No player found in scene");
                return;
            }
        }
        
        // Check if player has enough gems
        if (playerCharacter.gemCount >= healingCost)
        {
            // Deduct gems
            playerCharacter.gemCount -= healingCost;
            
            // Update gem UI
            if (playerCharacter.uiManager != null)
            {
                playerCharacter.uiManager.UpdateGems(playerCharacter.gemCount);
            }
            
            // Heal player to full health
            playerCharacter.health = 100;
            
            // Update health UI
            if (playerCharacter.uiManager != null)
            {
                playerCharacter.uiManager.UpdateHealth(playerCharacter.health);
            }
            
            // Play healing effects
            if (healingEffect != null)
            {
                Instantiate(healingEffect, playerCharacter.transform.position, Quaternion.identity);
            }
            
            if (audioSource != null && healingSound != null)
            {
                audioSource.PlayOneShot(healingSound);
            }
            
            // Visual feedback
            if (healingLight != null)
            {
                healingLight.color = successColor;
                
                // Reset color after delay
                Invoke("ResetLightColor", 2.0f);
            }
            
            Debug.Log("Player healed to full health. Remaining gems: " + playerCharacter.gemCount);
        }
        else
        {
            // Not enough gems
            if (audioSource != null && failSound != null)
            {
                audioSource.PlayOneShot(failSound);
            }
            
            // Visual feedback
            if (healingLight != null)
            {
                healingLight.color = failColor;
                
                // Reset color after delay
                Invoke("ResetLightColor", 2.0f);
            }
            
            Debug.Log("Not enough gems to heal. Required: " + healingCost + ", Player has: " + playerCharacter.gemCount);
        }
    }
    
    // Reset the light color to idle
    private void ResetLightColor()
    {
        if (healingLight != null)
        {
            healingLight.color = idleColor;
        }
    }
} 